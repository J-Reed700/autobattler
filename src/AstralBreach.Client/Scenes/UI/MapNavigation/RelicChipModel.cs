using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>A relic's chip in the header bar.</summary>
/// <param name="Name">The relic's name.</param>
/// <param name="Tooltip">The relic's name, rarity and description.</param>
/// <param name="Rarity">The relic's rarity, which colors the chip's edge.</param>
internal sealed record RelicChipModel(string Name, string Tooltip, RelicRarity Rarity);
