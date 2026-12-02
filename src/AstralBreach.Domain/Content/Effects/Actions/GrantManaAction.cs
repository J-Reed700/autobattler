namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Gives the target Mana mana.
/// </summary>
public sealed record GrantManaAction(int Mana) : UnitAction;
