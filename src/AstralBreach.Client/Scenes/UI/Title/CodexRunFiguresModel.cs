namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The figures at the right of an expedition's codex row.</summary>
/// <param name="Depth">The Breach Depth it was played at, e.g. "DEPTH 2".</param>
/// <param name="Act">The act it reached of the acts there are, e.g. "ACT 1/3".</param>
/// <param name="Mode">"TACTICAL" or "BLITZ".</param>
/// <param name="Record">The battles and elites it won, e.g. "4W (1E)".</param>
/// <param name="Seed">Its seed, e.g. "SEED 11".</param>
internal sealed record CodexRunFiguresModel(string Depth, string Act, string Mode, string Record, string Seed);
