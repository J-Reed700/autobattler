using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Abilities;

/// <summary>Previews flux-scaled Order damage with optional per-star scaling using the exact execution formula.</summary>
public static class OrderAmountPreview
{
    public static int FluxScaledPlusPerEmber(
        int baseAmount,
        int sourceEffectiveFlux,
        double fluxRatio,
        double apexMultiplier,
        int embersAfterCost,
        int bonusPerEmber)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(embersAfterCost);
        int scaledBase = ApexScaling.Scaled(baseAmount, sourceEffectiveFlux, fluxRatio, apexMultiplier);
        return scaledBase + (embersAfterCost * bonusPerEmber);
    }

    public static int FluxScaledPlusPerEmber(
        Unit? source,
        int baseAmount,
        double fluxRatio,
        int embersAfterCost,
        int bonusPerEmber)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(embersAfterCost);
        int scaledBase = ApexScaling.Scaled(source, baseAmount, source?.EffectiveFlux ?? 0, fluxRatio);
        return scaledBase + (embersAfterCost * bonusPerEmber);
    }
}
