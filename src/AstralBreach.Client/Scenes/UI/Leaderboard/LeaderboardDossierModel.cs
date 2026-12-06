namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Complete mapped dossier for a selected run in the Breach Leaderboard.</summary>
internal sealed record LeaderboardDossierModel(
    LeaderboardDossierHeaderModel Header,
    LeaderboardDossierMetaModel Meta,
    LeaderboardDossierTelemetryModel Telemetry,
    string DeckSummary,
    IReadOnlyList<LeaderboardScoreLineModel> Lines,
    IReadOnlyList<LeaderboardFeatModel> Feats,
    LeaderboardDossierBuildModel Build);
