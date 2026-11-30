using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class HealCommanderEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_commander";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        if (commander is null || !commander.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount > 0)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, commander.Id, amount);
        }
    }
}
