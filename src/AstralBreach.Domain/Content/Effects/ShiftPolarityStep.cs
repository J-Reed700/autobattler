namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// Shifts the battle's polarity, with BonusConduit extra conduit.
/// </summary>
public sealed record ShiftPolarityStep(int BonusConduit) : EffectStep;
