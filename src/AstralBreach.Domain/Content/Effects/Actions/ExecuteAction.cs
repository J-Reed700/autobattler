namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Kills the target outright with a True hit when its health is at most HealthThreshold of its maximum (half
/// that for bosses).
/// </summary>
public sealed record ExecuteAction(double HealthThreshold) : UnitAction;
