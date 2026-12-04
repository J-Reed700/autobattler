using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Steps;

/// <summary>The source's living commander loses the health as True damage that comes from no unit.</summary>
internal sealed class PayCommanderHealthStepRunner : StepRunner<PayCommanderHealthStep>
{
    protected override void Run(PayCommanderHealthStep step, EffectContext context, EffectKinds kinds)
    {
        if (context.Battle.GetCommander(context.SourceFaction) is Unit commander)
        {
            context.Battle.DealDamage(null, commander.Id, step.Health, DamageType.True, DamageOrigin.HealthCost);
        }
    }
}
