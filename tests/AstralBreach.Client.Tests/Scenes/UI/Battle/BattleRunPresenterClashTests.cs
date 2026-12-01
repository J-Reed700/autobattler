using AstralBreach.Application.Services;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle;

/// <summary>The run stands in its first battle's opening command phase: the presenter starts and plays its clash, and reports what the battle refuses.</summary>
public sealed class BattleRunPresenterClashTests
{
    private readonly List<string> _reported = [];
    private readonly RunSession _run = TestRuns.InBattle(TestContent.LoadCatalog());

    private BattleSession Battle => _run.ActiveBattle ?? throw new InvalidOperationException("The run has no battle.");

    [Fact]
    public void TheClashStartsAndPlays()
    {
        BattleRunPresenter presenter = Presenter();

        Assert.True(presenter.StartClash(Battle));
        Assert.True(presenter.AdvanceClash(Battle, ticks: 1));

        Assert.Equal((BattlePhase.ClashPulse, 1), (Battle.GetSnapshot().Flow.Phase, Battle.GetSnapshot().Flow.CurrentTick));
        Assert.Empty(_reported);
    }

    [Fact]
    public void ARefusedClashStartIsReported()
    {
        BattleRunPresenter presenter = Presenter();
        Assert.True(presenter.StartClash(Battle));

        Assert.False(presenter.StartClash(Battle));

        Assert.Equal(
            "The battle refused to start a clash pulse (ClashPulseNotAllowed), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    [Fact]
    public void ARefusedAdvanceIsReported()
    {
        Assert.False(Presenter().AdvanceClash(Battle, ticks: -1));

        Assert.Equal(
            "The battle refused to advance its clash by -1 ticks (NegativeTickCount), so the battle screen stays as it was.",
            Assert.Single(_reported));
    }

    private BattleRunPresenter Presenter() => new(_run, () => new RunOperationResult(RunOperationError.None), _reported.Add);
}
