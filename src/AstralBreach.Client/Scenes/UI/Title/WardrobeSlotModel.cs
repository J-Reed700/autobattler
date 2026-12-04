using AstralBreach.Client.Scenes.UI.Parts;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>One slot's shelf in the hero wardrobe.</summary>
/// <param name="Heading">The shelf's heading, e.g. "CROWN SLOT".</param>
/// <param name="Cosmetics">The cosmetics made for the slot: the unlocked first, then the rarer, then by name.</param>
internal sealed record WardrobeSlotModel(string Heading, IReadOnlyList<CosmeticCardModel> Cosmetics);
