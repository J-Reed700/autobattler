using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Raises one of the target's stats by Amount for the rest of the battle, when Amount is above 0.
/// </summary>
public sealed record BuffStatAction(BuffableStat Stat, Amount Amount) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Amount), Amount)];
}
