namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Every unit on the side, in ID order.
/// </summary>
public sealed record AllSelector(TargetSide Side) : TargetSelector;
