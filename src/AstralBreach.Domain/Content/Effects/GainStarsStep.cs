namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// A player effect gains Stars Stars.
/// </summary>
public sealed record GainStarsStep(int Stars) : EffectStep;
