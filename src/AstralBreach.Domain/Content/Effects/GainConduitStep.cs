namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// The battle gains Conduit conduit.
/// </summary>
public sealed record GainConduitStep(int Conduit) : EffectStep;
