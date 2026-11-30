namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// The acting commander loses Health health to True damage from no source.
/// </summary>
public sealed record PayCommanderHealthStep(int Health) : EffectStep;
