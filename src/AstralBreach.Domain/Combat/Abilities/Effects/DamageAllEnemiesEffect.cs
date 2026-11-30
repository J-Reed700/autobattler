using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        bool anyKilled = false;

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            if (AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount))
            {
                anyKilled = true;
            }
        }

        if (anyKilled && spec.Range > 0 && ctx.SourceFaction == Faction.Player)
        {
            ctx.Battle.AddPlayerEnergy(spec.Range);
        }
    }
}
