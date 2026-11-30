using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ApplyStatusAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit enemy in enemies)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}
