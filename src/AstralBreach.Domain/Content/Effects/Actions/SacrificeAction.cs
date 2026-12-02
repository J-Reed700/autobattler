using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Kills the target, heals the acting commander by CommanderHeal, then hits the enemy with the least health
/// plus shield for BurstDamage.
/// </summary>
public sealed record SacrificeAction(int CommanderHeal, DamageType BurstDamageType, Amount BurstDamage) : UnitAction
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(BurstDamage), BurstDamage)];
}
