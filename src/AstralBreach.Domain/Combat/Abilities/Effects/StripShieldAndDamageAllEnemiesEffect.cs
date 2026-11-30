using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class StripShieldAndDamageAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "strip_shield_and_damage_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            ctx.Battle.StripShield(enemy.Id, 0);
            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount);
        }
    }
}
