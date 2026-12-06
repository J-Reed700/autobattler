using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Grouped deck entry inside a run dossier showing card quantity and rarity.</summary>
internal sealed record LeaderboardDeckGroupModel(
    string Name,
    int Count,
    CardType Type,
    CardRarity Rarity,
    string TypeBadge);
