using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>A recovered relic's card on the run end's shelf.</summary>
/// <param name="Rarity">The relic's rarity, which colors its strip and badge.</param>
/// <param name="Name">The relic's name.</param>
/// <param name="RarityBadge">The rarity's badge.</param>
/// <param name="Description">What the relic does.</param>
/// <param name="Tooltip">The name, the rarity and the description together, under the pointer.</param>
internal sealed record RunEndRelicModel(RelicRarity Rarity, string Name, string RarityBadge, string Description, string Tooltip);
