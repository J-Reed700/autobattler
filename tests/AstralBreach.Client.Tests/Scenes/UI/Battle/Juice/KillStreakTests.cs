using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Juice;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice;

public sealed class KillStreakTests
{
    private static readonly StreakCallout KillStreakCallout = new("3× KILL STREAK!", BattleTone.KineticCrimson, CameraPunch: 0.40f);
    private static readonly StreakCallout QuadBreakCallout = new("QUAD BREAK!", BattleTone.AccentBrassBright, CameraPunch: 0.55f);

    [Fact]
    public void ANewPulseHasNoKillsAndNothingCalled()
    {
        Assert.Equal(new KillStreak(Kills: 0, CalledTier: 0), KillStreak.None);
        Assert.Null(KillStreak.None.Due);
    }

    [Fact]
    public void AKillCountsOneMore()
    {
        Assert.Equal(new KillStreak(Kills: 3, CalledTier: 3), new KillStreak(Kills: 2, CalledTier: 3).WithKill());
    }

    [Fact]
    public void TwoKillsAreNoStreak()
    {
        Assert.Null(Kills(2).Due);
    }

    [Fact]
    public void ThreeKillsCallAKillStreakOnce()
    {
        KillStreak three = Kills(3);

        Assert.Equal(KillStreakCallout, three.Due);
        Assert.Equal(new KillStreak(Kills: 3, CalledTier: 3), three.Called());
        Assert.Null(three.Called().Due);
    }

    [Fact]
    public void AFourthKillCallsAQuadBreakOnce()
    {
        KillStreak four = Kills(3).Called().WithKill();

        Assert.Equal(QuadBreakCallout, four.Due);
        Assert.Null(four.Called().WithKill().Due);
    }

    [Fact]
    public void FourKillsAtOnceGoStraightToTheQuadBreak()
    {
        KillStreak four = Kills(4);

        Assert.Equal(QuadBreakCallout, four.Due);
        Assert.Equal(new KillStreak(Kills: 4, CalledTier: 4), four.Called());
    }

    [Fact]
    public void CallingAStreakWithNothingDueLeavesItAsItWas()
    {
        Assert.Equal(Kills(2), Kills(2).Called());
        Assert.Equal(Kills(3).Called(), Kills(3).Called().Called());
    }

    private static KillStreak Kills(int count)
    {
        KillStreak streak = KillStreak.None;
        for (int kill = 0; kill < count; kill++)
        {
            streak = streak.WithKill();
        }

        return streak;
    }
}
