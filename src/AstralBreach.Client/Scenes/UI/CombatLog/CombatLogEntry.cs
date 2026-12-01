namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>One line of the log.</summary>
/// <param name="BbLine">The line as BBCode.</param>
/// <param name="IsCommanderFocus">Whether the commander filter keeps the line.</param>
internal sealed record CombatLogEntry(string BbLine, bool IsCommanderFocus);
