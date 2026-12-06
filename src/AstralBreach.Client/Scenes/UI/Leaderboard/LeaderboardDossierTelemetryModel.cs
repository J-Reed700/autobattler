namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Run statistics displayed in the dossier telemetry grid.</summary>
internal sealed record LeaderboardDossierTelemetryModel(
    string Act,
    string Floors,
    string Battles,
    string Elites,
    string Hull,
    string Salvage,
    string DeckAndGear);
