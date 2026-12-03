using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class DeployHexChoiceTests
{
    private const string BoneDrone = "card_bone_drone";

    [Fact]
    public void FrontlinersTakeTheFrontColumnsMiddleHexAndTheRestTheMiddleColumns()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone);
        var choice = new DeployHexChoice(new SessionDeployZone(battle.Session), battle.Session.Board);

        Assert.Equal(HexCoord.FromOffset(2, 2), choice.FirstOpen(choice.FrontlineColumns));
        Assert.Equal(HexCoord.FromOffset(1, 2), choice.FirstOpen(choice.BacklineColumns));
    }

    [Fact]
    public void ATakenMiddleHexMovesTheChoiceOneRowDown()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone);
        battle.Deploy(BoneDrone, 2, 2);
        var choice = new DeployHexChoice(new SessionDeployZone(battle.Session), battle.Session.Board);

        Assert.Equal(HexCoord.FromOffset(2, 3), choice.FirstOpen(choice.FrontlineColumns));
    }

    [Fact]
    public void AnEarlierColumnWinsOverAMoreCentralRow()
    {
        var choice = new DeployHexChoice(new OpenHexesZone((2, 5), (0, 2)), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Equal(HexCoord.FromOffset(2, 5), choice.FirstOpen(choice.FrontlineColumns));
        Assert.Equal(HexCoord.FromOffset(0, 2), choice.FirstOpen(choice.BacklineColumns));
    }

    [Fact]
    public void WithThePreferredColumnsFullAnyOpenHexWillDo()
    {
        var choice = new DeployHexChoice(new OpenHexesZone((5, 5)), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Equal(HexCoord.FromOffset(5, 5), choice.FirstOpen(choice.FrontlineColumns));
    }

    [Fact]
    public void AFullZoneHasNoHex()
    {
        var choice = new DeployHexChoice(new OpenHexesZone(), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Null(choice.FirstOpen(choice.BacklineColumns));
    }

    // The shipped board is 7 columns by 6 rows with the player's zone on columns 0 to 2: the order the bot always used.
    [Fact]
    public void OnTheShippedBoardTheOrdersAreTheFixedOnesTheBotAlwaysUsed()
    {
        var choice = new DeployHexChoice(new OpenHexesZone(), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Equal([2, 3, 1, 4, 0, 5], choice.MiddleFirstRows.ToArray());
        Assert.Equal([2, 1, 0], choice.FrontlineColumns.ToArray());
        Assert.Equal([1, 0, 2], choice.BacklineColumns.ToArray());
        Assert.Equal(HexCoord.FromOffset(2, 2), choice.FullZoneAim);
    }
}
