using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class EclipsePolarityNovaEffect : IAbilityEffectHandler
{
    public string EffectKey => "eclipse_polarity_nova";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int total = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + ctx.Battle.Conduit;
        if (total <= 0)
        {
            return;
        }

        if (ctx.Battle.Polarity == BattlePolarity.Solar)
        {
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            StatusType status = spec.Status ?? StatusType.PlasmaBurn;
            var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
            foreach (Unit enemy in enemies)
            {
                if (!enemy.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, total, DamageType.Flux, ctx.IsAbilityEffect);
                if (enemy.IsAlive && spec.StatusStacks > 0)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, status, spec.StatusStacks);
                }
            }
        }
        else
        {
            var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
            foreach (Unit ally in allies)
            {
                if (!ally.IsAlive)
                {
                    continue;
                }

                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, total);
                if (spec.Range > 0 && ally.Stats.MaxMana > 0)
                {
                    ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, spec.Range);
                }
            }
        }
    }
}
