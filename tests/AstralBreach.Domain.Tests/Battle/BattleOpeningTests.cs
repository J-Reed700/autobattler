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
        builder.Grid.TryPlace(new UnitId(999), CommanderStart);

        InvalidOperationException refusal = Assert.Throws<InvalidOperationException>(builder.Build);

        Assert.Equal("Failed to place Player Commander.", refusal.Message);
    }

    [Fact]
    public void ARelicCannotTakeTheEnergyCapBelowOneOnTheWay()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithRelic(new RelicPassiveModifiers(new RelicCommandModifiers(BonusMaxEnergy: -20)))
            .WithRelic(new RelicPassiveModifiers(new RelicCommandModifiers(BonusMaxEnergy: 5)))
            .Build();

        Assert.Equal(6, battle.MaxEnergy);
    }

    [Fact]
    public void ARelicsNegativeStartingStarsAndConduitCountForNothing()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithRelic(new RelicPassiveModifiers(Battle: new RelicBattleModifiers(StartingStars: -3, StartingConduit: -3, ConduitOnPolarityShift: -3)))
            .WithRelic(new RelicPassiveModifiers(Battle: new RelicBattleModifiers(StartingStars: 2, StartingConduit: 2, ConduitOnPolarityShift: 2)))
            .Build();

        Assert.Equal(2, battle.Stars);
        Assert.Equal(2, battle.Conduit);
        Assert.Equal(2, battle.ConduitOnPolarityShift);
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
        var expected = new BattlefieldGrid();
        expected.TryPlace(new UnitId(1), CommanderStart);
        expected.TryPlace(new UnitId(2), EnemyHex);

        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2), new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2))
            .Build();

        IReadOnlyList<Unit> enemies = battle.GetAliveUnits(Faction.Enemy);
        Assert.Equal(2, enemies.Count);
        Assert.Equal(EnemyHex, battle.Grid.GetUnitPosition(enemies[0].Id));
        Assert.Equal(expected.FindNearestOpenHex(EnemyHex), battle.Grid.GetUnitPosition(enemies[1].Id));
    }

    [Fact]
    public void AnOpeningEnemyWithNoOpenHexLeftDoesNotArrive()
    {
        int hexes = new BattlefieldGrid().AllHexes.Count;
        EnemySpawnSpec[] spawns = [.. Enumerable.Repeat(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2), hexes)];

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
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2), new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 1, SpawnPulse: 5))
            .AtSector(actNumber: 1, floorIndex: 0, breachDepth: 4, SectorModifier.None)
            .Build();

        Assert.Equal(4, battle.NextWavePulse);
        Assert.Equal(4, battle.TotalWaves);
        Assert.Equal(1, battle.NextWaveCount);
    }

    [Fact]
    public void AnOpeningEnemyMissingFromTheUnitCatalogIsAFault()
    {
        var builder = new BattleBuilder().WithSpawns(new EnemySpawnSpec(MissingUnitId, 5, 2));

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(builder.Build);

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AWaveEnemyMissingFromTheUnitCatalogIsAFaultWhenItIsDue()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2), new EnemySpawnSpec(MissingUnitId, 6, 1, SpawnPulse: 2))
            .Build();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks));

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }
}
