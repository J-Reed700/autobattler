namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus the source's flux times FluxRatio (rounded), raised by the source's apex multiplier once it
/// reaches tier 3.
/// </summary>
public sealed record FluxScaledAmount(int Base, double FluxRatio) : Amount;
