using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.ActTransition;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.ActTransition;

public sealed class ActTransitionStateTests
{
    [Fact]
    public void BeforeARefreshThereIsNothingToShowAndNoCosmetics()
    {
        var state = new ActTransitionState();

        Assert.False(state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => state.Shown);
        Assert.Throws<InvalidOperationException>(() => state.Catalog);
        Assert.Same(HeroCosmeticsSnapshot.Empty, state.Cosmetics);
    }

    [Fact]
    public void TheLatestRefreshIsShownWithItsCatalogAndCosmeticsUntilTheCommanderIsDressed()
    {
        IContentCatalog catalog = ShippedContent.Catalog;
        ActTransitionModel shown = Model();
        HeroCosmeticsSnapshot given = HeroCosmeticsSnapshot.Empty with { };
        HeroCosmeticsSnapshot dressed = HeroCosmeticsSnapshot.Empty with { };
        var state = new ActTransitionState();

        state.Refresh(shown, catalog, given);
        Assert.True(state.Refreshed);
        Assert.Same(shown, state.Shown);
        Assert.Same(catalog, state.Catalog);
        Assert.Same(given, state.Cosmetics);

        state.Dress(dressed);
        Assert.Same(dressed, state.Cosmetics);
        Assert.Same(shown, state.Shown);
    }

    private static ActTransitionModel Model() => new(
        "bg_act_map",
        new TransitionHeaderModel("ACT I COMPLETE", "Title", "Subtitle"),
        new TransitionVaultModel("SANCTUM ARMORY  ·  VAULT DEPLETED", TransitionTone.TextSecondary, Depleted: true, []),
        Trophy: null,
        new CommanderDefId("vaelis"),
        new TransitionReadinessModel("60/75", TransitionTone.HpGreen, "120", "0 CARDS", "D0", AwakenedBounty: null),
        new ActTransitionThresholdSnapshot(ActTransitionKind.Standard, CanExtract: false));
}
