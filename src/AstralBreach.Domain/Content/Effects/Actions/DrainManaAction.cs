namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Drains up to <paramref name="Amount"/> mana from the target (clamped at 0).
/// </summary>
public sealed record DrainManaAction(int Amount) : UnitAction;
