using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Executes one deterministic fixed-timestep (20Hz / 50ms) combat tick across all units.
/// </summary>
public sealed class CombatTickService : ICombatTickService
{
    public const int SkirmishDashCooldownTicks = 80; // 4.0 seconds at 20Hz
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
        BurnBlightEachSecond(battle);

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

    /// <summary>Step 1b: once a second each side's Blight burns, which can kill units; then the bus flushes.</summary>
    private static void BurnBlightEachSecond(BattleAggregate battle)
    {
        if (battle.CurrentTick % BattleAggregate.TicksPerSecond == 0)
        {
            BurnBlight(battle, Faction.Enemy);
            BurnBlight(battle, Faction.Player);
        }

        battle.EventBus.Flush();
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
            battle.GrantMana(unit.Id, unit.Id, manaRegen / BattleAggregate.TicksPerSecond);
        }

        if (unit.AttackCooldownTicks > 0)
        {
            unit.AttackCooldownTicks = Math.Max(0.0, unit.AttackCooldownTicks - 1.0);
        }

        if (unit.MoveCooldownTicks > 0)
        {
            unit.MoveCooldownTicks--;
        }

        if (unit.SkirmishDashCooldownTicks > 0)
        {
            unit.SkirmishDashCooldownTicks--;
        }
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

        Faction enemyFaction = unit.Faction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = GetPositionedAliveUnits(battle, enemyFaction);
        if (enemies.Count == 0)
        {
            return;
        }

        var actor = new PositionedUnit(unit, unitPos.Value);
        if (_targeting.SelectTarget(actor, enemies) is not { } target)
        {
            return;
        }

        // Cast active Mana ability if ready!
        if (unit.CanCastAbility && unit.Definition.ActiveAbility is not null)
        {
            ExecuteAbilityCast(battle, unit, target.Unit, target.Pos);
            battle.EventBus.Flush();
            return;
        }

        if (unit.MoveCooldownTicks <= 0 && TryMove(battle, actor, target, enemies))
        {
            return;
        }

        TryBasicAttack(battle, actor, target);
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
            MovementActionType.Blink => battle.BlinkUnit(unit.Id, destination),
            MovementActionType.Step or MovementActionType.Retreat => battle.MoveUnit(unit.Id, destination),
            _ => false
        };
        if (!moved)
        {
            return false;
        }

        if (decision.Action == MovementActionType.Blink)
        {
            unit.HasPerformedOpeningBlink = true;
        }

        if (decision.Action == MovementActionType.Retreat)
        {
            unit.SkirmishDashCooldownTicks = SkirmishDashCooldownTicks;
        }

        // The timers are set before the shift notice, so listeners see the cooldowns after the move.
        unit.MoveCooldownTicks = Math.Max(1, unit.Stats.MoveTicks);
        battle.NotifyUnitShifted(unit.Id, actor.Pos, destination, wasForced: false);
        battle.EventBus.Flush();
        return true;
    }

    /// <summary>Basic attack if the target is within range and the attack cooldown is ready.</summary>
    private static void TryBasicAttack(BattleAggregate battle, PositionedUnit actor, PositionedUnit target)
    {
        Unit unit = actor.Unit;
        bool ready = unit.Stats.Attack > 0 && unit.Stats.Range > 0 && unit.AttackCooldownTicks <= 0.0;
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
        var ability = caster.Definition.ActiveAbility!;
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
        int attackDamage = attacker.EffectiveAttack;
        if (attacker.Definition.HasTrait(UnitTrait.Swarm))
        {
            attackDamage += synergies.SwarmAttackBonus;
        }

        double forgeMult = synergies.ForgeOffenseFor(attacker);
        if (forgeMult > 1.0)
        {
            attackDamage = (int)Math.Round(attackDamage * forgeMult);
        }

        var dmg = battle.DealDamage(
            attacker.Id,
            target.Id,
            attackDamage,
            DamageType.Kinetic,
            isAbilityDamage: false,
            allowCrit: true);

        double haste = attacker.EffectiveHaste * synergies.HasteMultiplier;
        double ticksPerAttack = BattleAggregate.TicksPerSecond / Math.Max(0.1, haste);
        attacker.AttackCooldownTicks = ticksPerAttack;

        if (attacker.IsAlive && attacker.Stats.MaxMana > 0)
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

    /// <summary>
    /// Once a second, each of <paramref name="burning"/>'s units with Blight takes the opposing side's Blight synergy
    /// damage per stack and sheds a stack; a side without the synergy burns nothing.
    /// </summary>
    private static void BurnBlight(BattleAggregate battle, Faction burning)
    {
        int blightDot = battle.SynergiesOf(burning.Opposing()).BlightDotPerStack;
        if (blightDot <= 0)
        {
            return;
        }

        foreach (Unit unit in battle.GetAliveUnits(burning).OrderBy(u => u.Id))
        {
            int stacks = unit.Statuses.GetStacks(StatusType.Blight);
            if (stacks > 0)
            {
                battle.DealDamage(sourceId: null, unit.Id, stacks * blightDot, DamageType.Flux, isAbilityDamage: false);
                unit.Statuses.ConsumeStacks(StatusType.Blight, 1);
            }
        }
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
