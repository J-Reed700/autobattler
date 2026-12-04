using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A cosmetic's card on its slot's shelf.</summary>
/// <param name="Slot">The slot the cosmetic dresses.</param>
/// <param name="Request">What the card's button asks the slot to wear: the cosmetic, or null to empty the slot it fills.</param>
/// <param name="ColorHex">The cosmetic's primary color as a hex code, which its swatch and border show.</param>
/// <param name="Rarity">The cosmetic's rarity, whose color stands in when the hex code doesn't parse.</param>
/// <param name="Title">The cosmetic's name and rarity, e.g. "Scrapyard Halo · COMMON".</param>
/// <param name="Description">The cosmetic's description, or "LOCKED — " and where it drops while it is locked.</param>
/// <param name="Wear">Where the cosmetic stands: locked, owned, or worn by the commander.</param>
internal sealed record CosmeticCardModel(
    CosmeticSlot Slot,
    CosmeticDefId? Request,
    string ColorHex,
    CosmeticRarity Rarity,
    string Title,
    string Description,
    WardrobeWear Wear);
