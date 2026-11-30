namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// PerX for each point of X spent on the card, plus the source's flux times FluxRatio (rounded). No apex
/// multiplier.
/// </summary>
public sealed record PerXAmount(int PerX, double FluxRatio) : Amount;
