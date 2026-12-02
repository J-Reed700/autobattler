using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Swaps the target's position with a partner: the acting commander when it is alive and is not the target,
/// else the ally farthest from the target. Then shields both by Shield and raises both their attack by
/// AttackBonus.
/// </summary>
public sealed record SwapAction(Amount Shield, int AttackBonus) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Shield), Shield)];
}
