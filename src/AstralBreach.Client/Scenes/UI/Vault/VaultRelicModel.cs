using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The relic the vault offers, as its column shows it.</summary>
/// <param name="Rarity">The relic's rarity, which colors its column.</param>
/// <param name="RarityBadge">The rarity badge, e.g. "RARE".</param>
/// <param name="Name">The relic's name.</param>
/// <param name="Description">The relic's description, with its glossary terms.</param>
/// <param name="ArtKind">The diorama art kind its emblem shows.</param>
internal sealed record VaultRelicModel(
    RelicRarity Rarity,
    string RarityBadge,
    string Name,
    string Description,
    CardArtKind ArtKind);
