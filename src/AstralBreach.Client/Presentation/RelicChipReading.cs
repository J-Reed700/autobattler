using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>A relic's chip in a top bar.</summary>
/// <param name="Name">The relic's name.</param>
/// <param name="Tooltip">The relic's name, rarity and description.</param>
/// <param name="Rarity">The relic's rarity, which colors the chip's edge.</param>
public sealed record RelicChipReading(string Name, string Tooltip, RelicRarity Rarity);
