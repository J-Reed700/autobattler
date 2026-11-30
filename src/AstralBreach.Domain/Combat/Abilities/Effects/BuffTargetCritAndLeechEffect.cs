using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BuffTargetCritAndLeechEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_crit_and_leech";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Radius);
        double bonusHaste = Math.Max(0.0, spec.FluxScaling);
        if (bonusAttack > 0 || bonusFlux > 0 || bonusHaste > 0.0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux, bonusHaste: bonusHaste);
        }

        if (spec.Range > 0)
        {
            var leechAdjustment = new TriggerDefinition(
                Id: new AugmentDefId("__inline_leech_buff"),
                Name: "Siphon Buff",
                Description: string.Empty,
                EventKind: string.Empty,
                Priority: TriggerPriority.Augment,
                OwnerOnly: true,
                AlliedOnly: false,
                Effects: [],
                BonusLeech: spec.Range / 100.0);
            target.ApplyEquipmentTriggerStats(leechAdjustment);
        }

        if (spec.StatusStacks > 0 && target.IsAlive)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, spec.StatusStacks);
        }
    }
}
