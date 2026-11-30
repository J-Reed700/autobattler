using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ExecuteLowHpTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "execute_low_hp_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive || target.Stats.MaxHp <= 0)
        {
            return;
        }

        double threshold = Math.Clamp(spec.Amount / 100.0, 0.05, 0.40);
        if (target.IsBoss)
        {
            threshold *= 0.5;
        }

        if ((double)target.CurrentHp / target.Stats.MaxHp <= threshold)
        {
            int lethal = target.CurrentHp + target.Shield + 10;
            DamageResult res = ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, lethal, DamageType.True, isAbilityDamage: true);
            if ((res.KilledTarget || !target.IsAlive) && spec.Range > 0)
            {
                AbilityEffectRegistry.ApplyKillRefund(spec, ctx, minEnergyRefund: 0);
            }
        }
    }
}
