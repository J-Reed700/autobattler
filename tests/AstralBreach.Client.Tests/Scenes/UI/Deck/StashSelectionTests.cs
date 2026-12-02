using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class StashSelectionTests
{
    private static readonly ItemDefId Fang = new("item_vampiric_fang");
    private static readonly ItemDefId Injector = new("item_overclocked_injector");

    [Fact]
    public void NothingIsArmedAtFirst() => Assert.Null(new StashSelection().Armed);

    [Fact]
    public void PickingAModuleArmsItAndPickingItAgainDisarmsIt()
    {
        var selection = new StashSelection();

        selection.Toggle(new StashPick(Fang, 1));
        Assert.Equal(new StashPick(Fang, 1), selection.Armed);

        selection.Toggle(new StashPick(Fang, 1));
        Assert.Null(selection.Armed);
    }

    [Fact]
    public void PickingAnotherModuleArmsItInstead()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 0));

        selection.Toggle(new StashPick(Fang, 1));

        Assert.Equal(new StashPick(Fang, 1), selection.Armed);
    }

    [Fact]
    public void ClearingDisarmsTheModule()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 0));

        selection.Clear();

        Assert.Null(selection.Armed);
    }

    [Fact]
    public void TheArmedModuleStaysWhereTheStashStillHoldsItsItem()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 2));

        selection.Reconcile([Fang, Injector, Fang]);

        Assert.Equal(new StashPick(Fang, 2), selection.Armed);
    }

    [Fact]
    public void TheArmedModuleMovesToTheFirstPlaceItsItemHasMovedTo()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 0));

        selection.Reconcile([Injector, Fang, Fang]);

        Assert.Equal(new StashPick(Fang, 1), selection.Armed);
    }

    [Fact]
    public void TheArmedModuleIsFoundWhenTheStashHasShrunkUnderItsPlace()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 1));

        selection.Reconcile([Fang]);

        Assert.Equal(new StashPick(Fang, 0), selection.Armed);
    }

    [Fact]
    public void TheArmedModuleIsDroppedOnceTheStashNoLongerHoldsItsItem()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 0));

        selection.Reconcile([Injector]);

        Assert.Null(selection.Armed);
    }

    [Fact]
    public void AnEmptyStashDropsTheArmedModule()
    {
        var selection = new StashSelection();
        selection.Toggle(new StashPick(Fang, 0));

        selection.Reconcile([]);

        Assert.Null(selection.Armed);
    }

    [Fact]
    public void ReconcilingWithNothingArmedArmsNothing()
    {
        var selection = new StashSelection();

        selection.Reconcile([Fang]);

        Assert.Null(selection.Armed);
    }
}
