using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Verifies the Astral Forge Ascension tribute table's economic invariants: Apex always costs more than Veteran,
/// destroying rarer assets (non-starter Relics, +1 cards) demands strictly less Salvage than base sacrifices or pure
/// Bullion, only Blood Tithe spends Commander HP, and unknown kinds or tiers fail loudly.
/// </summary>
public sealed class ForgeAscensionRulesTests
{
    [Fact]
    public void CostOfMatchesEveryIndividualCostQueryAtBothTargetTiers()
    {
        foreach (ForgeAscensionTributeKind kind in Enum.GetValues<ForgeAscensionTributeKind>())
        {
            foreach (int tier in new[] { PromotionTiers.Veteran, PromotionTiers.Apex })
            {
                ForgeAscensionCost combined = ForgeAscensionRules.CostOf(kind, tier);

                Assert.Equal(ForgeAscensionRules.SalvageCost(kind, tier), combined.Salvage);
                Assert.Equal(ForgeAscensionRules.HullHpCost(kind, tier), combined.HullHp);
                Assert.Equal(ForgeAscensionRules.MaxHpCost(kind, tier), combined.MaxHp);
            }
        }
    }

    [Fact]
    public void ApexTributesCostStrictlyMoreThanVeteranAndOnlyBloodTitheSpendsCommanderHp()
    {
        foreach (ForgeAscensionTributeKind kind in Enum.GetValues<ForgeAscensionTributeKind>())
        {
            ForgeAscensionCost veteran = ForgeAscensionRules.CostOf(kind, PromotionTiers.Veteran);
            ForgeAscensionCost apex = ForgeAscensionRules.CostOf(kind, PromotionTiers.Apex);

            Assert.True(apex.Salvage > veteran.Salvage, $"{kind} Apex Salvage should exceed Veteran.");
            if (kind == ForgeAscensionTributeKind.BloodTithe)
            {
                Assert.True(veteran.HullHp > 0 && apex.HullHp > veteran.HullHp);
                Assert.True(veteran.MaxHp > 0 && apex.MaxHp > veteran.MaxHp);
            }
            else
            {
                Assert.Equal(0, veteran.HullHp);
                Assert.Equal(0, veteran.MaxHp);
                Assert.Equal(0, apex.HullHp);
                Assert.Equal(0, apex.MaxHp);
            }
        }
    }

    [Theory]
    [InlineData(PromotionTiers.Veteran)]
    [InlineData(PromotionTiers.Apex)]
    public void HarderAssetSacrificesDemandStrictlyLessSalvageThanCheaperOnes(int targetTier)
    {
        int relic = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.RelicOffering, targetTier);
        int overclocked = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.OverclockedPurge, targetTier);
        int unit = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.UnitCannibalize, targetTier);
        int gear = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.GearSmelt, targetTier);
        int liquidation = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.TacticalLiquidation, targetTier);
        int bullion = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, targetTier);

        Assert.True(relic < overclocked && overclocked < unit && unit < liquidation && liquidation < bullion);
        Assert.True(overclocked < gear && gear < liquidation);
    }

    [Theory]
    [InlineData(PromotionTiers.Base)]
    [InlineData(PromotionTiers.PastApex)]
    public void NonAscensionTargetTierThrowsLoudly(int invalidTier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, invalidTier));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.HullHpCost(ForgeAscensionTributeKind.BloodTithe, invalidTier));
        Assert.Throws<ArgumentOutOfRangeException>(() => ForgeAscensionRules.MaxHpCost(ForgeAscensionTributeKind.BloodTithe, invalidTier));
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
