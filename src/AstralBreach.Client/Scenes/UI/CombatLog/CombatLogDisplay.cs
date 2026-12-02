namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log shows under its current filter.</summary>
/// <param name="Text">The visible lines as BBCode, or a note that the filter leaves none.</param>
/// <param name="Count">How many lines the log holds, as the header counts them.</param>
internal sealed record CombatLogDisplay(string Text, string Count);
