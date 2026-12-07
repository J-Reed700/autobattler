namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>One line of the log.</summary>
/// <param name="BbLine">The line as BBCode.</param>
/// <param name="IsCommanderFocus">Whether the commander filter keeps the line.</param>
/// <param name="Category">The event category used by the log's category filter pills.</param>
internal sealed record CombatLogEntry(string BbLine, bool IsCommanderFocus, CombatLogCategory Category);
