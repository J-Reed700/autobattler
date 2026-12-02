namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>One tray of the run end's telemetry grid.</summary>
/// <param name="Label">What the stat counts.</param>
/// <param name="Value">The stat's value.</param>
/// <param name="Tone">The value's color.</param>
internal sealed record RunEndStatModel(string Label, string Value, RunEndTone Tone);
