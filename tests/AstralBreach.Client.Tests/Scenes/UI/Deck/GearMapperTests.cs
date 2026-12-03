using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class GearMapperTests
{
    private readonly DeckSamples _samples = new(ShippedContent.Catalog);

    [Fact]
    public void AMountedItemIsLabelledAndExplainedInTheOrderItWasEquipped()
    {
        IReadOnlyList<MountedModuleModel> mounted = GearMapper.Mounted([_samples.Injector.Id, _samples.Fang.Id], _samples.Catalog);

        Assert.Equal(
            [
                new MountedModuleModel(_samples.Injector.Id, "⚙ Overclocked Injector  [×]", $"Overclocked Injector (COMMON)\n{_samples.Injector.Description}\nClick to unequip to stash."),
                new MountedModuleModel(_samples.Fang.Id, "⚙ Vampiric Fang  [×]", $"Vampiric Fang (COMMON)\n{_samples.Fang.Description}\nClick to unequip to stash.")
            ],
            mounted);
    }

    [Fact]
    public void AMountedItemTheCatalogLacksStopsTheMapping() =>
        Assert.Throws<KeyNotFoundException>(() => GearMapper.Mounted([new ItemDefId("item_not_in_the_catalog")], _samples.Catalog));

    [Fact]
    public void TheArmedModuleIsOfferedOnlyToATargetWithAFreeSlot()
    {
        var armed = new StashPick(_samples.Fang.Id, 0);

        Assert.Equal(
            new MountOfferModel(_samples.Fang.Id, $"Equip Vampiric Fang onto Mana Relay\n{_samples.Fang.Description}"),
            GearMapper.Offer(armed, hasFreeItemSlot: true, "Mana Relay", _samples.Catalog));
        Assert.Null(GearMapper.Offer(armed, hasFreeItemSlot: false, "Mana Relay", _samples.Catalog));
        Assert.Null(GearMapper.Offer(armed: null, hasFreeItemSlot: true, "Mana Relay", _samples.Catalog));
    }

    [Fact]
    public void AnArmedModuleTheCatalogLacksStopsTheOffer() =>
        Assert.Throws<KeyNotFoundException>(() =>
            GearMapper.Offer(new StashPick(new ItemDefId("item_not_in_the_catalog"), 0), hasFreeItemSlot: true, "Mana Relay", _samples.Catalog));
}
