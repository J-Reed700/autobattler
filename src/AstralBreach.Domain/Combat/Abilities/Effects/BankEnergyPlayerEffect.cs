using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class BankEnergyPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "bank_energy_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.BankPlayerEnergy(spec.Amount);
        }
    }
}
