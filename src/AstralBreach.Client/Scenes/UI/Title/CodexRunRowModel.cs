namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>An expedition's row in the run codex.</summary>
/// <param name="Victory">Whether the expedition was won, which colors the row's strip and outcome.</param>
/// <param name="Outcome">"VICTORY" or "DEFEAT".</param>
/// <param name="Commander">The commander who led it, named as when it finished.</param>
/// <param name="Figures">How it was set up and how far it got.</param>
internal sealed record CodexRunRowModel(bool Victory, string Outcome, string Commander, CodexRunFiguresModel Figures);
