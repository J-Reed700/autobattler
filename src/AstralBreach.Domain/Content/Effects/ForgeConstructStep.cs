using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// Forges the player's Construct: summons it near the commander, or strengthens the one already fighting.
/// </summary>
public sealed record ForgeConstructStep(
    UnitDefId Construct,
    int AttackBonus,
    int MaxHpBonus,
    int ShieldBonus) : EffectStep
{
    public override IEnumerable<NamedUnit> UnitsNamed => [new(nameof(Construct), Construct)];
}
