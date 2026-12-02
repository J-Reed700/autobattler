using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class SummonPlacementTests
{
    private const string TidalBrood = "card_bone_tide";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(TidalBrood));

    [Fact]
    public void SummonsAimWhereAFrontlineUnitWouldDeploy() =>
        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(1, 5)), Aim(new OpenHexesZone((0, 2), (1, 5))));

    [Fact]
    public void WithTheZoneFullSummonsAimAtTheMiddleOfTheFrontColumn() =>
        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(2, 2)), Aim(new OpenHexesZone()));

    private static TargetChoice Aim(IPlayerDeployZone zone)
    {
        StagedBattle battle = StagedBattle.With(TidalBrood);
        var placement = new SummonPlacement(new DeployHexChoice(zone, battle.Session.Board));
        return placement.Choose(new OrderPlay(battle.InHand(TidalBrood), Order, battle.View()));
    }
}
