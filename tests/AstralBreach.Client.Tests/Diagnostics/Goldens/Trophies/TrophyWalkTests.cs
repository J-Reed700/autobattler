using AstralBreach.Client.Diagnostics.Goldens.RunEnd;
using AstralBreach.Client.Diagnostics.Goldens.Trophies;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Diagnostics.Goldens.Trophies;

public sealed class TrophyWalkTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void TrophyWalkCollectsTrophiesInAtLeastThreeSlots()
    {
        TrophyWalk walk = TrophyWalk.Take(_catalog);

        IReadOnlySet<CosmeticDefId> unlocked = walk.Meta.GetSnapshot().Cosmetics.UnlockedIds;
        int distinctSlots = unlocked.Select(id => _catalog.GetCosmetic(id).Slot).Distinct().Count();
        Assert.True(distinctSlots >= 3, $"The walk's {unlocked.Count} trophies fill {distinctSlots} slots.");
    }

    [Fact]
    public void LostRunCollectsAtLeastOneTrophyBeforeDefeat()
    {
        LostRun lost = LostRun.Play(_catalog);

        Assert.NotEmpty(lost.Meta.GetSnapshot().Cosmetics.UnlockedIds);
    }
}
