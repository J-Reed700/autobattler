using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A relic's card, as the deck viewer's relics tab and the run end's shelf show it.</summary>
/// <param name="Rarity">The relic's rarity, which colors the card.</param>
/// <param name="Tooltip">The card's tooltip: the relic's name, rarity and description.</param>
/// <param name="RarityBadge">The rarity's badge, e.g. "RARE RELIC".</param>
/// <param name="FactionTag">The relic's faction tag, whose faction the card names.</param>
/// <param name="Name">The relic's name.</param>
/// <param name="Description">The relic's description, with its glossary terms.</param>
/// <param name="ArtKind">The diorama art kind its emblem shows.</param>
internal sealed record RelicCardModel(
    RelicRarity Rarity,
    string Tooltip,
    string RarityBadge,
    FactionTag FactionTag,
    string Name,
    string Description,
    CardArtKind ArtKind);
