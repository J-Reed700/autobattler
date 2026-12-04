using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle;

// The run stands on its star chart, so it has no battle to settle and no reward to claim or finish: the run refuses
// each of those operations. A stand-in for the game's completion shows a battle settled.
public sealed class BattleRunPresenterTests
{
    private readonly List<string> _reported = [];
    private readonly IContentCatalog _catalog = ShippedContent.Catalog;
    private readonly RunSession _run;

    public BattleRunPresenterTests()
    {
        _run = TestRuns.Start(_catalog);
    }

    [Fact]
    public void SwitchingTheModeTurnsAClashRunIntoABlitzAndBack()
    {
        BattleRunPresenter presenter = Presenter();

        Assert.True(presenter.SwitchMode());
        Assert.Equal(BattleModeKind.RealtimeBlitz, _run.GetSnapshot().Settings.Mode);
        Assert.True(presenter.SwitchMode());
        Assert.Equal(BattleModeKind.TacticalClash, _run.GetSnapshot().Settings.Mode);
        Assert.Empty(_reported);
    }

    [Fact]
    public void SettlingTheBattleIsTheGamesCompletion()
    {
        int completions = 0;
        var presenter = new BattleRunPresenter(
            _run,
            () =>
            {
                completions++;
                return new RunOperationResult(RunOperationError.None);
            },
            _reported.Add);

        Assert.True(presenter.CompleteBattle());
        Assert.Equal(1, completions);
        Assert.Empty(_reported);
    }

    [Fact]
    public void ARefusedSettlementIsReported()
    {
        MetaProgression player = MetaProgression.Unsaved(_catalog);
        var presenter = new BattleRunPresenter(_run, () => BattleCompleter.CompleteActiveBattle(_run, player), _reported.Add);

        Assert.False(presenter.CompleteBattle());

        Assert.Equal(
            "The run refused to complete its ended battle (NoActiveBattle), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ARefusedRelicClaimIsReported()
    {
        Assert.False(Presenter().ClaimRelic());

        Assert.Equal(
            "The run refused to give the reward's relic (NoPendingReward), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ARefusedGearClaimIsReported()
    {
        Assert.False(Presenter().ClaimItem());

        Assert.Equal(
            "The run refused to give the reward's gear (NoPendingReward), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ARefusedCardClaimIsReportedWithItsCard()
    {
        Assert.False(Presenter().ClaimCard(new CardDefId("card_mana_relay")));

        Assert.Equal(
            "The run refused to add the reward card card_mana_relay to the deck (NoPendingReward), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ARefusedFinishIsReported()
    {
        Assert.False(Presenter().FinishReward());

        Assert.Equal(
            "The run refused to finish the battle's reward (WrongPhase), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    private BattleRunPresenter Presenter() => new(_run, () => new RunOperationResult(RunOperationError.None), _reported.Add);
}
