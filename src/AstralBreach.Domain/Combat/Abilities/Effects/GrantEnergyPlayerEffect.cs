using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class GrantEnergyPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_energy_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.AddPlayerEnergy(spec.Amount);
        }
    }
}
