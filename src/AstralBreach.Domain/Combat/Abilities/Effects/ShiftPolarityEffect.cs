using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ShiftPolarityEffect : IAbilityEffectHandler
{
    public string EffectKey => "shift_polarity";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        ctx.Battle.ShiftPolarity(Math.Max(0, spec.Amount));
    }
}
