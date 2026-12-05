using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>A selected enemy target together with the tactical reason it was picked.</summary>
public readonly record struct TargetSelection(PositionedUnit Target, TargetReason Reason);
