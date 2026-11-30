using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class EclipsePolarityStrikeEffect : IAbilityEffectHandler
{
    public string EffectKey => "eclipse_polarity_strike";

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
            Unit? primaryEnemy = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive && ctx.PrimaryTarget.Faction == enemyFaction
                ? ctx.PrimaryTarget
                : ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.CurrentHp + u.Shield).ThenBy(u => u.Id).FirstOrDefault();

            HexCoord? center = (primaryEnemy is not null ? ctx.Battle.Grid.GetUnitPosition(primaryEnemy.Id) : null)
                ?? ctx.TargetHex
                ?? ctx.ResolvedSourceHex;

            var victims = new List<Unit>();
            if (spec.Radius > 0 && center.HasValue)
            {
                victims.AddRange(AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, spec.Radius));
                if (primaryEnemy is not null && !victims.Any(v => v.Id == primaryEnemy.Id))
                {
                    victims.Add(primaryEnemy);
                }
            }
            else if (primaryEnemy is not null)
            {
                victims.Add(primaryEnemy);
            }

            StatusType status = spec.Status ?? StatusType.PlasmaBurn;
            foreach (Unit victim in victims)
            {
                if (!victim.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, total, DamageType.Flux, ctx.IsAbilityEffect);
                if (victim.IsAlive && spec.StatusStacks > 0)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, status, spec.StatusStacks);
                }
            }
        }
        else
        {
            Unit? primaryAlly = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive && ctx.PrimaryTarget.Faction == ctx.SourceFaction
                ? ctx.PrimaryTarget
                : ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.CurrentHp + u.Shield).ThenBy(u => u.Id).FirstOrDefault();

            HexCoord? center = (primaryAlly is not null ? ctx.Battle.Grid.GetUnitPosition(primaryAlly.Id) : null)
                ?? ctx.TargetHex
                ?? ctx.ResolvedSourceHex;

            var allies = new List<Unit>();
            if (spec.Radius > 0 && center.HasValue)
            {
                allies.AddRange(AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, spec.Radius));
                if (primaryAlly is not null && !allies.Any(a => a.Id == primaryAlly.Id))
                {
                    allies.Add(primaryAlly);
                }
            }
            else if (primaryAlly is not null)
            {
                allies.Add(primaryAlly);
            }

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
