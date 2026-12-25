using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Executes one deterministic fixed-timestep combat tick across all units.
/// </summary>
public sealed class CombatTickService : ICombatTickService
{
    /// <summary>The ticks a skirmisher's dash takes to ready again.</summary>
    public static readonly int SkirmishDashCooldownTicks = BattleTempo.Ticks(4.0);
    public const double ManaGainPerBasicAttack = 10.0;

    private readonly ITargetingPolicy _targeting;
    private readonly IMovementPolicy _movement;
    private readonly IEffectExecutor _effects;

    public CombatTickService(
        ITargetingPolicy targeting,
        IMovementPolicy movement,
        IEffectExecutor effects)
    {
        _targeting = targeting ?? throw new ArgumentNullException(nameof(targeting));
        _movement = movement ?? throw new ArgumentNullException(nameof(movement));
        _effects = effects ?? throw new ArgumentNullException(nameof(effects));
    }

    public void StepTick(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);

        if (battle.Outcome != BattleOutcome.InProgress || battle.Phase != BattlePhase.ClashPulse)
        {
            return;
        }

        battle.AdvanceTickCounters();

        // GetAliveUnits returns a fresh snapshot in arrival (UnitId) order.
        IReadOnlyList<Unit> aliveUnits = battle.GetAliveUnits();

        TickTimersAndMana(battle, aliveUnits);
        BlightBurn.OnInterval(battle);
        battle.EventBus.Flush();

        for (int i = 0; i < aliveUnits.Count; i++)
        {
            ActUnit(battle, aliveUnits[i]);
        }

