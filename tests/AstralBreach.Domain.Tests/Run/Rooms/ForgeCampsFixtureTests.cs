using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The shared forge-camp fixture keeps to the rule that a camp offers at least the fewest it can fill.</summary>
public sealed class ForgeCampsFixtureTests
{
    [Fact]
    public void ACampOffersWhatItIsAskedForFirstAndReachesTheFewestACampOffers()
    {
        ForgeCampState camp = ForgeCamps.Offering(ForgeAscensionTributeKind.UnitCannibalize);

        Assert.Equal(ForgeAscensionTributeKind.UnitCannibalize, camp.AscensionTributes[0]);
        Assert.Equal(ForgeCampState.MinimumTributeOfferCount, camp.AscensionTributes.Count);
        Assert.Equal(camp.AscensionTributes.Count, camp.AscensionTributes.Distinct().Count());
    }

    [Fact]
    public void ACampAlreadyAtTheFewestIsNotPadded()
    {
        ForgeAscensionTributeKind[] asked = [.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.MinimumTributeOfferCount)];

        Assert.Equal(asked, ForgeCamps.Offering(asked).AscensionTributes);
    }
}
