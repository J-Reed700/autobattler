using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The primary target, of either side; without one, the unit on the side with the most stacks of Status (at
/// least one), ties going to the lower ID.
/// </summary>
public sealed record TargetOrMostStacksSelector(TargetSide Side, StatusType Status) : TargetSelector;
