using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class DashScoreTests
{
    private const string Bulwark = "card_aegis_bulwark";

    // The commander's nearest enemy is the breach trooper four hexes away: one step scores the move, three end beside
    // the trooper, and a longer dash stops there too.
    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 25)]
    [InlineData(3, 65)]
    [InlineData(6, 65)]
    public void ACommanderDashScoresItsMoveAndTheEnemiesItEndsBeside(int maxSteps, int expected)
    {
        BoardView view = StagedBattle.With(Bulwark).View();

        Assert.Equal(expected, DashScore.Of(view.Commander, maxSteps, view));
    }

    // Deployed on the front column's middle hex, the bulwark is three hexes from the nearest breach trooper; two steps
    // put it beside that trooper alone.
    [Theory]
    [InlineData(0, 25)]
    [InlineData(2, 80)]
    public void AFrontlinerDashScoresMoreThanTheCommanders(int maxSteps, int expected)
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        battle.Deploy(Bulwark, 2, 2);
        BoardView view = battle.View();
        UnitSnapshot bulwark = StagedBattle.UnitAt(view, 2, 2);

        Assert.Equal(expected, DashScore.Of(bulwark, maxSteps, view));
    }

    // Equal-distance neighbors break ties by HexCoord.CompareTo (North-East (2,1) beats East (2,2)), matching Domain movement.
    [Fact]
    public void EqualDistanceStepsBreakTiesByHexCoordOrder()
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        battle.Deploy(Bulwark, 2, 2);
        BoardView raw = battle.View();
        UnitSnapshot bulwark = StagedBattle.UnitAt(raw, 2, 2);

        BoardView view = battle.View(s => s
            .WithPosition(raw.Enemies[0], HexCoord.FromOffset(3, 1))
            .WithPosition(raw.Enemies[1], HexCoord.FromOffset(2, 0))
            .WithPosition(raw.Enemies[2], HexCoord.FromOffset(5, 4)));

        Assert.Equal(
            (2 * DashScore.PerAdjacentEnemy) + DashScore.FrontlinerBonus + DashScore.MovedBonus,
            DashScore.Of(bulwark, maxSteps: 1, view));
    }
}
