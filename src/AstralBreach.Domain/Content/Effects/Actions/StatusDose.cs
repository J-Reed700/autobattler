using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Stacks of a status to apply.
/// </summary>
public sealed record StatusDose(StatusType Status, int Stacks);
