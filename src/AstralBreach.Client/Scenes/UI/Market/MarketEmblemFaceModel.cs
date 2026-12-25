using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A gear module's or relic's name, description, rarity badge and diorama art on its offer's tile.</summary>
/// <param name="Name">The offer's name.</param>
/// <param name="Description">The description, with its glossary terms.</param>
/// <param name="RarityBadge">The rarity badge, e.g. "COMMON".</param>
/// <param name="ArtKind">The diorama art kind its emblem shows.</param>
internal sealed record MarketEmblemFaceModel(string Name, string Description, string RarityBadge, CardArtKind ArtKind);
