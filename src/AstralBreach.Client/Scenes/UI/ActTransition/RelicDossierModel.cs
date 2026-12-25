using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>A boss relic the sanctum vault offers, as its dossier shows it.</summary>
/// <param name="Id">The relic's id, which its CLAIM RELIC button claims.</param>
/// <param name="RarityLabel">The rarity line, e.g. "RARE RELIC".</param>
/// <param name="Name">The relic's name.</param>
/// <param name="Description">The relic's description, with its glossary terms.</param>
/// <param name="ArtKind">The diorama art kind its emblem shows.</param>
/// <param name="State">Whether the relic can be claimed, is the one claimed, or no longer can be.</param>
internal sealed record RelicDossierModel(
    RelicDefId Id,
    string RarityLabel,
    string Name,
    string Description,
    CardArtKind ArtKind,
    RelicDossierState State);
