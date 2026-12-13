using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// What the battle's rules do to one living unit besides damage and movement: shield, heal, mana, statuses and stat
/// changes, each with the event that reports it. A dead unit is left alone; a unit the battle never gave out is a
/// fault.
/// </summary>
internal sealed class UnitEffects(
    BattleRoster roster,
    BattleSynergies synergies,
    ThreatTable threat,
    BattleTimeline timeline,
    BattleTelemetryLedger telemetry,
    IDomainEventBus bus)
{
    /// <summary>
    /// Shields a living unit by <paramref name="rawAmount"/>, scaled by its own side's Aegis synergy, and reports how
    /// much it gained.
    /// </summary>
    public void GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount) =>
        ApplyShield(sourceId, targetId, rawAmount, (target, resolution) =>
        {
            Unit? source = sourceId.HasValue ? roster.Get(sourceId.Value) : null;
            telemetry.RecordShieldGrant(source, target, resolution);
        });

    /// <summary>
    /// Shields a living unit from an ambient source (synergy, polarity, relic, or forge construction) so combat events
    /// and threat still see <paramref name="eventSourceId"/> while telemetry credits no individual unit grantor.
    /// </summary>
    public void GrantAmbientShield(UnitId? eventSourceId, UnitId targetId, int rawAmount) =>
        ApplyShield(eventSourceId, targetId, rawAmount, telemetry.RecordAmbientShieldGrant);

    private void ApplyShield(
        UnitId? eventSourceId,
        UnitId targetId,
        int rawAmount,
        Action<Unit, SupportResolution> recordTelemetry)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null || rawAmount <= 0)
        {
            return;
        }

        int scaledAmount = (int)Math.Round(rawAmount * synergies.For(target.Faction).ShieldMultiplier);
        SupportResolution resolution = target.AddShieldDetailed(scaledAmount);
        recordTelemetry(target, resolution);
        if (resolution.Applied > 0)
        {
            bus.Publish(new ShieldGainedEvent(timeline.CurrentTick, eventSourceId, targetId, resolution.Applied));
            RecordSupportThreat(eventSourceId, target, resolution.Applied);
        }
    }

    /// <summary>Heals a living unit by <paramref name="rawAmount"/>, less what Blight takes, and reports how much it healed.</summary>
    public void Heal(UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return;
        }

        SupportResolution resolution = target.HealDetailed(rawAmount);
        Unit? source = sourceId.HasValue ? roster.Get(sourceId.Value) : null;
        telemetry.RecordHeal(source, target, resolution);
        if (resolution.Applied > 0)
        {
            bus.Publish(new HealAppliedEvent(timeline.CurrentTick, sourceId, targetId, resolution.Applied));
            RecordSupportThreat(sourceId, target, resolution.Applied);
        }
    }

    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return 0.0;
        }

        double delta = target.AddMana(amount);
        if (delta > 0.0)
        {
            bus.Publish(new ManaChangedEvent(timeline.CurrentTick, sourceId, targetId, delta, target.Mana));
        }

        return delta;
    }

    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return 0.0;
        }

        double drained = target.DrainMana(amount);
        if (drained > 0.0)
        {
            bus.Publish(new ManaChangedEvent(timeline.CurrentTick, sourceId, targetId, -drained, target.Mana));
        }

        return drained;
    }

    /// <summary>Puts <paramref name="stacks"/> stacks of a status on a living unit and reports it.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stacks"/> is not positive.</exception>
    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stacks);
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return;
        }

        bool triggeredFreeze = target.Statuses.WouldFreeze(status, stacks);
        target.AddStatusStacks(status, stacks);
        Unit? applier = sourceId.HasValue ? roster.Get(sourceId.Value) : null;
        telemetry.RecordStatusApplied(applier, target, status, triggeredFreeze);
        bus.Publish(new StatusAppliedEvent(timeline.CurrentTick, sourceId, targetId, status, stacks, triggeredFreeze));
        if (sourceId.HasValue && roster.FindLiving(sourceId.Value) is { } source && source.Faction != target.Faction)
        {
            threat.RecordStatus(source, target, stacks);
        }
    }

    public void BuffStats(UnitId targetId, StatModifier modifier) => roster.FindLiving(targetId)?.ApplyStatModifier(modifier);

    /// <summary>Strips all the shield from a living unit.</summary>
    public void StripAllShield(UnitId targetId)
    {
        if (roster.FindLiving(targetId) is { } target)
        {
            target.StripAllShield();
            telemetry.RecordShieldStripped(target);
        }
    }

    public void CleanseStatuses(UnitId targetId) => roster.FindLiving(targetId)?.CleanseNegativeStatuses();

    private void RecordSupportThreat(UnitId? sourceId, Unit beneficiary, int amount)
    {
        if (!sourceId.HasValue || sourceId.Value == beneficiary.Id || amount <= 0)
        {
            return;
        }

        Unit? source = roster.FindLiving(sourceId.Value);
        if (source is null || source.Faction != beneficiary.Faction || roster.PositionOf(beneficiary.Id) is not { } beneficiaryPos)
        {
            return;
        }

        List<PositionedUnit> opponents = roster.GetAlive(source.Faction.Opposing())
            .Select(opp => (Unit: opp, Pos: roster.PositionOf(opp.Id)))
            .Where(pair => pair.Pos.HasValue)
            .Select(pair => new PositionedUnit(pair.Unit, pair.Pos!.Value))
            .ToList();
        threat.RecordSupport(source, beneficiaryPos, amount, opponents);
    }
}
