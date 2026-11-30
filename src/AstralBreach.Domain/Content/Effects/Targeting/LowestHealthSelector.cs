namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The unit on the side with the least health plus shield; ties go to the lower ID.
/// </summary>
public sealed record LowestHealthSelector(TargetSide Side) : TargetSelector;
