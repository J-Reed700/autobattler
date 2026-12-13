using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>
/// Pure read-only query that computes each living unit's live combat readout (cooldowns, effective stats, active
/// target and reason, lock state, taunt state, and Commander threat) from the battle's single-owner rules.
/// </summary>
public static class BattleUnitReadouts
{
    /// <summary>A unit at or above this share of its max mana is flagged as about to cast its active ability.</summary>
    public const double AbilityImminentManaFraction = 0.70;

    /// <summary>Computes the live combat readout for every living unit on the board, ordered by id.</summary>
    public static IReadOnlyDictionary<UnitId, UnitCombatReadout> Compute(
        BattleAggregate battle,
        ITargetingPolicy targeting)
    {
        ArgumentNullException.ThrowIfNull(battle);
        ArgumentNullException.ThrowIfNull(targeting);

        List<PositionedUnit> playerUnits = PositionedLiving(battle, Faction.Player);
        List<PositionedUnit> enemyUnits = PositionedLiving(battle, Faction.Enemy);
        TraitSynergies playerSynergies = battle.SynergiesOf(Faction.Player);
        TraitSynergies enemySynergies = battle.SynergiesOf(Faction.Enemy);

        var readouts = new Dictionary<UnitId, UnitCombatReadout>(playerUnits.Count + enemyUnits.Count);
        AddFaction(readouts, battle, targeting, playerUnits, enemyUnits, playerSynergies);
        AddFaction(readouts, battle, targeting, enemyUnits, playerUnits, enemySynergies);
        return readouts;
    }

    private static void AddFaction(
        Dictionary<UnitId, UnitCombatReadout> readouts,
        BattleAggregate battle,
        ITargetingPolicy targeting,
        List<PositionedUnit> sideUnits,
        List<PositionedUnit> opponents,
        TraitSynergies synergies)
    {
        foreach (PositionedUnit actor in sideUnits)
        {
            readouts[actor.Unit.Id] = BuildReadout(battle, targeting, actor, sideUnits, opponents, synergies);
        }
    }

    private static UnitCombatReadout BuildReadout(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        PositionedUnit actor,
        List<PositionedUnit> sideUnits,
        List<PositionedUnit> opponents,
        TraitSynergies synergies)
    {
        Unit unit = actor.Unit;
        List<PositionedUnit> allies = sideUnits.Where(a => a.Unit.Id != unit.Id).ToList();
        TargetSelection? selection = opponents.Count > 0
            ? targeting.SelectTarget(new TargetingContext(actor, opponents, allies, battle.Threat))
            : null;

        UnitTargetReadout? target = selection is { } picked
            ? new UnitTargetReadout(
                TargetUnitId: picked.Target.Unit.Id,
                TargetPosition: picked.Target.Pos,
                Reason: picked.Reason,
                IsLocked: battle.Threat.LockedTargetOf(unit.Id) == picked.Target.Unit.Id,
                IsInRange: actor.CanReach(picked.Target),
                WillCastAbilitySoon: IsAbilityImminent(unit))
            : null;

        return new UnitCombatReadout(
            Cooldowns: BuildCooldowns(unit, synergies),
            Target: target,
            EffectiveHaste: BasicAttackCadence.EffectiveHaste(unit, synergies),
            EffectiveAttackDamage: BasicAttackDamage.For(unit, synergies),
            CanCastAbility: unit.CanCastAbility,
            IsTaunted: selection?.Reason == TargetReason.Taunted,
            CommanderThreat: battle.Threat.CommanderThreatOf(unit.Faction.Opposing(), unit.Id));
    }

    private static UnitCooldownReadout BuildCooldowns(Unit unit, TraitSynergies synergies)
    {
        bool canBasicAttack = unit.Stats.Offense.Attack > 0 && unit.Stats.Range > 0;
        return new UnitCooldownReadout(
            AttackTicksRemaining: unit.AttackCooldownTicks,
            AttackIntervalTicks: canBasicAttack ? BasicAttackCadence.TicksPerAttack(unit, synergies) : 0.0,
            MoveTicksRemaining: unit.MoveCooldownTicks,
            DashTicksRemaining: unit.SkirmishDashCooldownTicks,
            BlinkRecoveryTicksRemaining: unit.BlinkRecoveryTicks,
            FreezeTicksRemaining: unit.Statuses.FreezeRemainingTicks);
    }

    /// <summary>Whether <paramref name="unit"/>'s mana has reached the imminent-cast threshold.</summary>
    public static bool IsAbilityImminent(Unit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.Stats.Mana.Max > 0 && unit.Mana >= unit.Stats.Mana.Max * AbilityImminentManaFraction;
    }

    internal static List<PositionedUnit> PositionedLiving(BattleAggregate battle, Faction faction) =>
        battle.GetAliveUnits(faction)
            .OrderBy(u => u.Id)
            .Select(u => new PositionedUnit(
                u,
                battle.Grid.GetUnitPosition(u.Id)
                    ?? throw new InvalidOperationException($"Living unit {u.Id} has no position on the board.")))
            .ToList();
}
