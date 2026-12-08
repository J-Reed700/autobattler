using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Single owner of what an Astral Forge Ascension costs: each tribute's Salvage, hull and Max HP price by target tier.
/// Which assets can pay a tribute is <see cref="ForgeSacrificeRules"/>'s.
/// </summary>
public static class ForgeAscensionRules
{
    public const int BullionVeteranSalvage = 280;
    public const int BullionApexSalvage = 560;
    public const int LiquidationVeteranSalvage = 180;
    public const int LiquidationApexSalvage = 360;
    public const int StandardSacrificeVeteranSalvage = 120;
    public const int StandardSacrificeApexSalvage = 280;
    public const int PremiumSacrificeVeteranSalvage = 100;
    public const int PremiumSacrificeApexSalvage = 240;
    public const int BloodTitheVeteranSalvage = 80;
    public const int BloodTitheApexSalvage = 180;
    public const int BloodTitheVeteranHull = 20;
    public const int BloodTitheApexHull = 30;
    public const int BloodTitheVeteranMaxHp = 7;
    public const int BloodTitheApexMaxHp = 12;

    /// <summary>Salvage demanded by <paramref name="kind"/> to ascend a unit to <paramref name="targetTier"/>.</summary>
    public static int SalvageCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        bool apex = PromotionTiers.IsApexTier(targetTier);
        return kind switch
        {
            ForgeAscensionTributeKind.AstralBullion => apex ? BullionApexSalvage : BullionVeteranSalvage,
            ForgeAscensionTributeKind.TacticalLiquidation => apex ? LiquidationApexSalvage : LiquidationVeteranSalvage,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.GearSmelt => apex ? StandardSacrificeApexSalvage : StandardSacrificeVeteranSalvage,
            ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge => apex ? PremiumSacrificeApexSalvage : PremiumSacrificeVeteranSalvage,
            ForgeAscensionTributeKind.BloodTithe => apex ? BloodTitheApexSalvage : BloodTitheVeteranSalvage,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>Current Commander Hull HP sacrificed by <paramref name="kind"/> to reach <paramref name="targetTier"/>.</summary>
    public static int HullHpCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        return kind switch
        {
            ForgeAscensionTributeKind.BloodTithe => PromotionTiers.IsApexTier(targetTier) ? BloodTitheApexHull : BloodTitheVeteranHull,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => 0,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>Permanent Commander Max HP sacrificed by <paramref name="kind"/> to reach <paramref name="targetTier"/>.</summary>
    public static int MaxHpCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        return kind switch
        {
            ForgeAscensionTributeKind.BloodTithe => PromotionTiers.IsApexTier(targetTier) ? BloodTitheApexMaxHp : BloodTitheVeteranMaxHp,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => 0,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>What <paramref name="kind"/> costs to ascend a unit to <paramref name="targetTier"/>.</summary>
    public static ForgeAscensionCost CostOf(ForgeAscensionTributeKind kind, int targetTier) =>
        new(SalvageCost(kind, targetTier), HullHpCost(kind, targetTier), MaxHpCost(kind, targetTier));

    /// <summary>Whether <paramref name="targetTier"/> is a tier a Forge Ascension can raise a unit to (Veteran or Apex).</summary>
    private static bool IsAscensionTargetTier(int targetTier) => targetTier is PromotionTiers.Veteran or PromotionTiers.Apex;

    private static void RequireTargetTier(int targetTier)
    {
        if (!IsAscensionTargetTier(targetTier))
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetTier),
                targetTier,
                $"Forge ascension targets tier {PromotionTiers.Veteran} or {PromotionTiers.Apex}.");
        }
    }

    private static ArgumentOutOfRangeException UnknownTribute(ForgeAscensionTributeKind kind) =>
        new(nameof(kind), kind, "Unknown Forge Ascension tribute kind.");
}
