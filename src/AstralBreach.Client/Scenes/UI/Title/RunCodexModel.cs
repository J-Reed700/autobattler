namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What the run codex shows.</summary>
/// <param name="Kpis">The player's lifetime figures.</param>
/// <param name="HistoryHeading">The heading over the expeditions, naming how many of the latest the codex keeps.</param>
/// <param name="Runs">The latest expeditions, newest first; none shows the empty archive's note.</param>
internal sealed record RunCodexModel(CodexKpisModel Kpis, string HistoryHeading, IReadOnlyList<CodexRunRowModel> Runs);