        battle.EvaluateOutcome();
    }

    /// <summary>Step 1: status ticks, passive mana regen and cooldown countdowns.</summary>
    private static void TickTimersAndMana(BattleAggregate battle, IReadOnlyList<Unit> aliveUnits)
    {
        int tick = battle.CurrentTick;
        foreach (Unit unit in aliveUnits)
        {
            TickUnitTimers(battle, unit, tick);
        }
    }

    private static void TickUnitTimers(BattleAggregate battle, Unit unit, int tick)
    {
        if (!unit.IsAlive)
        {
            return;
        }

        foreach (IStatusEffectHandler handler in battle.StatusHandlers)
        {
            handler.OnTick(battle, unit, tick);
        }

        if (!unit.IsAlive)
        {
            return;
        }

        if (unit.EffectiveManaRegen > 0.0)
        {
            double manaRegen = unit.EffectiveManaRegen * battle.SynergiesOf(unit.Faction).ManaRegenMultiplier;
            battle.GrantMana(unit.Id, unit.Id, manaRegen / BattleTempo.TicksPerSecond);
        }

        unit.CountCooldownsDown();
    }

    /// <summary>Step 2: one unit's turn: pick a target, then cast, else move, else basic attack.</summary>
    private void ActUnit(BattleAggregate battle, Unit unit)
    {
        if (!unit.IsAlive || unit.Statuses.IsFrozen || unit.IsRecoveringFromBlink)
        {
            return;
        }

        HexCoord unitPos = battle.PositionOfPlaced(unit);

        Faction enemyFaction = unit.Faction.Opposing();
        List<PositionedUnit> enemies = battle.GetPlacedAliveUnits(enemyFaction);
        if (enemies.Count == 0)
        {
            return;
        }

        List<PositionedUnit> allies = battle.GetPlacedAliveUnits(unit.Faction, excluding: unit.Id);
        var actor = new PositionedUnit(unit, unitPos);
        if (_targeting.SelectTarget(new TargetingContext(actor, enemies, allies, battle.Threat)) is not { } selection)
        {
            return;
        }
        if (ShouldLockTarget(selection.Reason))
        {
            battle.LockTarget(unit.Id, selection.Target.Unit.Id);
        }
        if (TryExecuteAbility(battle, actor, selection, enemies, allies))
        {
            return;
        }
        if (unit.MoveCooldownTicks <= 0 && TryMove(battle, actor, selection.Target, enemies, allies))
        {
            return;
        }
        TryBasicAttack(battle, actor, ResolveAttackTarget(actor, selection, enemies));
    }

    private static bool ShouldLockTarget(TargetReason reason) => reason switch
    {
        TargetReason.Role or TargetReason.Threat or TargetReason.CommanderHunt => true,
        TargetReason.Taunted or TargetReason.Guarded or TargetReason.CommanderDefense => false,
        _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason.")
    };

    private bool TryExecuteAbility(
        BattleAggregate battle,
        PositionedUnit actor,
        TargetSelection selection,
        IReadOnlyList<PositionedUnit> enemies,
        IReadOnlyList<PositionedUnit> allies)
    {
        if (!actor.Unit.CanCastAbility || actor.Unit.ActiveAbility is not { } ability)
        {
            return false;
        }

        IReadOnlyList<PositionedUnit> aimPool = selection.Reason == TargetReason.Taunted
            ? [selection.Target]
            : CommanderScreening.Filter(actor.Unit, enemies);
        var context = new AbilityCastContext(actor, aimPool, allies, battle.Polarity);
        if (!AbilityTactics.ShouldCast(ability, context))
        {
            return false;
        }

        PositionedUnit castTarget = AbilityTactics.ChooseCastTarget(ability, context, selection.Target);
        ExecuteAbilityCast(battle, actor.Unit, castTarget.Unit, castTarget.Pos);
        battle.EventBus.Flush();
        return true;
    }

    private static PositionedUnit ResolveAttackTarget(
        PositionedUnit actor,
        TargetSelection selection,
        IReadOnlyList<PositionedUnit> enemies)
    {
        if (actor.CanReach(selection.Target) || selection.Reason == TargetReason.Taunted)
        {
            return selection.Target;
        }

        IReadOnlyList<PositionedUnit> eligible = CommanderScreening.Filter(actor.Unit, enemies);
        PositionedUnit? best = null;
        int bestDist = int.MaxValue;
        for (int i = 0; i < eligible.Count; i++)
        {
            PositionedUnit candidate = eligible[i];
            if (!actor.CanReach(candidate))
            {
                continue;
            }

            int dist = actor.DistanceTo(candidate);
            if (!best.HasValue || dist < bestDist || (dist == bestDist && candidate.Unit.Id < best.Value.Unit.Id))
            {
                best = candidate;
                bestDist = dist;
            }
        }

        return best ?? selection.Target;
    }

    /// <summary>Movement / Opening Blink / Skirmish Dash. Returns true when the unit moved, which ends its turn.</summary>
    private bool TryMove(
        BattleAggregate battle,
        PositionedUnit actor,
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> enemies,
        IReadOnlyList<PositionedUnit> allies)
    {
        MovementDecision decision = _movement.DecideMove(
            new MovementSituation(actor, target, enemies, allies, battle.Grid, battle.Threat));
        if (decision.Destination is not { } destination)
        {
            return false;
        }

        Unit unit = actor.Unit;
        bool moved = decision.Action switch
        {
            MovementActionType.Blink => battle.TryBlinkUnit(unit.Id, destination),
            MovementActionType.Step or MovementActionType.Retreat => battle.TryMoveUnit(unit.Id, destination),
            MovementActionType.Stay => false,
            _ => throw new ArgumentOutOfRangeException(paramName: null, decision.Action, "Unknown movement action type.")
        };
        if (!moved)
        {
            return false;
        }

        // The timers are set before the shift notice, so listeners see the cooldowns after the move.
        RecordMoveTimers(unit, decision.Action);
        battle.NotifyUnitShifted(unit.Id, actor.Pos, destination, wasForced: false);
        battle.EventBus.Flush();
        return true;
    }

    private static void RecordMoveTimers(Unit unit, MovementActionType action)
    {
        if (action == MovementActionType.Blink)
        {
            unit.MarkOpeningBlink();
            unit.StartBlinkRecovery(PhaseStalkerMovementPolicy.BlinkRecoveryTicks);
        }

        if (action == MovementActionType.Retreat)
        {
            unit.StartDashCooldown(SkirmishDashCooldownTicks);
        }

        if (unit.Stats.MoveTicks < 1)
        {
            throw new InvalidOperationException($"Unit {unit.Id.Value} moved with non-positive MoveTicks ({unit.Stats.MoveTicks}).");
        }

        unit.StartMoveCooldown(unit.Stats.MoveTicks);
    }

    /// <summary>Basic attack if the target is within range and the attack cooldown is ready.</summary>
    private static void TryBasicAttack(BattleAggregate battle, PositionedUnit actor, PositionedUnit target)
    {
        Unit unit = actor.Unit;
        bool ready = unit.Stats.Offense.Attack > 0 && unit.Stats.Range > 0 && unit.AttackCooldownTicks <= 0.0;
        if (!ready)
        {
            return;
        }

        // Every branch that moves the unit or casts has already returned, so the position read
        // at the top of this turn still holds.
        if (actor.CanReach(target))
        {
            ExecuteBasicAttack(battle, unit, target.Unit);
            battle.EventBus.Flush();
        }
    }

    private void ExecuteAbilityCast(BattleAggregate battle, Unit caster, Unit target, HexCoord targetPos)
    {
        var ability = caster.ActiveAbility!;
        caster.ConsumeManaForCast();

        battle.EventBus.Publish(new AbilityCastEvent(battle.CurrentTick, caster.Id, ability.Id, target.Id));

        var context = new EffectContext(
            Battle: battle,
            SourceUnit: caster,
            SourceFaction: caster.Faction,
            PrimaryTarget: target,
            TargetHex: targetPos,
            SourceHex: null,
            XValue: 0);

        _effects.Execute(ability.Effects, context);
    }

    private static void ExecuteBasicAttack(BattleAggregate battle, Unit attacker, Unit target)
    {
        TraitSynergies synergies = battle.SynergiesOf(attacker.Faction);
        int attackDamage = BasicAttackDamage.For(attacker, synergies);

        var dmg = battle.DealDamage(attacker.Id, target.Id, attackDamage, DamageType.Kinetic, DamageOrigin.Attack);

        double haste = attacker.EffectiveHaste * synergies.HasteMultiplier;
        double ticksPerAttack = BattleTempo.TicksPerSecond / Math.Max(UnitOffense.MinimumHaste, haste);
        attacker.StartAttackCooldown(ticksPerAttack);

        if (attacker.IsAlive && attacker.UsesMana)
        {
            battle.GrantMana(attacker.Id, attacker.Id, ManaGainPerBasicAttack);
        }

        battle.EventBus.Publish(new AttackExecutedEvent(
            battle.CurrentTick,
            attacker.Id,
            target.Id,
            dmg.FinalAmount,
            dmg.WasCritical));
    }
}
