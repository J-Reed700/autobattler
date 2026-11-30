using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Raises the target's stats by Modifier for the rest of the battle.
/// </summary>
public sealed record BuffAction(StatModifier Modifier) : UnitAction;
