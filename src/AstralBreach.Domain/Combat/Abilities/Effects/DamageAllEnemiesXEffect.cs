using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageAllEnemiesXEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_x";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int x = Math.Max(0, ctx.XValue);
        if (x <= 0)
        {
            return;
        }

        int amount = (spec.Amount * x) + (int)Math.Round((ctx.SourceUnit?.EffectiveFlux ?? 0) * spec.FluxScaling);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();

        foreach (Unit enemy in enemies)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
            if (spec.Status.HasValue && spec.StatusStacks > 0 && enemy.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}
