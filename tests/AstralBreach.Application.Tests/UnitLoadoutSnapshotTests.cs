using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>A unit's loadout snapshot stands at the promotion stage its tier has, as the Domain maps it.</summary>
public sealed class UnitLoadoutSnapshotTests
{
    [Theory]
    [InlineData(1, PromotionStage.Base)]
    [InlineData(2, PromotionStage.Veteran)]
    [InlineData(3, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.PastApex)]
    public void AUnitLoadoutStandsAtTheStageOfItsTier(int tier, PromotionStage stage)
    {
        var loadout = new UnitLoadoutSnapshot(tier, UnlockedTierBonuses.None, new UnitTierBaselineSnapshot(1, 0, 0, 1, 1.0), [], [], stage);

        Assert.Equal(stage, loadout.Stage);
    }
}
