namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>One outcome of a shrine choice, as its card's summary line shows it.</summary>
/// <param name="Text">The outcome, e.g. "+8 HP" or "RANDOM RELIC".</param>
/// <param name="Tone">The outcome's color.</param>
internal sealed record ShrineTokenModel(string Text, ShrineTone Tone);
