using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DetonateBlightAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_blight_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int perStack = Math.Max(1, spec.Amount);
        var afflicted = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u => u.Statuses.GetStacks(StatusType.Blight) > 0)
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit enemy in afflicted)
        {
            int stacks = enemy.Statuses.GetStacks(StatusType.Blight);
            int damage = stacks * perStack;
            int consume = (stacks + 1) / 2;
            enemy.Statuses.ConsumeStacks(StatusType.Blight, consume);
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, damage, spec.DamageType, ctx.IsAbilityEffect);
        }
    }
}
