namespace AstralBreach.Client.Presentation;

/// <summary>A top bar's breach depth readout.</summary>
/// <param name="Text">The depth, e.g. "DEPTH 4".</param>
/// <param name="IsHarsh">Whether the depth is deep enough to read in the enemy's red rather than brass.</param>
/// <param name="Tooltip">The depth's title and the rules it turns on.</param>
public sealed record RunDepthReading(string Text, bool IsHarsh, string Tooltip);
