namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Promotes the target one tier. Commanders are never promoted.
/// </summary>
public sealed record PromoteAction : UnitAction;
