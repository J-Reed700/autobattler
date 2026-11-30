using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Blight: each Blight stack on an enemy burns Flux damage.</summary>
internal sealed class BlightBonuses(TieredBonus<int> damagePerStack)
{
    public TieredBonus<int> DamagePerStack { get; } = damagePerStack;

    // "/s" and "decays 1/s" restate CombatTickService, which burns Blight once every TicksPerSecond ticks and then
    // consumes one stack; neither value is in this table, so they stay written out.
    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"{Amount(damagePerStack.Tier1)} Flux/stack DoT",
            $"{Amount(damagePerStack.Tier2)} Flux/stack DoT"),
        Tier1: $"Blight burns {Amount(damagePerStack.Tier1)} Flux/stack/s (decays 1/s)",
        Tier2: $"Blight burns {Amount(damagePerStack.Tier2)} Flux/stack/s (decays 1/s)");
}
