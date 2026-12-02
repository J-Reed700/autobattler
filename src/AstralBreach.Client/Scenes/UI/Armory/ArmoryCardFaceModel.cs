using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A schematic as the armory's requisition tiles and replicate tiles both show it.</summary>
/// <param name="Type">The card's type, which colors its tile and type badge.</param>
/// <param name="Rarity">The card's rarity, which colors its rarity badge.</param>
/// <param name="Cost">The card's Energy cost, e.g. "2" or "X".</param>
/// <param name="TypeBadge">The type badge, e.g. "UNIT".</param>
/// <param name="RarityBadge">The rarity badge, e.g. "RARE"; null when the tile shows none.</param>
/// <param name="Name">The card's name with its upgrade level, e.g. "Mana Relay +1".</param>
/// <param name="Description">The card's description, with its glossary terms.</param>
internal sealed record ArmoryCardFaceModel(
    CardType Type,
    CardRarity Rarity,
    string Cost,
    string TypeBadge,
    string? RarityBadge,
    string Name,
    string Description);
