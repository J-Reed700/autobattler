using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BlinkUnitEffect : IAbilityEffectHandler
{
    public string EffectKey => "blink_unit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? mover = ctx.PrimaryTarget ?? ctx.Battle.GetCommander(ctx.SourceFaction);
        if (mover is null || !mover.IsAlive || !ctx.TargetHex.HasValue)
        {
            return;
        }

        ctx.Battle.BlinkUnit(mover.Id, ctx.TargetHex.Value);
    }
}
