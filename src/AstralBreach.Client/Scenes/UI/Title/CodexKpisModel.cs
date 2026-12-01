namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The run codex's strip of lifetime figures.</summary>
/// <param name="Runs">The runs finished, e.g. "3".</param>
/// <param name="Victories">The runs won, e.g. "2".</param>
/// <param name="WinRate">The share of runs won, e.g. "67%".</param>
/// <param name="BestDepth">The deepest Breach Depth won at, e.g. "DEPTH 3", or "NONE" before a win.</param>
internal sealed record CodexKpisModel(string Runs, string Victories, string WinRate, string BestDepth);
