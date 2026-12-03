using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>The battle's flow snapshot answers whether its mode takes cards now, so a screen never asks the mode itself.</summary>
public sealed class BattleFlowSnapshotTests
{
    private const int FrailCommanderHp = 1;
    private const int PulseTicks = 50;
    private const int MostPulses = 200;

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void ATacticalClashTakesCardsOnlyInItsCommandPhase()
    {
        BattleSession battle = Battle(BattleModeKind.TacticalClash);

        Assert.True(battle.GetSnapshot().Flow.CanPlayCards);
        Assert.True(battle.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.False(battle.GetSnapshot().Flow.CanPlayCards);
    }

    [Fact]
    public void ABlitzTakesCardsWhileTheBattleIsOn() => Assert.True(Battle(BattleModeKind.RealtimeBlitz).GetSnapshot().Flow.CanPlayCards);

    [Fact]
    public void ABlitzTakesNoCardsOnceTheBattleIsDecided()
    {
        BattleSession battle = Battle(BattleModeKind.RealtimeBlitz, FrailCommanderHp);
        for (int pulse = 0; pulse < MostPulses && battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress; pulse++)
        {
            Assert.True(battle.Execute(new AdvanceTicksCommand(PulseTicks)).Succeeded);
        }

        BattleSnapshot decided = battle.GetSnapshot();
        Assert.NotEqual(BattleOutcome.InProgress, decided.Flow.Outcome);
        Assert.False(decided.Flow.CanPlayCards);
    }

    private BattleSession Battle(BattleModeKind mode, int? commanderHp = null)
    {
        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Mode = mode };
        return TestHelpers.CreateBattle(
            _catalog,
            commanderHp is { } hp ? setup with { Commander = new BattleCommanderSetup(TestHelpers.CommanderVaelisId, hp, hp, EquippedItemIds: []) } : setup);
    }
}
