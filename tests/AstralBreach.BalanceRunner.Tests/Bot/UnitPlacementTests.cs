using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// With one Bone Drone deployed the bot has two allies, the commander and the drone: too few to promote before deploying.
public sealed class UnitPlacementTests
{
    private const string BoneDrone = "card_bone_drone";

    [Fact]
    public void WithFewAlliesAUnitDeploysWhileTheZoneHasRoom()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone, BoneDrone);
        battle.Deploy(BoneDrone, 2, 2);

        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(0, 0)), Choose(battle, new OpenHexesZone((0, 0))));
    }

    [Fact]
    public void WithTheZoneFullAUnitPromotesItsCopy()
    {
        StagedBattle battle = StagedBattle.With(BoneDrone, BoneDrone);
        battle.Deploy(BoneDrone, 2, 2);

        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(2, 2)), Choose(battle, new OpenHexesZone()));
    }

    [Fact]
    public void WithTheZoneFullAndNoCopyAUnitWaits() =>
        Assert.Equal(TargetChoice.Skip, Choose(StagedBattle.With(BoneDrone), new OpenHexesZone()));

    private static TargetChoice Choose(StagedBattle battle, IPlayerDeployZone zone) =>
        new UnitPlacement(ShippedCatalog.Instance, new DeployHexChoice(zone, battle.Session.Board))
            .Choose(battle.InHand(BoneDrone), battle.View());
}
