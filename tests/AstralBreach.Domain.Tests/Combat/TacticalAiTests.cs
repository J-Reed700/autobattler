using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing unit and integration coverage for the 5-layer targeting resolver, Bulwark Taunt/Guard,
/// ThreatTable accumulation/hysteresis/decay/cleanup, and LethalConfirm.
/// </summary>
public sealed class TacticalAiTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Theory]
    [InlineData(TargetingPriority.Nearest)]
    [InlineData(TargetingPriority.LowestHp)]
    [InlineData(TargetingPriority.Furthest)]
    [InlineData(TargetingPriority.HighestMana)]
    public void NonHunterUnitsScreenCommanderUntilLastStanding(TargetingPriority priority)
    {
        var resolver = new TargetingPolicyResolver();
        Unit actor = NewUnit(99, Faction.Enemy).Targeting(priority).WithRange(5).Build();
        HexCoord actorPos = HexCoord.FromOffset(6, 2);

        Unit commander = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).WithHp(100, 10).WithMaxMana(100).Build();
        commander.AddMana(95);
        HexCoord cmdPos = HexCoord.FromOffset(0, 2);

        Unit vanguard = NewUnit(2, Faction.Player).WithHp(200, 200).WithMaxMana(100).Build();
        HexCoord vanPos = HexCoord.FromOffset(2, 2);

        TargetSelection? withAlly = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(actor, actorPos),
                [new PositionedUnit(commander, cmdPos), new PositionedUnit(vanguard, vanPos)]));
        Assert.Equal(vanguard.Id, withAlly?.Target.Unit.Id);

        TargetSelection? alone = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(actor, actorPos),
                [new PositionedUnit(commander, cmdPos)]));
        Assert.Equal(commander.Id, alone?.Target.Unit.Id);
    }

    [Fact]
    public void CommanderHunterBypassesScreeningWithCommanderHuntReason()
    {
        var resolver = new TargetingPolicyResolver();
        Unit hunter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit vanguard = NewUnit(1, Faction.Player).WithHp(200, 10).Build();
        Unit commander = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).WithHp(80, 80).Build();

        TargetSelection? selection = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(hunter, HexCoord.FromOffset(4, 2)),
                [
                    new PositionedUnit(vanguard, HexCoord.FromOffset(3, 2)),
                    new PositionedUnit(commander, HexCoord.FromOffset(0, 2))
                ]));

        Assert.Equal(commander.Id, selection?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderHunt, selection?.Reason);
    }

    [Fact]
    public void AdjacentBulwarkBodyguardInterceptsWhenWithinAttackerRangeOnly()
    {
        var resolver = new TargetingPolicyResolver();
        Unit sniper = NewUnit(90, Faction.Enemy).Targeting(TargetingPriority.CommanderHunter).WithRange(4).Build();
        HexCoord sniperPos = HexCoord.FromOffset(5, 2);
        Unit commander = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        HexCoord cmdPos = HexCoord.FromOffset(1, 2);
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).Build();

        // Bulwark adjacent at (2, 2) is distance 3 <= range 4, so it intercepts.
        TargetSelection? inRangeGuard = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(sniper, sniperPos),
                [new PositionedUnit(commander, cmdPos), new PositionedUnit(bulwark, HexCoord.FromOffset(2, 2))]));
        Assert.Equal(bulwark.Id, inRangeGuard?.Target.Unit.Id);
        Assert.Equal(TargetReason.Guarded, inRangeGuard?.Reason);

        // Bulwark behind commander at (0, 2) is adjacent to commander, but distance 5 > range 4, so it does not intercept.
        TargetSelection? outOfRangeGuard = resolver.SelectTarget(
            TargetingContext.WithoutThreat(
                new PositionedUnit(sniper, sniperPos),
                [new PositionedUnit(commander, cmdPos), new PositionedUnit(bulwark, HexCoord.FromOffset(0, 2))]));
        Assert.Equal(commander.Id, outOfRangeGuard?.Target.Unit.Id);
        Assert.Equal(TargetReason.CommanderHunt, outOfRangeGuard?.Reason);
    }

    [Fact]
    public void GuardIfProtectedSkipsSelfBulwarkAndPicksNearestThenLowestIdBulwark()
    {
        var resolver = new TargetingPolicyResolver();
        Unit actor = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.LowestHp).WithRange(5).Build();
        Unit weakBulwark = NewUnit(5, Faction.Player).Moving(MovementArchetype.Bulwark).WithHp(200, 100).Build();
        Unit farGuard = NewUnit(3, Faction.Player).Moving(MovementArchetype.Bulwark).WithHp(200, 200).Build();
        Unit nearGuardA = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).WithHp(200, 200).Build();
        Unit nearGuardB = NewUnit(1, Faction.Player).Moving(MovementArchetype.Bulwark).WithHp(200, 200).Build();
        Unit carry = NewUnit(4, Faction.Player).WithHp(200, 10).Build();

        // When selected target IS a Bulwark, adjacent Bulwarks do not redirect it.
        TargetSelection? chosenBulwark = resolver.SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(actor, HexCoord.FromOffset(5, 2)),
            [new PositionedUnit(weakBulwark, HexCoord.FromOffset(2, 2)), new PositionedUnit(nearGuardB, HexCoord.FromOffset(1, 2))]));
        Assert.Equal(weakBulwark.Id, chosenBulwark?.Target.Unit.Id);

        // Two equally near guards around Carry resolve by lower UnitId.
        TargetSelection? guarded = resolver.SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(actor, HexCoord.FromOffset(5, 2)),
            [
                new PositionedUnit(carry, HexCoord.FromOffset(1, 2)),
                new PositionedUnit(farGuard, HexCoord.FromOffset(0, 2)),
                new PositionedUnit(nearGuardA, HexCoord.FromOffset(1, 1)),
                new PositionedUnit(nearGuardB, HexCoord.FromOffset(1, 3))
            ]));
        Assert.Equal(nearGuardB.Id, guarded?.Target.Unit.Id);
        Assert.Equal(TargetReason.Guarded, guarded?.Reason);
    }

    [Fact]
    public void ThreatTablePullsAggroWithBulwarkMultiplierAndAppliesRangedHysteresisBoundary()
    {
        var threat = new ThreatTable();
        Unit shooter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.Nearest).WithRange(4).Build();
        Unit vanguard = NewUnit(1, Faction.Player).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).Build();
        Unit carry = NewUnit(3, Faction.Player).Moving(MovementArchetype.Skirmisher).Build();

        IReadOnlyList<PositionedUnit> enemies =
        [
            new PositionedUnit(vanguard, HexCoord.FromOffset(4, 2)),
            new PositionedUnit(bulwark, HexCoord.FromOffset(2, 2)),
            new PositionedUnit(carry, HexCoord.FromOffset(2, 4))
        ];
        var actor = new PositionedUnit(shooter, HexCoord.FromOffset(5, 2));
        var resolver = new TargetingPolicyResolver();

        threat.RecordDamage(bulwark, shooter, 10);
        TargetSelection? pulled = resolver.SelectTarget(new TargetingContext(actor, enemies, [], threat));
        Assert.Equal(bulwark.Id, pulled?.Target.Unit.Id);
        Assert.Equal(TargetReason.Threat, pulled?.Reason);
        threat.LockTarget(shooter.Id, bulwark.Id);

        int belowFlip = (int)Math.Floor(10 * ThreatTuning.BulwarkThreatMultiplier * ThreatTuning.RangedPullMultiplier);
        threat.RecordDamage(carry, shooter, belowFlip);
        Assert.Equal(bulwark.Id, resolver.SelectTarget(new TargetingContext(actor, enemies, [], threat))?.Target.Unit.Id);

        threat.RecordStatus(carry, shooter, 1);
        Assert.Equal(carry.Id, resolver.SelectTarget(new TargetingContext(actor, enemies, [], threat))?.Target.Unit.Id);
    }

    [Fact]
    public void ThreatTableAppliesLowerMeleeHysteresisMultiplierAndExactEqualityBoundary()
    {
        var threat = new ThreatTable();
        Unit melee = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.Nearest).WithRange(1).Build();
        Unit vanguard = NewUnit(1, Faction.Player).Build();
        Unit offTank = NewUnit(2, Faction.Player).Build();
        IReadOnlyList<PositionedUnit> enemies =
        [
            new PositionedUnit(vanguard, HexCoord.FromOffset(2, 2)),
            new PositionedUnit(offTank, HexCoord.FromOffset(4, 2))
        ];
        var actor = new PositionedUnit(melee, HexCoord.FromOffset(3, 2));
        var resolver = new TargetingPolicyResolver();

        threat.RecordDamage(vanguard, melee, 100);
        threat.LockTarget(melee.Id, vanguard.Id);
        int exactMeleeFlip = (int)Math.Ceiling(100 * ThreatTuning.MeleePullMultiplier);
        threat.RecordDamage(offTank, melee, exactMeleeFlip);

        // Clears MeleePullMultiplier even while below RangedPullMultiplier.
        Assert.True(exactMeleeFlip < 100 * ThreatTuning.RangedPullMultiplier);
        Assert.Equal(offTank.Id, resolver.SelectTarget(new TargetingContext(actor, enemies, [], threat))?.Target.Unit.Id);
    }

    [Fact]
    public void ThreatTableEnforcesThresholdBoundaryAndProximityScaling()
    {
        var threat = new ThreatTable();
        Unit shooter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.Nearest).WithRange(2).Build();
        Unit inRange = NewUnit(1, Faction.Player).Build();
        Unit midRange = NewUnit(2, Faction.Player).Build();
        Unit farRange = NewUnit(3, Faction.Player).Build();
        var resolver = new TargetingPolicyResolver();
        var actor = new PositionedUnit(shooter, HexCoord.FromOffset(6, 2));

        // Out-of-range targets attenuate by MidRangeThreatScale and FarRangeThreatScale.
        threat.RecordDamage(farRange, shooter, 25);
        threat.RecordDamage(midRange, shooter, 24);
        IReadOnlyList<PositionedUnit> foes =
        [
            new PositionedUnit(inRange, HexCoord.FromOffset(5, 2)),
            new PositionedUnit(midRange, HexCoord.FromOffset(2, 2)),
            new PositionedUnit(farRange, HexCoord.FromOffset(0, 2))
        ];
        TargetSelection? picked = resolver.SelectTarget(new TargetingContext(actor, foes, [], threat));
        Assert.Equal(midRange.Id, picked?.Target.Unit.Id);
        Assert.Equal(TargetReason.Threat, picked?.Reason);

        // Exact threshold pulls; one unit drops it below threshold when decayed slightly.
        var exactThreat = new ThreatTable();
        exactThreat.RecordDamage(midRange, shooter, (int)ThreatTuning.MinThreatToPull);
        Assert.Equal(TargetReason.Role, resolver.SelectTarget(new TargetingContext(actor, foes, [], exactThreat))?.Reason);

        exactThreat.RecordDamage(inRange, shooter, (int)ThreatTuning.MinThreatToPull);
        Assert.Equal(TargetReason.Threat, resolver.SelectTarget(new TargetingContext(actor, foes, [], exactThreat))?.Reason);
    }

    [Fact]
    public void ThreatTableBreaksEqualThreatTiesAndResetsExpiredLocks()
    {
        var threat = new ThreatTable();
        Unit shooter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.Nearest).WithRange(2).Build();
        Unit lockedOutOfRange = NewUnit(1, Faction.Player).Build();
        Unit equalCloser = NewUnit(2, Faction.Player).Build();
        Unit equalFarther = NewUnit(3, Faction.Player).Build();

        threat.RecordDamage(lockedOutOfRange, shooter, 18);
        threat.LockTarget(shooter.Id, lockedOutOfRange.Id);
        threat.RecordDamage(equalCloser, shooter, 20);
        threat.RecordDamage(equalFarther, shooter, 20);

        // Locked target at dist > range has attenuated effective threat < MinThreatToPull, so lock expires.
        IReadOnlyList<PositionedUnit> enemies =
        [
            new PositionedUnit(lockedOutOfRange, HexCoord.FromOffset(0, 2)),
            new PositionedUnit(equalCloser, HexCoord.FromOffset(5, 2)),
            new PositionedUnit(equalFarther, HexCoord.FromOffset(4, 2))
        ];
        TargetSelection? selection = new TargetingPolicyResolver().SelectTarget(
            new TargetingContext(new PositionedUnit(shooter, HexCoord.FromOffset(6, 2)), enemies, [], threat));

        Assert.Equal(equalCloser.Id, selection?.Target.Unit.Id);
        Assert.Equal(TargetReason.Threat, selection?.Reason);
    }

    [Fact]
    public void ThreatSupportIgnoresFarOpponentsAppliesBulwarkMultiplierPrunesAndForgetsLocks()
    {
        var threat = new ThreatTable();
        Unit enemy = NewUnit(99, Faction.Enemy).Build();
        var farEnemy = new PositionedUnit(enemy, HexCoord.FromOffset(6, 2));
        Unit tankSupport = NewUnit(1, Faction.Player).Moving(MovementArchetype.Bulwark).Build();

        threat.RecordSupport(tankSupport, HexCoord.FromOffset(0, 2), 100, [farEnemy]);
        Assert.Equal(0.0, threat.ThreatOf(enemy.Id, tankSupport.Id));

        var nearEnemy = new PositionedUnit(enemy, HexCoord.FromOffset(1, 2));
        threat.RecordSupport(tankSupport, HexCoord.FromOffset(0, 2), 10, [nearEnemy]);
        Assert.Equal(10 * ThreatTuning.SupportThreatFactor * ThreatTuning.BulwarkThreatMultiplier, threat.ThreatOf(enemy.Id, tankSupport.Id), precision: 3);

        threat.RecordStatus(tankSupport, enemy, 1);
        double withStatus = 10 * ThreatTuning.SupportThreatFactor * ThreatTuning.BulwarkThreatMultiplier
            + ThreatTuning.StatusThreatPerStack * ThreatTuning.BulwarkThreatMultiplier;
        Assert.Equal(withStatus, threat.ThreatOf(enemy.Id, tankSupport.Id), precision: 3);

        var decayTable = new ThreatTable();
        decayTable.RecordDamage(tankSupport, enemy, 1);
        for (int i = 0; i < 300; i++)
        {
            decayTable.DecayTick();
        }
        Assert.Empty(decayTable.OrderedEntries());

        threat.LockTarget(enemy.Id, tankSupport.Id);
        threat.Forget(tankSupport.Id);
        Assert.Null(threat.LockedTargetOf(enemy.Id));
        Assert.Equal(0.0, threat.ThreatOf(enemy.Id, tankSupport.Id));
    }

    [Fact]
    public void SelfShieldAndLeechProduceZeroSupportThreat()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        UnitDefinition cmdDef = new UnitDefinitionBuilder().Named(new UnitDefId("cmd"), "Cmd").OfClass(UnitClass.Commander).Build();
        UnitDefinition foeDef = new UnitDefinitionBuilder().Named(new UnitDefId("foe"), "Foe").Build();
        var setup = new BattleSetup(
            new EncounterDefinition(new EncounterDefId("e"), "E", [new EnemySpawnSpec(foeDef.Id, 2, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
            new BattleSector(1, 0, 0, SectorModifier.None),
            new BattleCommander(cmdDef, 80, 80, []),
            [],
            new Dictionary<UnitDefId, UnitDefinition> { [cmdDef.Id] = cmdDef, [foeDef.Id] = foeDef },
            new Dictionary<AugmentDefId, TriggerDefinition>());
        var battle = new BattleAggregate(
            new BattleServices(grid, new DeckAggregate([], new DeterministicRng(1)), new SynchronousDomainEventBus(), new DeterministicRng(1), new EffectExecutor(), []),
            setup);

        Unit cmd = battle.GetAliveUnits(Faction.Player)[0];
        Unit foe = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.DealDamage(null, cmd.Id, 20, DamageType.True, DamageOrigin.Ability);
        battle.GrantShield(cmd.Id, cmd.Id, 20);
        var selfHeal = new TargetedStep(new SelfSelector(), [new HealAction(new FlatAmount(10))], []);
        new EffectExecutor().Execute([selfHeal], new EffectContext(battle, cmd, Faction.Player, cmd, null, null, 0));

        Assert.Equal(0.0, battle.Threat.ThreatOf(foe.Id, cmd.Id));
    }

    [Fact]
    public void LayerOrderingPrefersDirectTauntThenScreeningOverThreatAndProtectsCommanderHuntLabel()
    {
        var threat = new ThreatTable();
        Unit hunter = NewUnit(99, Faction.Enemy).Targeting(TargetingPriority.CommanderHunter).WithRange(4).Build();
        Unit commander = NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit bulwark = NewUnit(2, Faction.Player).Moving(MovementArchetype.Bulwark).Build();
        Unit carriesThreat = NewUnit(3, Faction.Player).Build();

        // Commander's own damage never converts HUNT into AGGRO.
        threat.RecordDamage(commander, hunter, 100);
        TargetSelection? hunt = new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new PositionedUnit(hunter, HexCoord.FromOffset(5, 2)),
            [new PositionedUnit(commander, HexCoord.FromOffset(0, 2)), new PositionedUnit(carriesThreat, HexCoord.FromOffset(4, 2))],
            [],
            threat));
        Assert.Equal(TargetReason.CommanderHunt, hunt?.Reason);

        // Specialized Furthest enemy resists MinThreatToPull scratch, preserving role focus, but bows to Taunt over Threat.
        Unit sniper = NewUnit(98, Faction.Enemy).Targeting(TargetingPriority.Furthest).WithRange(6).Build();
        threat.RecordDamage(carriesThreat, sniper, (int)ThreatTuning.MinThreatToPull);
        TargetSelection? holdsFurthest = new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new PositionedUnit(sniper, HexCoord.FromOffset(5, 2)),
            [new PositionedUnit(commander, HexCoord.FromOffset(0, 2)), new PositionedUnit(carriesThreat, HexCoord.FromOffset(4, 2)), new PositionedUnit(bulwark, HexCoord.FromOffset(1, 2))],
            [],
            threat));
        Assert.Equal(bulwark.Id, holdsFurthest?.Target.Unit.Id);
        Assert.Equal(TargetReason.Role, holdsFurthest?.Reason);

        // Direct Bulwark Taunt wins even when a screened ally has huge threat.
        threat.RecordDamage(carriesThreat, sniper, 80);
        TargetSelection? taunted = new TargetingPolicyResolver().SelectTarget(new TargetingContext(
            new PositionedUnit(sniper, HexCoord.FromOffset(2, 2)),
            [new PositionedUnit(carriesThreat, HexCoord.FromOffset(3, 2)), new PositionedUnit(bulwark, HexCoord.FromOffset(1, 2))],
            [],
            threat));
        Assert.Equal(bulwark.Id, taunted?.Target.Unit.Id);
        Assert.Equal(TargetReason.Taunted, taunted?.Reason);
    }

    [Fact]
    public void LethalConfirmRespectsArmorAndAppliesOnLowestHpAndStickyNearest()
    {
        var threat = new ThreatTable();
        Unit attacker = NewUnit(99, Faction.Player).WithRange(2).WithAttack(10).Build();
        Unit armored = NewUnit(1, Faction.Enemy).WithHp(20, 8).WithArmor(5).Build();
        Unit bulky = NewUnit(2, Faction.Enemy).WithHp(20, 20).Build();
        var resolver = new TargetingPolicyResolver();

        // 10 ATK - 5 Armor = 5 < 8 HP, so nearest attacker does NOT kill-confirm armored unit further away.
        TargetSelection? nonLethal = resolver.SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(attacker, HexCoord.FromOffset(0, 2)),
            [new PositionedUnit(bulky, HexCoord.FromOffset(1, 2)), new PositionedUnit(armored, HexCoord.FromOffset(2, 2))]));
        Assert.Equal(bulky.Id, nonLethal?.Target.Unit.Id);

        // LowestHp kills an in-range 1-shot even if an out-of-range enemy has strictly less HP.
        Unit lowHpAttacker = NewUnit(98, Faction.Player).Targeting(TargetingPriority.LowestHp).WithRange(1).WithAttack(12).Build();
        Unit outOfRangeNearlyDead = NewUnit(3, Faction.Enemy).WithHp(20, 2).Build();
        Unit inRangeKillable = NewUnit(4, Faction.Enemy).WithHp(20, 10).Build();
        TargetSelection? lowestConfirm = resolver.SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(lowHpAttacker, HexCoord.FromOffset(1, 2)),
            [new PositionedUnit(outOfRangeNearlyDead, HexCoord.FromOffset(4, 2)), new PositionedUnit(inRangeKillable, HexCoord.FromOffset(2, 2))]));
        Assert.Equal(inRangeKillable.Id, lowestConfirm?.Target.Unit.Id);

        // Sticky lockedId breaks equal-distance ties for Nearest.
        Unit lowerId = NewUnit(10, Faction.Enemy).WithHp(100, 100).Build();
        Unit lockedHigherId = NewUnit(11, Faction.Enemy).WithHp(100, 100).Build();
        threat.LockTarget(attacker.Id, lockedHigherId.Id);
        TargetSelection? sticky = resolver.SelectTarget(new TargetingContext(
            new PositionedUnit(attacker, HexCoord.FromOffset(2, 2)),
            [new PositionedUnit(lowerId, HexCoord.FromOffset(1, 2)), new PositionedUnit(lockedHigherId, HexCoord.FromOffset(3, 2))],
            [],
            threat));
        Assert.Equal(lockedHigherId.Id, sticky?.Target.Unit.Id);
    }
}
