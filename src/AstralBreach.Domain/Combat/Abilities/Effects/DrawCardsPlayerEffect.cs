using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class DrawCardsPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "draw_cards_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.DrawPlayerCards(spec.Amount);
        }
    }
}
