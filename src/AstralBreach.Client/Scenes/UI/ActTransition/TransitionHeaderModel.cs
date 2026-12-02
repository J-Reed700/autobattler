namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The act transition's chapter header.</summary>
/// <param name="Eyebrow">The act just completed, e.g. "ACT I COMPLETE  ·  SECTOR BREACHED".</param>
/// <param name="Title">The next act's title.</param>
/// <param name="Subtitle">Where the next act stands among the run's acts, and its subtitle.</param>
internal sealed record TransitionHeaderModel(string Eyebrow, string Title, string Subtitle);
