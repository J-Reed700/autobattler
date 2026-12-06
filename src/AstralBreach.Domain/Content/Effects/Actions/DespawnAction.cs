namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Cleanly removes the target unit from the battlefield without treating it as a kill (no <c>UnitDiedEvent</c>,
/// no on-death triggers, and no kill rewards).
/// </summary>
public sealed record DespawnAction : UnitAction;
