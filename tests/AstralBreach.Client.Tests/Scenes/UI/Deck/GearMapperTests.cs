using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Deck;

public sealed class GearMapperTests
{
    private readonly DeckSamples _samples = new(TestContent.LoadCatalog());

    [Fact]
    public void AMountedItemIsLabelledAndExplainedInTheOrderItWasEquipped()
    {
        IReadOnlyList<MountedModuleModel> mounted = GearMapper.Mounted([_samples.Injector.Id, _samples.Fang.Id], _samples.Catalog);

        Assert.Equal(
            [
                new MountedModuleModel(_samples.Injector.Id, "⚙ Overclocked Injector  [×]", $"Overclocked Injector (Common)\n{_samples.Injector.Description}\nClick to unequip to stash."),
                new MountedModuleModel(_samples.Fang.Id, "⚙ Vampiric Fang  [×]", $"Vampiric Fang (Common)\n{_samples.Fang.Description}\nClick to unequip to stash.")
            ],
            mounted);
    }

    [Fact]
    public void AMountedItemTheCatalogLacksIsNamedByItsId()
    {
        var missing = new ItemDefId("item_not_in_the_catalog");

        Assert.Equal(
            new MountedModuleModel(missing, "⚙ item_not_in_the_catalog  [×]", "item_not_in_the_catalog\nClick to unequip to stash."),
            Assert.Single(GearMapper.Mounted([missing], _samples.Catalog)));
    }

    [Fact]
    public void TheArmedModuleIsOfferedOnlyToATargetWithAFreeSlot()
    {
        var armed = new StashPick(_samples.Fang.Id, 0);

        Assert.Equal(
            new MountOfferModel(_samples.Fang.Id, $"Equip Vampiric Fang onto Mana Relay\n{_samples.Fang.Description}"),
            GearMapper.Offer(armed, hasFreeSlot: true, "Mana Relay", _samples.Catalog));
        Assert.Null(GearMapper.Offer(armed, hasFreeSlot: false, "Mana Relay", _samples.Catalog));
        Assert.Null(GearMapper.Offer(armed: null, hasFreeSlot: true, "Mana Relay", _samples.Catalog));
    }

    [Fact]
    public void AnArmedModuleTheCatalogLacksIsOfferedByItsId()
    {
        var missing = new ItemDefId("item_not_in_the_catalog");

        Assert.Equal(
            new MountOfferModel(missing, "Equip item_not_in_the_catalog onto Mana Relay"),
            GearMapper.Offer(new StashPick(missing, 0), hasFreeSlot: true, "Mana Relay", _samples.Catalog));
    }
}
