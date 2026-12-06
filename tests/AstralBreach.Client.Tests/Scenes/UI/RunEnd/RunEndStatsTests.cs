using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndStatsTests
{
    private readonly RunEndSamples _runs = new();

    [Fact]
    public void TheGridListsSixStatsWithTheActReachedInTheOutcomesAccent()
    {
        IReadOnlyList<RunEndStatModel> stats = RunEndStats.For(_runs.Ended(RunPhase.Defeat, 2), RunEndTone.EnemyAccent);

        Assert.Equal(
            [
                new RunEndStatModel("ACT REACHED", $"2 / {RunActs.Total}", RunEndTone.EnemyAccent),
                new RunEndStatModel("FLOORS CLEARED", "14", RunEndTone.TextPrimary),
                new RunEndStatModel("ENCOUNTERS WON", "7", RunEndTone.TextPrimary),
                new RunEndStatModel("FINAL SALVAGE", "120 ◈", RunEndTone.AccentBrass),
                new RunEndStatModel("DECK SIZE", "0", RunEndTone.TextPrimary),
                new RunEndStatModel("RELICS", "0", RunEndTone.TextPrimary),
            ],
            stats);
    }
}
