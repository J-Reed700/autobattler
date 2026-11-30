using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GainConduitEffect : IAbilityEffectHandler
{
    public string EffectKey => "gain_conduit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount > 0)
        {
            ctx.Battle.AddConduit(spec.Amount);
        }
    }
}
