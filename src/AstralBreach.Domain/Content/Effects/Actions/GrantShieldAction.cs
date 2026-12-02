using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Shields the target by Amount, when it is above 0.
/// </summary>
public sealed record GrantShieldAction(Amount Amount) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Amount), Amount)];
}
