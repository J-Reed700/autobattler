using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Primitives;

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
                new RunEndStatModel("ACT REACHED", "2 / 3", RunEndTone.EnemyAccent),
                new RunEndStatModel("FLOORS CLEARED", "9", RunEndTone.TextPrimary),
                new RunEndStatModel("ENCOUNTERS WON", "7", RunEndTone.TextPrimary),
                new RunEndStatModel("FINAL SALVAGE", "120", RunEndTone.AccentBrass),
                new RunEndStatModel("DECK SIZE", "0", RunEndTone.TextPrimary),
                new RunEndStatModel("RELICS", "0", RunEndTone.TextPrimary),
            ],
            stats);
    }

    [Theory]
    [InlineData(0, "3")]
    [InlineData(1, "3")]
    [InlineData(3, "15")]
    public void EveryEarlierActCountsAsAllOfThisActsFloors(int actNumber, string floorsCleared)
    {
        RunSnapshot run = _runs.Ended(RunPhase.Defeat, actNumber);

        Assert.Equal(floorsCleared, RunEndStats.For(run, RunEndTone.EnemyAccent).Single(stat => stat.Label == "FLOORS CLEARED").Value);
    }
}
