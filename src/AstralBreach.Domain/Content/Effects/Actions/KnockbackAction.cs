using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Pushes the target up to Distance hexes away from AwayFrom. Running into something deals CollisionDamage and
/// applies CollisionStatus.
/// </summary>
public sealed record KnockbackAction(
    HexPoint AwayFrom,
    int Distance,
    Amount CollisionDamage,
    StatusDose? CollisionStatus) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(CollisionDamage), CollisionDamage)];
}
