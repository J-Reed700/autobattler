using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class DossierGearMapperTests
{
    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void AnItemsCardNamesItAndItsRarityInTheRaritysColor() => Assert.Equal(
        new DossierSubCardModel("VAMPIRIC FANG · COMMON", "+8 Attack and +28% Leech.", AstralUiKit.ForItemRarity(ItemRarity.Common)),
        Assert.Single(Map("item_vampiric_fang")));

    [Fact]
    public void EachItemHasItsCardInOrder() =>
        Assert.Equal(["AEGIS CORE · COMMON", "VAMPIRIC FANG · COMMON"], Map("item_aegis_core", "item_vampiric_fang").Select(card => card.Title));

    [Fact]
    public void AnItemTheCatalogLacksIsBrokenContent() => Assert.Throws<KeyNotFoundException>(() => Map("item_aegis_core", "item_lost_gear"));

    private IReadOnlyList<DossierSubCardModel> Map(params string[] itemIds) =>
        DossierGearMapper.Map([.. itemIds.Select(id => new ItemDefId(id))], _catalog);
}
