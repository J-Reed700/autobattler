using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The heading of a gear module's card, as the armory's DRAFT GEAR tab and the vault's gear column both show it (see
/// <see cref="GearCardHeading"/>).
/// </summary>
/// <param name="Rarity">The module's rarity, which colors its emblem and badge.</param>
/// <param name="RarityBadge">The rarity badge, e.g. "RARE".</param>
/// <param name="Name">The module's name.</param>
/// <param name="Stats">The stats the module grants, on one line; null for a module that grants none.</param>
public sealed record GearCardHeadingModel(ItemRarity Rarity, string RarityBadge, string Name, string? Stats);
