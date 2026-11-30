using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// The target dashes up to DashDistance hexes toward the nearest enemy, then hits every living enemy within
/// CleaveRadius of where it stops and knocks the first one still standing back KnockbackDistance hexes. The
/// dasher counts as the attacker.
/// </summary>
public sealed record DashAndCleaveAction(
    int DashDistance,
    int CleaveRadius,
    DamageType DamageType,
    Amount Damage,
    int KnockbackDistance,
    StatusDose? CollisionStatus) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Damage), Damage)];
}
