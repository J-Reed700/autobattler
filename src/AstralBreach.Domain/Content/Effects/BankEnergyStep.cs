namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// A player effect banks Energy energy for the next command phase.
/// </summary>
public sealed record BankEnergyStep(int Energy) : EffectStep;
