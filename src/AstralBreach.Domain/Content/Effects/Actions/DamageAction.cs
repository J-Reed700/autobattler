using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Hits the target for Amount. A hit of 0 or less deals no damage, but the step's on-hit riders still apply.
/// </summary>
public sealed record DamageAction(DamageType DamageType, Amount Amount) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Amount), Amount)];
}
