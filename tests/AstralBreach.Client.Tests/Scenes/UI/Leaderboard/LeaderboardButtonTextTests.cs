using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardButtonTextTests
{
    [Fact]
    public void FormatsButtonTextWithOrWithoutRuns()
    {
        var empty = new RunRecordsSnapshot(0, 0, null, new Dictionary<CommanderDefId, int>(), BestScore: null, BestGrade: null, new WinStreakSnapshot(0, 0));
        var populated = new RunRecordsSnapshot(3, 2, 3, new Dictionary<CommanderDefId, int>(), BestScore: 5420, RunGrade.SPlus, new WinStreakSnapshot(1, 2));

        Assert.Equal("LEADERBOARD", LeaderboardButtonText.ForTitle(empty));
        Assert.Equal("LEADERBOARD · 5,420", LeaderboardButtonText.ForTitle(populated));
    }
}
