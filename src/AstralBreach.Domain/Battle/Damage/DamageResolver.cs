using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Damage;

/// <summary>
/// Resolves one hit on a living unit, in order: its bonuses and critical roll, the hit itself through shield and
/// armour, what a landed hit sets off, the target's thorns, the source's execute, and the target's death or survival.
/// </summary>
internal sealed class DamageResolver(
    BattleRoster roster,
    DamageBonuses bonuses,
    UnitEffects effects,
    DamageSinks sinks,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>Taking damage builds this much mana per point, the classic auto-battler rhythm, up to the cap per hit.</summary>
    private const double ManaPerDamage = 0.25;

    private const double MaxManaPerHit = 12.0;

    public DamageResult Deal(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin)
    {
        Unit? target = roster.FindLiving(targetId);
        if (target is null || rawAmount <= 0)
        {
            return new DamageResult(rawAmount, 0, 0, 0, false, false, false);
        }

        Unit? source = sourceId.HasValue ? roster.Get(sourceId.Value) : null;
        int amount = bonuses.WithFlux(source, rawAmount, damageType, origin);
        int? critical = bonuses.Critical(source, amount, origin);
        int critBonus = critical.HasValue ? critical.Value - amount : 0;
        HexCoord targetHex = roster.PositionOfPlaced(target);
        (DamageResult rawResult, DamageBreakdown breakdown) = target.ApplyDamageDetailed(critical ?? amount, damageType);
        DamageResult result = rawResult with { WasCritical = critical.HasValue };
        if (result.FinalAmount > 0)
        {
            sinks.Telemetry.RecordDamage(source, target, result, breakdown, origin, critBonus);
            var landed = new LandedDamage(
                result.FinalAmount, result.ShieldAbsorbed, result.HpDamage, damageType, origin, result.WasCritical, result.BrokeShield);
            bus.Publish(new DamageDealtEvent(timeline.CurrentTick, sourceId, targetId, targetHex, landed));
            AfterLanding(sourceId, source, target, result);
        }

        if (!origin.IsAbility())
        {
            Thorns(source, target);
        }

        Execute(source, target);
        if (result.KilledTarget)
        {
            sinks.Deaths.Handle(target, sourceId);
        }
        else if (target.IsAlive && result.HpDamage > 0)
        {
            sinks.OnDamageSurvived(target, source);
        }

        return result;
    }

    /// <summary>A landed hit fills the target's mana, heals a leeching source, and reports the commander's wounds.</summary>
    private void AfterLanding(UnitId? sourceId, Unit? source, Unit target, DamageResult result)
    {
        if (target.IsAlive && target.Stats.Mana.Max > 0)
        {
            effects.GrantMana(sourceId, target.Id, Math.Min(MaxManaPerHit, result.FinalAmount * ManaPerDamage));
        }

        if (source is not null && source.IsAlive && source.Stats.Leech > 0.0)
        {
            effects.Heal(source.Id, source.Id, (int)Math.Floor(result.FinalAmount * source.Stats.Leech));
        }

        if (target.IsCommander && result.HpDamage > 0)
        {
            bus.Publish(new CommanderDamagedEvent(timeline.CurrentTick, target.Id, result.HpDamage, target.CurrentHp));
        }

        if (target.IsAlive && source is not null && source.IsAlive && source.Faction != target.Faction)
        {
            sinks.Threat.RecordDamage(source, target, result.FinalAmount);
        }
    }

    /// <summary>
    /// Thorns strike back at a living source from the other side, even from a target the hit has slain. They answer
    /// only a hit that is not an ability, and strike as an ability, so thorns never answer thorns.
    /// </summary>
    private void Thorns(Unit? source, Unit target)
    {
        if (target.ThornsDamage > 0 && source is not null && source.IsAlive && source.Faction != target.Faction)
        {
            Deal(target.Id, source.Id, target.ThornsDamage, DamageType.Flux, DamageOrigin.Reflected);
        }
    }

    /// <summary>A source from the other side finishes a living target its execute threshold covers.</summary>
    private void Execute(Unit? source, Unit target)
    {
        if (target.IsAlive && source is not null && source.Faction != target.Faction &&
            source.ExecuteThresholdPercent > 0.0 && ExecuteRule.Executes(target, source.ExecuteThresholdPercent))
        {
            Deal(source.Id, target.Id, LethalDamage.For(target), DamageType.True, DamageOrigin.Lethal);
        }
    }
}
