namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// A player effect gains Energy energy now.
/// </summary>
public sealed record GrantEnergyStep(int Energy) : EffectStep;
