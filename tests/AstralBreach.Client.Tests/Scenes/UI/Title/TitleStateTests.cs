using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class TitleStateTests
{
    [Fact]
    public void ANewTitleOffersTheFirstCommanderInTacticalClashAtTheSurfaceWithTheHouseSeed()
    {
        var state = new TitleState();
        state.Configure(ShippedContent.Catalog, hasSavedRun: false, FreshMeta());

        Assert.Equal(new CommanderDefId("vaelis"), state.Commander);
        Assert.Equal(BattleModeKind.TacticalClash, state.Mode);
        Assert.Equal(20261128UL, state.Seed);
        Assert.Equal(0, state.BreachDepth);
        Assert.False(state.HasSavedRun);
    }

    [Fact]
    public void AnUnconfiguredTitleHasNoCommanderToOffer() =>
        Assert.Throws<InvalidOperationException>(() => new TitleState().Commander);

    [Fact]
    public void AnUnconfiguredTitleSaysWhatItLacks()
    {
        var state = new TitleState();

        Assert.Equal(
            "Configure the title screen with the content catalog before showing it.",
            Assert.Throws<InvalidOperationException>(() => state.Catalog).Message);
        Assert.Equal(
            "Configure the title screen with the player's progress before showing it.",
            Assert.Throws<InvalidOperationException>(() => state.Meta).Message);
    }

    [Fact]
    public void ConfiguringKeepsACommanderTheCatalogHas()
    {
        var state = new TitleState();
        MetaSnapshot meta = FreshMeta();
        state.SelectCommander(new CommanderDefId("selene"));

        state.Configure(ShippedContent.Catalog, hasSavedRun: true, meta);

        Assert.Equal(new CommanderDefId("selene"), state.Commander);
        Assert.True(state.HasSavedRun);
        Assert.Same(meta, state.Meta);
    }

    [Fact]
    public void ConfiguringFallsBackToTheFirstCommanderWhenTheSelectedOneIsGone()
    {
        var state = new TitleState();
        state.SelectCommander(new CommanderDefId("nobody"));

        state.Configure(ShippedContent.Catalog, hasSavedRun: false, FreshMeta());

        Assert.Equal(new CommanderDefId("vaelis"), state.Commander);
    }

    [Fact]
    public void TheBreachDepthStaysBetweenTheSurfaceAndTheDeepest()
    {
        var state = new TitleState();

        state.AdjustBreachDepth(-1);
        Assert.Equal(0, state.BreachDepth);
        state.AdjustBreachDepth(1);
        Assert.Equal(1, state.BreachDepth);
        state.AdjustBreachDepth(10);
        Assert.Equal(5, state.BreachDepth);
        state.AdjustBreachDepth(-1);
        Assert.Equal(4, state.BreachDepth);
    }

    [Fact]
    public void TheModeAndTheRolledSeedAreKept()
    {
        var state = new TitleState();

        state.SelectMode(BattleModeKind.RealtimeBlitz);
        state.UseSeed(424242UL);

        Assert.Equal(BattleModeKind.RealtimeBlitz, state.Mode);
        Assert.Equal(424242UL, state.Seed);
    }

    [Fact]
    public void RefreshingTheProgressReplacesIt()
    {
        var state = new TitleState();
        state.Configure(ShippedContent.Catalog, hasSavedRun: false, FreshMeta());
        MetaSnapshot later = FreshMeta() with { Limits = new MetaLimitsSnapshot(20, 50, 4) };

        state.RefreshMeta(later);

        Assert.Same(later, state.Meta);
    }

    [Fact]
    public void ApplyingSetupSetsCommanderModeSeedAndDepthAndRejectsInvalidDepth()
    {
        var state = new TitleState();
        state.Configure(ShippedContent.Catalog, hasSavedRun: false, FreshMeta());

        state.ApplySetup(new CommanderDefId("selene"), BattleModeKind.RealtimeBlitz, 777UL, 4);

        Assert.Equal(new CommanderDefId("selene"), state.Commander);
        Assert.Equal(BattleModeKind.RealtimeBlitz, state.Mode);
        Assert.Equal(777UL, state.Seed);
        Assert.Equal(4, state.BreachDepth);
        Assert.Throws<ArgumentOutOfRangeException>(() => state.ApplySetup(new CommanderDefId("selene"), BattleModeKind.TacticalClash, 1UL, 6));
    }

    private static MetaSnapshot FreshMeta() => new(
        new RunRecordsSnapshot(0, 0, null, new Dictionary<CommanderDefId, int>(), 0, null, new WinStreakSnapshot(0, 0)),
        [],
        [],
        [],
        new MetaLimitsSnapshot(20, 50, 3),
        HeroCosmeticsSnapshot.Empty);
}
