using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GainStarsPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "gain_stars_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.AddStars(spec.Amount);
        }
    }
}
