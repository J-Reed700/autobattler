using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class SummonUnitEffect : IAbilityEffectHandler
{
    public string EffectKey => "summon_unit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.SummonUnitDefId.HasValue)
        {
            return;
        }

        HexCoord? anchor = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!anchor.HasValue)
        {
            return;
        }

        int count = Math.Max(1, spec.Amount);
        for (int i = 0; i < count; i++)
        {
            ctx.Battle.SummonUnitNear(spec.SummonUnitDefId.Value, ctx.SourceFaction, anchor.Value);
        }
    }
}
