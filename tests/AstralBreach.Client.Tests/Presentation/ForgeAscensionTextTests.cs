using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ForgeAscensionTextTests
{
    [Theory]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, "CHASSIS CANNIBALIZATION")]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, "BLOOD REACTOR TITHE")]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, "ASTRAL BULLION VAULT")]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, "CYBERNETIC SMELTING")]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, "RELIC DISASSEMBLY")]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, "OVERCLOCKED PURGE")]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, "TACTICAL LIQUIDATION")]
    public void EveryTributeHasATitleAndSacrificeHeader(ForgeAscensionTributeKind kind, string expectedTitle)
    {
        Assert.Equal(expectedTitle, ForgeAscensionText.TributeTitle(kind));
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.SacrificeStepHeader(kind)));
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.Waiting(kind, targetPicked: true)));
        Assert.False(string.IsNullOrWhiteSpace(ForgeAscensionText.CannotAfford(kind)));
    }

    [Fact]
    public void TierCostReadsItsFiguresDirectlyFromTheSnapshot()
    {
        var price = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Apex, SalvageCost: 560, HullHpCost: 0, MaxHpCost: 0, CanAffordResources: true);
        Assert.Equal("560 Salvage", ForgeAscensionText.TierCost(ForgeAscensionTributeKind.AstralBullion, price));

        var blood = new ForgeAscensionTierPriceSnapshot(PromotionTiers.Veteran, SalvageCost: 80, HullHpCost: 20, MaxHpCost: 7, CanAffordResources: true);
        Assert.Equal("Lose 20 Hull HP & -7 Max HP + 80 Salvage", ForgeAscensionText.TierCost(ForgeAscensionTributeKind.BloodTithe, blood));
    }

    [Fact]
    public void StartingTierBadgesShowStarsOnlyWhenPromoted()
    {
        Assert.Null(CardStartingTierText.PromotedBadge(PromotionTiers.Base));
        Assert.Equal("★★", CardStartingTierText.PromotedBadge(PromotionTiers.Veteran));
        Assert.Equal("★★★", CardStartingTierText.PromotedBadge(PromotionTiers.Apex));
        Assert.Equal("★ → ★★", CardStartingTierText.Jump(PromotionTiers.Base, PromotionTiers.Veteran));
        Assert.Equal("★★ → ★★★", CardStartingTierText.Jump(PromotionTiers.Veteran, PromotionTiers.Apex));
    }
}
