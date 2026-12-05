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

        // Deterministic unit iteration order (by UnitId).
        var aliveUnits = battle.GetAliveUnits().OrderBy(u => u.Id).ToList();

        TickTimersAndMana(battle, aliveUnits);
        BlightBurn.OnInterval(battle);

        foreach (Unit unit in aliveUnits)
        {
            ActUnit(battle, unit);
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
        if (!unit.IsAlive || unit.Statuses.IsFrozen)
        {
            return;
        }

        HexCoord? unitPos = battle.Grid.GetUnitPosition(unit.Id);
        if (!unitPos.HasValue)
        {
            return;
        }

        Faction enemyFaction = unit.Faction.Opposing();
        var enemies = GetPositionedAliveUnits(battle, enemyFaction);
        if (enemies.Count == 0)
        {
            return;
        }

        var actor = new PositionedUnit(unit, unitPos.Value);
        if (_targeting.SelectTarget(new TargetingContext(actor, enemies, battle.Threat)) is not { } selection)
        {
            return;
        }
        if (ShouldLockTarget(selection.Reason))
        {
            battle.LockTarget(unit.Id, selection.Target.Unit.Id);
        }
        if (TryExecuteAbility(battle, actor, selection, enemies))
        {
            return;
        }
        if (unit.MoveCooldownTicks <= 0 && TryMove(battle, actor, selection.Target, enemies))
        {
            return;
        }
        TryBasicAttack(battle, actor, ResolveAttackTarget(actor, selection, enemies));
    }

    private static bool ShouldLockTarget(TargetReason reason) => reason switch
    {
        TargetReason.Role or TargetReason.Threat or TargetReason.CommanderHunt => true,
        TargetReason.Taunted or TargetReason.Guarded => false,
        _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason.")
    };

    private bool TryExecuteAbility(
        BattleAggregate battle,
        PositionedUnit actor,
        TargetSelection selection,
        IReadOnlyList<PositionedUnit> enemies)
    {
        if (!actor.Unit.CanCastAbility || actor.Unit.Definition.Kit.ActiveAbility is not { } ability)
        {
            return false;
        }

        List<PositionedUnit> allies = GetPositionedAliveUnits(battle, actor.Unit.Faction)
            .Where(a => a.Unit.Id != actor.Unit.Id)
            .ToList();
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
        int range = actor.Unit.Stats.Range;
        if (actor.Pos.DistanceTo(selection.Target.Pos) <= range || selection.Reason == TargetReason.Taunted)
        {
            return selection.Target;
        }

        PositionedUnit? reachableFallback = CommanderScreening.Filter(actor.Unit, enemies)
            .Where(e => actor.Pos.DistanceTo(e.Pos) <= range)
            .OrderBy(e => actor.Pos.DistanceTo(e.Pos))
            .ThenBy(e => e.Unit.Id)
            .Cast<PositionedUnit?>()
            .FirstOrDefault();
        return reachableFallback ?? selection.Target;
    }

    /// <summary>Movement / Opening Blink / Skirmish Dash. Returns true when the unit moved, which ends its turn.</summary>
    private bool TryMove(BattleAggregate battle, PositionedUnit actor, PositionedUnit target, IReadOnlyList<PositionedUnit> enemies)
    {
        MovementDecision decision = _movement.DecideMove(MovementSituationFor(battle, actor, target, enemies));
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

        if (decision.Action == MovementActionType.Blink)
        {
            unit.MarkOpeningBlink();
        }

        if (decision.Action == MovementActionType.Retreat)
        {
            unit.StartDashCooldown(SkirmishDashCooldownTicks);
        }

        // The timers are set before the shift notice, so listeners see the cooldowns after the move.
        unit.StartMoveCooldown(Math.Max(1, unit.Stats.MoveTicks));
        battle.NotifyUnitShifted(unit.Id, actor.Pos, destination, wasForced: false);
        battle.EventBus.Flush();
        return true;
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
        if (actor.Pos.DistanceTo(target.Pos) <= unit.Stats.Range)
        {
            ExecuteBasicAttack(battle, unit, target.Unit);
            battle.EventBus.Flush();
        }
    }

    private void ExecuteAbilityCast(BattleAggregate battle, Unit caster, Unit target, HexCoord targetPos)
    {
        var ability = caster.Definition.Kit.ActiveAbility!;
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

        if (attacker.IsAlive && attacker.Stats.Mana.Max > 0)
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

    private static MovementSituation MovementSituationFor(
        BattleAggregate battle,
        PositionedUnit actor,
        PositionedUnit target,
        IReadOnlyList<PositionedUnit> enemies) =>
        new(
            actor,
            target,
            enemies,
            GetPositionedAliveUnits(battle, actor.Unit.Faction).Where(a => a.Unit.Id != actor.Unit.Id).ToList(),
            battle.Grid);

    private static List<PositionedUnit> GetPositionedAliveUnits(BattleAggregate battle, Faction faction) =>
        battle.GetAliveUnits(faction)
            .Select(u => (Unit: u, Pos: battle.Grid.GetUnitPosition(u.Id)))
            .Where(pair => pair.Pos.HasValue)
            .Select(pair => new PositionedUnit(pair.Unit, pair.Pos!.Value))
            .ToList();
}
