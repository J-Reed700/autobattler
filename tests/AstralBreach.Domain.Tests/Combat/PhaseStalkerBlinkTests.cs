using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing tests for PhaseStalker defender-screened opening blink and post-blink recovery.
/// </summary>
public sealed class PhaseStalkerBlinkTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void CommanderHunterBlinksToCommanderOnlyWhenNoNonCommanderDefendersSurvive()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();

        HexCoord cmdPos = HexCoord.FromOffset(1, 2);
        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);

        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmd, cmdPos),
            [new(cmd, cmdPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, cmdPos.DistanceTo(blink.Destination!.Value));
    }

    [Fact]
    public void CommanderHunterAnchorBreaksEqualCommanderDistanceTiesByAscendingUnitId()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit lowId = NewUnit(3, Faction.Player).Build();
        Unit highId = NewUnit(4, Faction.Player).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord highPos = HexCoord.FromOffset(2, 0);
        HexCoord lowPos = HexCoord.FromOffset(2, 4);
        Assert.Equal(cmdPos.DistanceTo(highPos), cmdPos.DistanceTo(lowPos));
        Assert.True(highPos.DistanceTo(lowPos) > 2);

        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(highId.Id, highPos, UnitFootprint.Single);
        grid.TryPlace(lowId.Id, lowPos, UnitFootprint.Single);

        // Pass highId before lowId so dropping .ThenBy(e => e.Unit.Id) picks highId instead.
        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmd, cmdPos),
            [new(cmd, cmdPos), new(highId, highPos), new(lowId, lowPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, lowPos.DistanceTo(blink.Destination!.Value));
        Assert.True(highPos.DistanceTo(blink.Destination.Value) > 1);
    }

    /// <summary>
    /// A LowestHp stalker blinks beside the enemy with the least health plus shield: the shielded one has the least HP
    /// but more in all. Of the two left as low, the lower ID, listed last, is the anchor.
    /// </summary>
    [Fact]
    public void LowestHpAnchorIsTheLeastHealthPlusShieldThenTheLowerId()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit stalker = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.LowestHp).Build();
        Unit shielded = NewUnit(2, Faction.Player).WithHp(100, 30).Build();
        _ = shielded.AddShield(40);
        Unit higherId = NewUnit(5, Faction.Player).WithHp(100, 50).Build();
        Unit lowerId = NewUnit(4, Faction.Player).WithHp(100, 50).Build();
        HexCoord stalkerPos = HexCoord.FromOffset(6, 2);
        PositionedUnit[] foes =
        [
            new(shielded, HexCoord.FromOffset(0, 0)),
            new(higherId, HexCoord.FromOffset(0, 5)),
            new(lowerId, HexCoord.FromOffset(3, 2)),
        ];
        Assert.True(shielded.CurrentHp < lowerId.CurrentHp);
        grid.TryPlace(stalker.Id, stalkerPos, UnitFootprint.Single);
        foreach (PositionedUnit foe in foes)
        {
            grid.TryPlace(foe.Unit.Id, foe.Pos, UnitFootprint.Single);
        }

        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new(stalker, stalkerPos), foes[0], foes, [], grid, EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal([2, 2, 1], foes.Select(foe => Math.Min(2, foe.Pos.DistanceTo(blink.Destination!.Value))));
    }

    [Fact]
    public void CommanderHunterBlinkThrowsWhenMultipleEnemyCommandersExist()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmdA = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit cmdB = NewUnit(3, Faction.Player).OfClass(UnitClass.Commander).Build();

        HexCoord cmdAPos = HexCoord.FromOffset(0, 1);
        HexCoord cmdBPos = HexCoord.FromOffset(0, 3);
        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmdA.Id, cmdAPos, UnitFootprint.Single);
        grid.TryPlace(cmdB.Id, cmdBPos, UnitFootprint.Single);

        Assert.Throws<InvalidOperationException>(() => policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmdA, cmdAPos),
            [new(cmdA, cmdAPos), new(cmdB, cmdBPos)],
            [],
            grid,
            EmptyThreatTable.Instance)));
    }

    [Fact]
    public void BlinkRecoveryDisablesCanCastAbilityUntilRecoveryExpires()
    {
        var ability = new AbilityDefinition(new AbilityDefId("ab_strike"), "Strike", "d", []);
        UnitDefinition def = new UnitDefinitionBuilder()
            .Named(new UnitDefId("stk_cast"), "Stalker")
            .Moving(MovementArchetype.PhaseStalker)
            .WithMaxHp(100)
            .WithMaxMana(20)
            .WithAbility(ability)
            .Build();
        var unit = new Unit(new UnitId(1), def, Faction.Enemy);
        unit.AddMana(20);
        Assert.True(unit.CanCastAbility);

        unit.StartBlinkRecovery(2);
        Assert.False(unit.CanCastAbility);

        unit.CountCooldownsDown();
        Assert.False(unit.CanCastAbility);

        unit.CountCooldownsDown();
        Assert.True(unit.CanCastAbility);
    }

    [Fact]
    public void PhaseStalkerRecoversAfterOpeningBlinkBeforeAttackingOrMoving()
    {
        BattleAggregate battle = BuildStalkerRecoveryBattle(out Unit guard, out Unit stalker);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        var tickService = new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());

        while (!stalker.HasPerformedOpeningBlink)
        {
            tickService.StepTick(battle);
        }

        Assert.Equal(PhaseStalkerMovementPolicy.BlinkRecoveryTicks, stalker.BlinkRecoveryTicks);
        Assert.True(stalker.IsRecoveringFromBlink);
        HexCoord landedPos = battle.Grid.GetUnitPosition(stalker.Id)!.Value;
        Assert.Equal(1, landedPos.DistanceTo(HexCoord.FromOffset(2, 2)));

        int cmdHp = battle.PlayerCommander.CurrentHp;
        int guardHp = guard.CurrentHp;
        for (int i = 0; i < PhaseStalkerMovementPolicy.BlinkRecoveryTicks - 1; i++)
        {
            tickService.StepTick(battle);
            Assert.Equal(landedPos, battle.Grid.GetUnitPosition(stalker.Id));
            Assert.Equal(cmdHp, battle.PlayerCommander.CurrentHp);
            Assert.Equal(guardHp, guard.CurrentHp);
        }

        tickService.StepTick(battle);
        Assert.False(stalker.IsRecoveringFromBlink);
        Assert.True(battle.PlayerCommander.CurrentHp < cmdHp || guard.CurrentHp < guardHp || battle.Grid.GetUnitPosition(stalker.Id) != landedPos);
    }

    private static BattleAggregate BuildStalkerRecoveryBattle(out Unit guard, out Unit stalker)
    {
        UnitDefinition cmdDef = new UnitDefinitionBuilder().Named(new UnitDefId("cmd"), "Cmd").OfClass(UnitClass.Commander).WithMaxHp(200).WithAttack(0).WithMaxMana(0).Build();
        UnitDefinition guardDef = new UnitDefinitionBuilder().Named(new UnitDefId("grd"), "Guard").OfClass(UnitClass.Champion).Moving(MovementArchetype.Anchor).WithMaxHp(200).WithAttack(0).WithMaxMana(0).Build();
        UnitDefinition stalkerDef = new UnitDefinitionBuilder().Named(new UnitDefId("stk"), "Stalker").Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).WithMaxHp(100).WithAttack(15).WithRange(1).WithMaxMana(0).Build();

        var rng = new DeterministicRng(42UL);
        var units = new Dictionary<UnitDefId, UnitDefinition> { [cmdDef.Id] = cmdDef, [guardDef.Id] = guardDef, [stalkerDef.Id] = stalkerDef };
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(BattlefieldLayout.Standard7x6), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                new EncounterDefinition(new EncounterDefId("e_stk"), "Stalker", [new EnemySpawnSpec(stalkerDef.Id, 6, 2, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmdDef, 200, 200, []),
                [],
                units,
                new Dictionary<AugmentDefId, TriggerDefinition>()));

        guard = battle.TryDeployUnitFromCard(guardDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain)!;
        stalker = battle.GetAliveUnits(Faction.Enemy).Single();
        return battle;
    }
}
