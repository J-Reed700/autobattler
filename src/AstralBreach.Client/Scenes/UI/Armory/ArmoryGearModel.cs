using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A gear module the armory offers to the stash, as its card shows it.</summary>
/// <param name="Id">The module's id, which its CLAIM MODULE button claims.</param>
/// <param name="Rarity">The module's rarity, which colors its card.</param>
/// <param name="Name">The module's name.</param>
/// <param name="RarityBadge">The rarity badge, e.g. "RARE".</param>
/// <param name="Stats">The stats the module grants, on one line; null for a module that grants none.</param>
/// <param name="Description">The module's description, with its glossary terms.</param>
internal sealed record ArmoryGearModel(
    ItemDefId Id,
    ItemRarity Rarity,
    string Name,
    string RarityBadge,
    string? Stats,
    string Description);
