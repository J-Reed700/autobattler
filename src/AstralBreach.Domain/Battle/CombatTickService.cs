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
        int tick = battle.CurrentTick;

        // Deterministic unit iteration order (by UnitId).
        var aliveUnits = battle.GetAliveUnits().OrderBy(u => u.Id).ToList();

        // 1. Status ticks & passive Mana Regen.
        foreach (Unit unit in aliveUnits)
        {
            if (!unit.IsAlive)
            {
                continue;
            }

            foreach (IStatusEffectHandler handler in battle.StatusHandlers)
            {
                handler.OnTick(battle, unit, tick);
            }

            if (!unit.IsAlive)
            {
                continue;
            }

            if (unit.EffectiveManaRegen > 0.0)
            {
                double manaRegen = unit.EffectiveManaRegen;
                if (unit.Faction == Faction.Player)
                {
                    manaRegen *= TraitSynergyService.GetManaRegenMultiplier(battle.ActivePlayerTraits);
                }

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

        if (tick % BattleAggregate.TicksPerSecond == 0)
        {
            int blightDot = TraitSynergyService.GetBlightDotPerStack(battle.ActivePlayerTraits);
            if (blightDot > 0)
            {
                foreach (Unit enemy in battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id))
                {
                    int stacks = enemy.Statuses.GetStacks(StatusType.Blight);
                    if (stacks > 0)
                    {
                        battle.DealDamage(sourceId: null, enemy.Id, stacks * blightDot, DamageType.Flux, isAbilityDamage: false);
                        enemy.Statuses.ConsumeStacks(StatusType.Blight, 1);
                    }
                }
            }
        }

        battle.EventBus.Flush();

        // 2. Unit AI: Targeting, Movement/Blink, Mana Cast, Basic Attack.
        foreach (Unit unit in aliveUnits)
        {
            if (!unit.IsAlive || unit.Statuses.IsFrozen)
            {
                continue;
            }

            HexCoord? unitPos = battle.Grid.GetUnitPosition(unit.Id);
            if (!unitPos.HasValue)
            {
                continue;
            }

            Faction enemyFaction = unit.Faction == Faction.Player ? Faction.Enemy : Faction.Player;
            var enemies = GetPositionedAliveUnits(battle, enemyFaction);

            if (enemies.Count == 0)
            {
                continue;
            }

            var actor = new PositionedUnit(unit, unitPos.Value);
            if (_targeting.SelectTarget(actor, enemies) is not { } target)
            {
                continue;
            }

            // Cast active Mana ability if ready!
            if (unit.CanCastAbility && unit.Definition.ActiveAbility is not null)
            {
                ExecuteAbilityCast(battle, unit, target.Unit, target.Pos);
                battle.EventBus.Flush();
                continue;
            }

            // Movement / Opening Blink / Skirmish Dash
            if (unit.MoveCooldownTicks <= 0)
            {
                MovementDecision decision = _movement.DecideMove(MovementSituationFor(battle, actor, target, enemies));
                if (decision.Action == MovementActionType.Blink && decision.Destination.HasValue)
                {
                    if (battle.BlinkUnit(unit.Id, decision.Destination.Value))
                    {
                        unit.HasPerformedOpeningBlink = true;
                        unit.MoveCooldownTicks = Math.Max(1, unit.Stats.MoveTicks);
                        battle.NotifyUnitShifted(unit.Id, unitPos.Value, decision.Destination.Value, wasForced: false);
                        battle.EventBus.Flush();
                        continue;
                    }
                }
                else if (decision.Action == MovementActionType.Step && decision.Destination.HasValue)
                {
                    bool wasRetreat = !unit.IsCommander &&
                                      unit.Definition.MovementArchetype == MovementArchetype.Skirmisher &&
                                      enemies.Any(e => unitPos.Value.DistanceTo(e.Pos) == 1);
                    if (battle.MoveUnit(unit.Id, decision.Destination.Value))
                    {
                        unit.MoveCooldownTicks = Math.Max(1, unit.Stats.MoveTicks);
                        if (wasRetreat)
                        {
                            unit.SkirmishDashCooldownTicks = SkirmishDashCooldownTicks;
                        }

                        battle.NotifyUnitShifted(unit.Id, unitPos.Value, decision.Destination.Value, wasForced: false);
                        battle.EventBus.Flush();
                        continue;
                    }
                }
            }

            // Basic Attack if target is within range and attack cooldown ready.
            if (unit.Stats.Attack > 0 && unit.Stats.Range > 0 && unit.AttackCooldownTicks <= 0.0)
            {
                // Every branch that moves the unit or casts has already continued, so the positions read
                // at the top of this iteration still hold.
                if (actor.Pos.DistanceTo(target.Pos) <= unit.Stats.Range)
                {
                    ExecuteBasicAttack(battle, unit, target.Unit);
                    battle.EventBus.Flush();
                }
            }
        }

        battle.EvaluateOutcome();
        battle.EventBus.Flush();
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
        int attackDamage = attacker.EffectiveAttack;
        if (attacker.Faction == Faction.Player && HasTrait(attacker, UnitTrait.Swarm))
        {
            attackDamage += TraitSynergyService.GetSwarmAttackBonus(battle.ActivePlayerTraits);
        }

        if (attacker.Faction == Faction.Player && attacker.Tier >= 2)
        {
            double forgeMult = TraitSynergyService.GetForgeTier2OffenseMultiplier(battle.ActivePlayerTraits);
            if (forgeMult > 1.0)
            {
                attackDamage = (int)Math.Round(attackDamage * forgeMult);
            }
        }

        var dmg = battle.DealDamage(
            attacker.Id,
            target.Id,
            attackDamage,
            DamageType.Kinetic,
            isAbilityDamage: false,
            allowCrit: true);

        double haste = attacker.EffectiveHaste;
        if (attacker.Faction == Faction.Player)
        {
            haste *= TraitSynergyService.GetHasteMultiplier(battle.ActivePlayerTraits);
        }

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

    private static bool HasTrait(Unit unit, UnitTrait trait)
    {
        IReadOnlyList<UnitTrait>? traits = unit.Definition.Traits;
        if (traits is null)
        {
            return false;
        }

        for (int i = 0; i < traits.Count; i++)
        {
            if (traits[i] == trait)
            {
                return true;
            }
        }

        return false;
    }
}
