namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Outcome, mode, Breach Depth multiplier, seed, and UTC timestamp for the dossier banner.</summary>
internal sealed record LeaderboardDossierMetaModel(
    bool Victory,
    string OutcomeBadge,
    string ModeBadge,
    string DepthLabel,
    string Multiplier,
    string CompletedAtUtc,
    ulong Seed);
