using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageCommanderSelfEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_commander_self";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        if (commander is not null && commander.IsAlive && spec.Amount > 0)
        {
            ctx.Battle.DealDamage(sourceId: null, commander.Id, spec.Amount, DamageType.True, isAbilityDamage: true);
        }
    }
}
