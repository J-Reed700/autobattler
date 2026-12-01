namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>How the run ended, as the run end's header shows it.</summary>
/// <param name="Accent">The outcome's accent: the top bar, the title, the divider, the act reached and the debrief block.</param>
/// <param name="Eyebrow">The commander, the breach depth, the battle mode and the seed, above the title.</param>
/// <param name="Title">BREACH CONQUERED or EXPEDITION TERMINATED.</param>
/// <param name="Subtitle">Where the run ended, under the title.</param>
internal sealed record RunEndOutcomeModel(RunEndTone Accent, string Eyebrow, string Title, string Subtitle);
