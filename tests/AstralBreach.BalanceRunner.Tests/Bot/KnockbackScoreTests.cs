using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class KnockbackScoreTests
{
    private const string BoneDrone = "card_bone_drone";

    [Fact]
    public void PushingAnEnemyOffTheBoardScoresTheEdgeCollision()
    {
        BoardView view = StagedBattle.With(BoneDrone).View();
        UnitSnapshot marksman = StagedBattle.UnitAt(view, 6, 2);

        // The marksman stands on the last column, so a push east from the commander leaves the board.
        Assert.Equal(100, KnockbackScore.Of(marksman, view.Commander.Position, 1, view));
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 10)]
    [InlineData(3, 100)]
    public void APushScoresWhatItMeetsWithinItsDistance(int distance, int expected)
    {
        BoardView view = StagedBattle.With(BoneDrone).View();
        UnitSnapshot trooper = StagedBattle.UnitAt(view, 4, 1);

        // East of the trooper lie two open hexes, then the board's edge.
        Assert.Equal(expected, KnockbackScore.Of(trooper, view.Commander.Position, distance, view));
    }

    [Fact]
    public void APushOfNoDistanceIsScoredAsOneHex()
    {
        BoardView view = StagedBattle.With(BoneDrone).View();
        UnitSnapshot marksman = StagedBattle.UnitAt(view, 6, 2);

        Assert.Equal(100, KnockbackScore.Of(marksman, view.Commander.Position, 0, view));
    }

    [Fact]
    public void PushingAnEnemyIntoAnAllyScoresAgainstIt()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone);
        battle.Deploy(BoneDrone, 2, 4);
        BoardView view = battle.View();
        UnitSnapshot trooper = StagedBattle.UnitAt(view, 4, 4);

        // Pushed west from behind it, the trooper crosses an open hex and meets the drone.
        Assert.Equal(-80, KnockbackScore.Of(trooper, HexCoord.FromOffset(5, 4), 2, view));
    }

    [Fact]
    public void PushingAnEnemyIntoAnotherEnemyScoresTheSlam()
    {
        BoardView view = StagedBattle.Against("enc_05_corrupted_vanguard", BoneDrone).View();
        UnitSnapshot corruptor = StagedBattle.UnitAt(view, 4, 2);

        // A breach trooper stands north-east of the corruptor, the way a push from the south-west sends it.
        Assert.Equal(150, KnockbackScore.Of(corruptor, HexCoord.FromOffset(3, 3), 1, view));
    }
}
