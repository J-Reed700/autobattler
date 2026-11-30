using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class SacrificeAllyForBurstEffect : IAbilityEffectHandler
{
    public string EffectKey => "sacrifice_ally_for_burst";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive ||
            ctx.PrimaryTarget.Faction != ctx.SourceFaction || ctx.PrimaryTarget.IsCommander)
        {
            return;
        }

        // Kill the sacrificed ally with lethal True damage so UnitDied / Reforming / Blight Capacitor triggers all fire.
        int lethal = ctx.PrimaryTarget.CurrentHp + ctx.PrimaryTarget.Shield + 10;
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, lethal, DamageType.True, isAbilityDamage: true);

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        int healAmount = spec.Range > 0 ? spec.Range : 6;
        if (commander is not null && commander.IsAlive && healAmount > 0)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, commander.Id, healAmount);
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? enemy = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(u => u.CurrentHp + u.Shield)
            .ThenBy(u => u.Id)
            .FirstOrDefault();

        if (enemy is not null)
        {
            int dmg = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
            if (dmg > 0)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, dmg, spec.DamageType, isAbilityDamage: true);
            }

            if (spec.Status.HasValue && spec.StatusStacks > 0 && enemy.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}
