using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Turns the items a unit or a card carries into the dossier's gear cards, as the catalog defines the items.</summary>
internal static class DossierGearMapper
{
    /// <summary>A card for each of <paramref name="itemIds"/>, in order.</summary>
    public static IReadOnlyList<DossierSubCardModel> Map(IReadOnlyList<ItemDefId> itemIds, IContentCatalog? catalog) =>
        [.. itemIds.Select(itemId => Item(itemId, catalog))];

    private static DossierSubCardModel Item(ItemDefId itemId, IContentCatalog? catalog) =>
        catalog is not null && catalog.Items.TryGetValue(itemId, out ItemDefinition? item)
            ? DossierSubCardModel.Titled(DossierText.Gear(item.Name, item.Rarity), item.Description, AstralUiKit.ForItemRarity(item.Rarity))
            : DossierSubCardModel.Titled(DossierText.IdAsTitle(itemId.Value), DossierText.GearFallback, AstralPalette.AccentBrass);
}
