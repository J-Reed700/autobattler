using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ForgeConstructEffect : IAbilityEffectHandler
{
    private static readonly UnitDefId DefaultConstructId = new("forge_colossus_construct");

    public string EffectKey => "forge_construct";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        UnitDefId constructId = spec.SummonUnitDefId ?? DefaultConstructId;
        int attackBonus = Math.Max(0, spec.Amount);
        int hpBonus = Math.Max(0, spec.Amount * 2);
        int shieldBonus = Math.Max(0, spec.Range);
        ctx.Battle.ForgeConstruct(constructId, attackBonus, hpBonus, shieldBonus);
    }
}
