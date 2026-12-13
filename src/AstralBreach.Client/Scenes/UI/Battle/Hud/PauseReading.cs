namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>What the top bar's tactical-freeze and single-tick-step buttons show.</summary>
/// <param name="Disabled">Whether the pause button is greyed out outside a running clash.</param>
/// <param name="StepVisible">Whether the single-tick step button is shown while frozen mid-clash.</param>
/// <param name="Text">The pause button's caption.</param>
/// <param name="Tone">The pause button's label tone.</param>
internal sealed record PauseReading(bool Disabled, bool StepVisible, string Text, BattleTone Tone);
