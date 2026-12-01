using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>A cosmetic's card in the hero wardrobe.</summary>
/// <param name="Slot">The slot the cosmetic is worn in, which its button dresses.</param>
/// <param name="Request">What the card's button asks the slot to wear: the cosmetic, or null to empty the slot it fills.</param>
/// <param name="Wear">Where the cosmetic stands: locked, owned, or worn by the selected commander.</param>
/// <param name="Name">The cosmetic's name and rarity, e.g. "Scrapyard Halo · COMMON".</param>
/// <param name="Text">What the cosmetic is, or "LOCKED — " and where it drops while it's locked.</param>
/// <param name="PrimaryColorHex">The cosmetic's primary color, which its swatch and unlocked border show.</param>
/// <param name="Rarity">The cosmetic's rarity, whose color stands in for a primary color that doesn't parse.</param>
internal sealed record WardrobeCosmeticModel(
    CosmeticSlot Slot,
    CosmeticDefId? Request,
    WardrobeWear Wear,
    string Name,
    string Text,
    string PrimaryColorHex,
    CosmeticRarity Rarity);
