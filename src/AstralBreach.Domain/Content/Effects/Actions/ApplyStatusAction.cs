using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Applies Stacks of Status to the target.
/// </summary>
public sealed record ApplyStatusAction(StatusType Status, int Stacks) : UnitAction;
