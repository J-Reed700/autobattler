namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's act column.</summary>
/// <param name="ActNumber">The act, whose accent tints the bar's strip and the eyebrow.</param>
/// <param name="Eyebrow">The act's subtitle in capitals, e.g. "OUTER CITADEL BREACH".</param>
/// <param name="Title">The act's number out of the run's acts, and its title, e.g. "ACT 1 / 3 — THE ASTRAL PERIMETER".</param>
internal sealed record ActHeaderModel(int ActNumber, string Eyebrow, string Title);
