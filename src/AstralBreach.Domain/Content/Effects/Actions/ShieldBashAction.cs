using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Hits with BaseDamage plus ShieldRatio of a shield, raised by the source's apex multiplier. Aimed at an ally,
/// the ally's shield powers a hit on the enemy nearest it; aimed at an enemy, the source's own shield powers a
/// hit on that enemy.
/// </summary>
public sealed record ShieldBashAction(int BaseDamage, double ShieldRatio, DamageType DamageType) : UnitAction;
