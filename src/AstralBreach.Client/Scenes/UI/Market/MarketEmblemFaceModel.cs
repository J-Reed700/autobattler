namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A gear module's or relic's name, description and rarity badge on its offer's tile.</summary>
/// <param name="Name">The name, which with the description also picks the tile's emblem.</param>
/// <param name="Description">The description, with its glossary terms.</param>
/// <param name="RarityBadge">The rarity badge, e.g. "COMMON".</param>
internal sealed record MarketEmblemFaceModel(string Name, string Description, string RarityBadge);
