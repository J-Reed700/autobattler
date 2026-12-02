using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A module's card in the stash, whose button arms or disarms it.</summary>
/// <param name="Pick">The module and its place in the stash.</param>
/// <param name="Rarity">The item's rarity, which colors the card.</param>
/// <param name="RarityBadge">The rarity's badge, e.g. "RARE MODULE".</param>
/// <param name="Name">The item's name.</param>
/// <param name="Description">The item's description, with its glossary terms.</param>
/// <param name="Stats">The item's stat changes; null when it has none.</param>
/// <param name="Armed">Whether this module is the armed one.</param>
internal sealed record StashModuleModel(
    StashPick Pick,
    ItemRarity Rarity,
    string RarityBadge,
    string Name,
    string Description,
    string? Stats,
    bool Armed);
