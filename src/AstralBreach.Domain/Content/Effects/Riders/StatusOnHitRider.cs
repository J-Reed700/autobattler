using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// Every hit of the step also applies Stacks of Status to a victim that survives it.
/// </summary>
public sealed record StatusOnHitRider(StatusType Status, int Stacks) : StepRider;
