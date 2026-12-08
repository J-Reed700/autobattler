using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

public sealed class ForgeViewStateTests
{
    private readonly ForgeDecks _decks = new(ShippedContent.Catalog);
    private readonly ForgeViewState _state = new();

    [Fact]
    public void NothingIsShownBeforeTheFirstRefresh()
    {
        Assert.False(_state.Refreshed);
        Assert.Throws<InvalidOperationException>(() => _state.Shown);
    }

    [Fact]
    public void ARefreshShowsItsForge()
    {
        ForgeCampModel forge = _decks.Forge(deck: []);

        _state.Refresh(forge);

        Assert.True(_state.Refreshed);
        Assert.Same(forge, _state.Shown);
    }

    [Fact]
    public void PicksLastUntilTheNextRefreshDropsThem()
    {
        _state.Refresh(_decks.Forge(deck: []));
        _state.Selection.PickUpgradeCard(new RunCardId(5));
        _state.Selection.PickEnchantCard(new RunCardId(7));
        _state.Selection.PickEnchantment(_decks.Bastion.Id);
        Assert.Equal(new RunCardId(5), _state.Selection.UpgradeCard);

        _state.Refresh(_decks.Forge(deck: []));

        Assert.Null(_state.Selection.UpgradeCard);
        Assert.Null(_state.Selection.EnchantCard);
        Assert.Null(_state.Selection.Enchantment);
    }

    [Fact]
    public void ARefreshPicksTheFirstOfferedTributeAndNothingElse()
    {
        _state.Refresh(_decks.Forge(deck: []));

        Assert.Equal(ForgeAscensionTributeKind.AstralBullion, _state.Selection.AscendTribute);
        Assert.Null(_state.Selection.AscendTarget);
        Assert.Null(_state.Selection.AscendSacrifice);
    }
}
