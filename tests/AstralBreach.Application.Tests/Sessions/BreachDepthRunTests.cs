using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>A run started at Breach Depth 5 beside one started at Depth 0: what the depth changes in the run and in its first battle.</summary>
public sealed class BreachDepthRunTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 424242UL;

    private readonly RunSnapshot _depthZero;
    private readonly RunSnapshot _depthFive;
    private readonly BattleSnapshot _depthZeroBattle;
    private readonly BattleSnapshot _depthFiveBattle;
    private readonly UnitDefinition _commanderUnit;

    public BreachDepthRunTests(RealContentFixture content)
    {
        RunSession depthZeroRun = content.StartRun(new InMemoryRunRepository(), Seed, breachDepth: 0);
        RunSession depthFiveRun = content.StartRun(new InMemoryRunRepository(), Seed, breachDepth: 5);
        _depthZero = depthZeroRun.GetSnapshot();
        _depthFive = depthFiveRun.GetSnapshot();
        _commanderUnit = content.Catalog.GetUnit(content.Catalog.GetCommander(new CommanderDefId("vaelis")).UnitDefId);

        MapNodeId firstNodeId = _depthFive.Map.Route.ReachableNodeIds[0];
        Assert.Equal(RunOperationError.None, depthZeroRun.SelectMapNode(firstNodeId).Error);
        Assert.Equal(RunOperationError.None, depthFiveRun.SelectMapNode(firstNodeId).Error);
        Assert.NotNull(depthZeroRun.ActiveBattle);
        Assert.NotNull(depthFiveRun.ActiveBattle);
        _depthZeroBattle = depthZeroRun.ActiveBattle.GetSnapshot();
        _depthFiveBattle = depthFiveRun.ActiveBattle.GetSnapshot();
    }

    [Fact]
    public void TheRunSettingsRecordTheBreachDepth()
    {
        Assert.Equal(0, _depthZero.Settings.BreachDepth);
        Assert.Equal(5, _depthFive.Settings.BreachDepth);
    }

    [Fact]
    public void ADepthFiveRunStartsTheCommanderTenMaxHpDown()
    {
        Assert.Equal(_commanderUnit.BaseStats.MaxHp - 10, _depthFive.Commander.MaxHp);
    }

    [Fact]
    public void ADepthFiveRunStartsFifteenSalvageDown()
    {
        Assert.Equal(_depthZero.Inventory.Salvage - 15, _depthFive.Inventory.Salvage);
    }

    [Fact]
    public void ADepthZeroBattleHasNoEnemyBonus()
    {
        Assert.Equal((0, 0), EnemyBonusPercents(_depthZeroBattle.Encounter));
    }

    [Fact]
    public void ADepthFiveBattleGivesEnemiesTwelvePercentMoreMaxHpAndAttack()
    {
        // The first floor's enemies gain exactly the depth's +12% Max HP and Attack.
        Assert.Equal((12, 12), EnemyBonusPercents(_depthFiveBattle.Encounter));
    }

    [Fact]
    public void TheBattleCommanderHasTheRunsReducedMaxHp()
    {
        Assert.Equal(_depthFive.Commander.MaxHp, _depthFiveBattle.Commander.MaxHp);
    }

    private static (int Hp, int Damage) EnemyBonusPercents(EncounterSnapshot encounter) =>
        (encounter.EnemyScaling.HpBonusPercent, encounter.EnemyScaling.DamageBonusPercent);
}
