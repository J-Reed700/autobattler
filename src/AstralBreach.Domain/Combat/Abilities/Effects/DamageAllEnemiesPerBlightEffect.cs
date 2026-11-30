using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DamageAllEnemiesPerBlightEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_per_blight";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int baseDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int perBlight = Math.Max(1, spec.Radius);

        foreach (Unit enemy in ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id))
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            int blightStacks = enemy.Statuses.GetStacks(StatusType.Blight);
            int totalDamage = Math.Max(0, baseDamage + (blightStacks * perBlight));
            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, totalDamage);
        }
    }
}
