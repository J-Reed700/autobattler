using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class DossierGearMapperTests
{
    private readonly IContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void AnItemsCardNamesItAndItsRarityInTheRaritysColor() => Assert.Equal(
        new DossierSubCardModel("VAMPIRIC FANG · COMMON", "+5 Attack and +25% Leech.", AstralUiKit.ForItemRarity(ItemRarity.Common)),
        Assert.Single(Map("item_vampiric_fang")));

    [Fact]
    public void EachItemHasItsCardInOrder() =>
        Assert.Equal(["AEGIS CORE · COMMON", "VAMPIRIC FANG · COMMON"], Map("item_aegis_core", "item_vampiric_fang").Select(card => card.Title));

    [Fact]
    public void AnItemTheCatalogLacksIsNamedFromItsId() => Assert.Equal(
        new DossierSubCardModel("ITEM LOST GEAR", DossierText.GearFallback, AstralPalette.AccentBrass),
        Assert.Single(Map("item_lost_gear")));

    private IReadOnlyList<DossierSubCardModel> Map(params string[] itemIds) =>
        DossierGearMapper.Map([.. itemIds.Select(id => new ItemDefId(id))], _catalog);
}
