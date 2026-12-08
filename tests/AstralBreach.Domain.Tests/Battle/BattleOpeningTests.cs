using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How a battle opens: the commander's hex, the relics' passives, the opening enemies and the waves to come.</summary>
public sealed class BattleOpeningTests
{
    private static readonly HexCoord CommanderStart = HexCoord.FromOffset(0, BattlefieldGrid.DefaultRows / 2);
    private static readonly HexCoord EnemyHex = HexCoord.FromOffset(5, 2);
    private static readonly UnitDefId MissingUnitId = new("unit_net_missing");

    [Fact]
    public void ABattleCannotOpenWhenTheCommandersHexIsTaken()
    {
        var builder = new BattleBuilder();
        builder.Grid.TryPlace(new UnitId(999), CommanderStart, UnitFootprint.Single);

        InvalidOperationException refusal = Assert.Throws<InvalidOperationException>(builder.Build);

        Assert.Equal("Failed to place Player Commander.", refusal.Message);
    }

    [Fact]
    public void TheCommandersItemsShieldItBeforeItsRelicsDo()
    {
        var builder = new BattleBuilder()
            .WithCommanderItem(new ItemDefinition(new ItemDefId("item_net_plate"), "Net Plate", "", Opening: new LoadoutOpening(StartingShield: 7)))
            .WithRelic(new RelicPassiveModifiers(Battle: new RelicBattleModifiers(StartingCommanderShield: 3)));
        RecordingEventListener recorder = RecordingEventListener.AttachTo(builder.Bus);

        BattleAggregate battle = builder.Build();

        int[] shields = [.. recorder.Events.OfType<ShieldGainedEvent>().Select(e => e.Amount)];
        Assert.Equal([7, 3], shields);
        Assert.Equal(10, battle.PlayerCommander.Shield);
    }

    [Fact]
    public void AnOpeningEnemyWhoseHexIsTakenArrivesOnTheNearestOpenHex()
    {
        var expected = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        expected.TryPlace(new UnitId(1), CommanderStart, UnitFootprint.Single);
        expected.TryPlace(new UnitId(2), EnemyHex, UnitFootprint.Single);

        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base))
            .Build();

        IReadOnlyList<Unit> enemies = battle.GetAliveUnits(Faction.Enemy);
        Assert.Equal(2, enemies.Count);
        Assert.Equal(EnemyHex, battle.Grid.GetUnitPosition(enemies[0].Id));
        Assert.Equal(expected.FindNearestOpenHex(EnemyHex), battle.Grid.GetUnitPosition(enemies[1].Id));
    }

    [Fact]
    public void AnOpeningEnemyWithNoOpenHexLeftDoesNotArrive()
    {
        int hexes = new BattlefieldGrid(BattlefieldLayout.Standard7x6).AllHexes.Count;
        EnemySpawnSpec[] spawns = [.. Enumerable.Repeat(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), hexes)];

        BattleAggregate battle = new BattleBuilder().WithSpawns(spawns).Build();

        Assert.Equal(hexes - 1, battle.GetAliveUnits(Faction.Enemy).Count);
        Assert.All(battle.Grid.AllHexes, hex => Assert.True(battle.Grid.IsOccupied(hex)));
    }

    [Fact]
    public void ABattleOfOpeningEnemiesOnlyIsOneWave()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        Assert.Equal(1, battle.TotalWaves);
        Assert.Equal(1, battle.CurrentWave);
        Assert.Null(battle.NextWavePulse);
    }

    [Fact]
    public void DepthFourBringsALateWaveOnePulseSooner()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 1, SpawnPulse: 5, StartingTier: PromotionTiers.Base))
            .AtSector(actNumber: 1, floorIndex: 0, breachDepth: 4, SectorModifier.None)
            .Build();

        Assert.Equal(4, battle.NextWavePulse);
        Assert.Equal(4, battle.TotalWaves);
        Assert.Equal(1, battle.NextWaveCount);
    }

    [Fact]
    public void AnOpeningEnemyMissingFromTheUnitCatalogIsAFault()
    {
        var builder = new BattleBuilder().WithSpawns(new EnemySpawnSpec(MissingUnitId, 5, 2, StartingTier: PromotionTiers.Base));

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(builder.Build);

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AWaveEnemyMissingFromTheUnitCatalogIsAFaultWhenItIsDue()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(MissingUnitId, 6, 1, SpawnPulse: 2, StartingTier: PromotionTiers.Base))
            .Build();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks));

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }
}
