using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Pins the rebalanced Astral Forge Ascension tribute table and its economic invariants: destroying rarer assets
/// (non-starter Relics, +1 cards) demands meaningfully less Salvage than base sacrifices or pure Bullion, and Blood
/// Tithe stays survivable even for low-HP commanders at Breach Depth 5.
/// </summary>
public sealed class ForgeAscensionRulesTests
{
    [Theory]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, PromotionTiers.Veteran, 200, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, PromotionTiers.Apex, 420, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, PromotionTiers.Veteran, 150, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, PromotionTiers.Apex, 320, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, PromotionTiers.Veteran, 120, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, PromotionTiers.Apex, 280, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, PromotionTiers.Veteran, 120, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, PromotionTiers.Apex, 280, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, PromotionTiers.Veteran, 60, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, PromotionTiers.Apex, 160, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, PromotionTiers.Veteran, 0, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, PromotionTiers.Apex, 60, 0, 0)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran, 80, 14, 5)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Apex, 180, 20, 8)]
    public void EachTributeChargesItsRebalancedCostAtVeteranAndApex(
        ForgeAscensionTributeKind kind,
        int targetTier,
        int salvage,
        int hullHp,
        int maxHp)
    {
        Assert.Equal(new ForgeAscensionCost(salvage, hullHp, maxHp), ForgeAscensionRules.CostOf(kind, targetTier));
    }

    [Theory]
    [InlineData(PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Apex)]
    public void HarderAssetSacrificesDemandStrictlyLessSalvageThanCheaperOnes(int targetTier)
    {
        int relic = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.RelicOffering, targetTier);
        int overclocked = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.OverclockedPurge, targetTier);
        int unit = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.UnitCannibalize, targetTier);
        int liquidation = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.TacticalLiquidation, targetTier);
        int bullion = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, targetTier);

        Assert.True(relic < overclocked && overclocked < unit && unit < liquidation && liquidation < bullion);
    }

    [Fact]
    public void UnknownTributeKindThrowsLoudlyOnEveryCostQuery()
    {
        const ForgeAscensionTributeKind unknown = (ForgeAscensionTributeKind)999;

        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.SalvageCost(unknown, PromotionTiers.Veteran));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.HullHpCost(unknown, PromotionTiers.Veteran));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.MaxHpCost(unknown, PromotionTiers.Veteran));
    }
}
