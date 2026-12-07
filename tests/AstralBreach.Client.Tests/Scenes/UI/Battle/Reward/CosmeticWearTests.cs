using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Reward;

public sealed class CosmeticWearTests
{
    private static readonly CommanderDefId Solarius = new("solarius");
    private static readonly CommanderDefId Vaelis = new("commander_vaelis");

    private readonly HeroCosmeticDefinition _cosmetic = ShippedContent.Catalog.Cosmetics.Values.First();

    [Fact]
    public void ACosmeticTheCommanderHasOnIsWorn()
    {
        Assert.True(CosmeticWear.IsWorn(Wearing(Solarius, _cosmetic.Id), Solarius, _cosmetic));
    }

    [Fact]
    public void ACommanderWhoWearsNothingDoesntWearIt()
    {
        Assert.False(CosmeticWear.IsWorn(HeroCosmeticsSnapshot.Empty, Solarius, _cosmetic));
    }

    [Fact]
    public void AnotherCosmeticInItsSlotLeavesItOff()
    {
        Assert.False(CosmeticWear.IsWorn(Wearing(Solarius, new CosmeticDefId("cosmetic_other")), Solarius, _cosmetic));
    }

    [Fact]
    public void AnotherCommanderWearingItLeavesItOffThisOne()
    {
        Assert.False(CosmeticWear.IsWorn(Wearing(Vaelis, _cosmetic.Id), Solarius, _cosmetic));
    }

    private HeroCosmeticsSnapshot Wearing(CommanderDefId commander, CosmeticDefId worn) => new(
        new[] { _cosmetic.Id, worn }.ToFrozenSet(),
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
        {
            [commander] = new Dictionary<CosmeticSlot, CosmeticDefId> { [_cosmetic.Slot] = worn },
        },
        FrozenDictionary<CommanderDefId, ActiveCosmeticSetSnapshot>.Empty);
}
