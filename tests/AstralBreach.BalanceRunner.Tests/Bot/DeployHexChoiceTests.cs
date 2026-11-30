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

        Assert.Equal(HexCoord.FromOffset(2, 2), choice.FirstOpen(DeployHexChoice.FrontlineColumns));
        Assert.Equal(HexCoord.FromOffset(1, 2), choice.FirstOpen(DeployHexChoice.BacklineColumns));
    }

    [Fact]
    public void ATakenMiddleHexMovesTheChoiceOneRowDown()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone);
        battle.Deploy(BoneDrone, 2, 2);
        var choice = new DeployHexChoice(new SessionDeployZone(battle.Session), battle.Session.Board);

        Assert.Equal(HexCoord.FromOffset(2, 3), choice.FirstOpen(DeployHexChoice.FrontlineColumns));
    }

    [Fact]
    public void AnEarlierColumnWinsOverAMoreCentralRow()
    {
        var choice = new DeployHexChoice(new OpenHexesZone((2, 5), (0, 2)), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Equal(HexCoord.FromOffset(2, 5), choice.FirstOpen(DeployHexChoice.FrontlineColumns));
        Assert.Equal(HexCoord.FromOffset(0, 2), choice.FirstOpen(DeployHexChoice.BacklineColumns));
    }

    [Fact]
    public void WithThePreferredColumnsFullAnyOpenHexWillDo()
    {
        var choice = new DeployHexChoice(new OpenHexesZone((5, 5)), StagedBattle.With(BoneDrone).Session.Board);

        Assert.Equal(HexCoord.FromOffset(5, 5), choice.FirstOpen(DeployHexChoice.FrontlineColumns));
    }

    [Fact]
    public void AFullZoneHasNoHex() =>
        Assert.Null(new DeployHexChoice(new OpenHexesZone(), StagedBattle.With(BoneDrone).Session.Board).FirstOpen(DeployHexChoice.BacklineColumns));
}
