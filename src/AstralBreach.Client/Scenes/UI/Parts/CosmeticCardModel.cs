using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A cosmetic's card on its slot's shelf.</summary>
/// <param name="Id">The cosmetic's ID.</param>
/// <param name="Request">What the card's button asks the slot to wear: the cosmetic, or null to empty the slot it fills.</param>
/// <param name="Look">Visual look for the dual-tone shader medallion badge and border.</param>
/// <param name="Copy">Player-facing title, set tag, and description or unlock requirement.</param>
/// <param name="Wear">Where the cosmetic stands: locked, owned, or worn by the commander.</param>
/// <param name="IsNew">Whether the cosmetic was newly unlocked during the current run and not yet viewed.</param>
internal sealed record CosmeticCardModel(
    CosmeticDefId Id,
    CosmeticDefId? Request,
    CosmeticCardLook Look,
    CosmeticCardCopy Copy,
    WardrobeWear Wear,
    bool IsNew);
