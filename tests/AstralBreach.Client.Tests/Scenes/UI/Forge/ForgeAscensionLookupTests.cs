using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

/// <summary>A pick is only ever made on a shown offer or unit, so asking the ascend tab for one it doesn't show is a bug.</summary>
public sealed class ForgeAscensionLookupTests
{
    private static readonly ForgeAscendOfferModel Offer = new(
        ForgeAscensionTributeKind.AstralBullion,
        "Bullion",
        "veteran",
        "apex",
        "header",
        new ForgeAscensionSacrificesSnapshot(ForgeSacrificeKind.None, DestroysNothing: true, [], []),
        new ForgeAscendOfferChoices([], new ForgeAscendSharedSacrifices([], DefaultLedgerNote: "ledger")));

    private static readonly ForgeAscensionModel Ascension = new([Offer], "tab", "tributes", "choose");

    [Fact]
    public void AnOfferTheTabShowsIsFound() => Assert.Same(Offer, Ascension.OfferFor(ForgeAscensionTributeKind.AstralBullion));

    [Fact]
    public void AnOfferTheTabDoesNotShowIsReported() =>
        Assert.Throws<InvalidOperationException>(() => Ascension.OfferFor(ForgeAscensionTributeKind.BloodTithe));

    [Fact]
    public void AUnitTheOfferDoesNotShowIsReported() =>
        Assert.Throws<InvalidOperationException>(() => Offer.TargetFor(new RunCardId(7)));
}
