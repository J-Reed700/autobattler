using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Recovered relics, grouped final deck cards, and seed-replay parameters for the inspected run.</summary>
internal sealed record LeaderboardDossierBuildModel(
    CommanderDefId CommanderId,
    BattleModeKind Mode,
    int BreachDepth,
    IReadOnlyList<RelicChipReading> Relics,
    IReadOnlyList<LeaderboardDeckGroupModel> DeckGroups);
