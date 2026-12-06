using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Identity, rank, grade, and headline score of the inspected dossier run.</summary>
internal sealed record LeaderboardDossierHeaderModel(
    RunId RunId,
    int Rank,
    RunGrade Grade,
    string Score,
    string CommanderName,
    UnitDefId CommanderUnitId,
    string FactionTag);
