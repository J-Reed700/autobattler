namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The primary target when it is on the side, else the unit there with the least health plus shield.
/// </summary>
public sealed record TargetOrLowestHealthSelector(TargetSide Side) : TargetSelector;
