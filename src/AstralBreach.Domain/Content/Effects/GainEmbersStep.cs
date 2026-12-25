namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// A player effect gains Embers.
/// </summary>
public sealed record GainEmbersStep(int Embers) : EffectStep;
