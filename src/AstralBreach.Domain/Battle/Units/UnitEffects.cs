using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// What the battle's rules do to one living unit besides damage and movement: shield, heal, mana, statuses and stat
/// changes, each with the event that reports it. A dead or unknown unit is left alone.
/// </summary>
internal sealed class UnitEffects(BattleRoster roster, PlayerSynergies synergies, BattleTimeline timeline, IDomainEventBus bus)
{
    /// <summary>
    /// Shields a living unit by <paramref name="rawAmount"/>, scaled by the player's Aegis synergy for a player unit,
    /// and returns how much it gained.
    /// </summary>
    public int GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null || rawAmount <= 0)
        {
            return 0;
        }

        int scaledAmount = target.Faction == Faction.Player
            ? (int)Math.Round(rawAmount * TraitSynergyService.GetShieldMultiplier(synergies.Active))
            : rawAmount;

        int added = target.AddShield(scaledAmount);
        if (added > 0)
        {
            bus.Publish(new ShieldGainedEvent(timeline.CurrentTick, sourceId, targetId, added));
        }

        return added;
    }

    public int Heal(UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null)
        {
            return 0;
        }

        int healed = target.Heal(rawAmount);
        if (healed > 0)
        {
            bus.Publish(new HealAppliedEvent(timeline.CurrentTick, sourceId, targetId, healed));
        }

        return healed;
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

    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null || stacks <= 0)
        {
            return;
        }

        bool triggeredFreeze = target.Statuses.AddStacks(status, stacks);
        bus.Publish(new StatusAppliedEvent(timeline.CurrentTick, sourceId, targetId, status, stacks, triggeredFreeze));
    }

    public void BuffStats(UnitId targetId, StatModifier modifier) => roster.FindLiving(targetId)?.ApplyStatModifier(modifier);

    /// <summary>Strips up to <paramref name="maxAmount"/> shield from a living unit, all of it when 0, and returns how much.</summary>
    public int StripShield(UnitId targetId, int maxAmount) => roster.FindLiving(targetId)?.StripShield(maxAmount) ?? 0;

    public void CleanseStatuses(UnitId targetId) => roster.FindLiving(targetId)?.CleanseNegativeStatuses();
}
