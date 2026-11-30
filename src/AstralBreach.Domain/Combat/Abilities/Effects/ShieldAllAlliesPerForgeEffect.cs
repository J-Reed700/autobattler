using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class ShieldAllAlliesPerForgeEffect : IAbilityEffectHandler
{
    public string EffectKey => "shield_all_allies_per_forge";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        IReadOnlyList<Unit> allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction);
        int totalForges = 0;
        bool hasForgeUnit = false;
        for (int i = 0; i < allies.Count; i++)
        {
            totalForges += allies[i].ForgeCount;
            if (allies[i].Definition.Traits?.Contains(UnitTrait.Forge) == true)
            {
                hasForgeUnit = true;
            }
        }

        if (totalForges == 0 && hasForgeUnit)
        {
            totalForges = 1;
        }

        int perForge = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (totalForges * perForge);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in allies.OrderBy(u => u.Id))
        {
            if (ally.IsAlive)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
            }
        }
    }
}
