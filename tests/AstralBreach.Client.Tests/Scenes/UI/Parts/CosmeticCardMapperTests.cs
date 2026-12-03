using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Parts;

public sealed class CosmeticCardMapperTests
{
    private static readonly CosmeticDefId Halo = new("cos_crown_scrapyard_halo");

    private readonly HeroCosmeticDefinition _halo = ShippedContent.Catalog.GetCosmetic(Halo);

    [Fact]
    public void ACardIsTitledWithItsNameAndRarityOnTheSeparatorEveryBadgeLineUses()
    {
        Assert.Equal($"{_halo.Name} · UNCOMMON", CosmeticCardMapper.For(_halo, WardrobeWear.Owned).Title);
    }

    [Fact]
    public void AnUnlockedCardDescribesTheCosmeticAndALockedOneSaysWhereItDrops()
    {
        Assert.Equal(_halo.Description, CosmeticCardMapper.For(_halo, WardrobeWear.Worn).Description);
        Assert.Equal($"LOCKED — {_halo.SourceHint}", CosmeticCardMapper.For(_halo, WardrobeWear.Locked).Description);
    }

    [Fact]
    public void AWornCardsButtonEmptiesTheSlotAndAnOwnedOnesDressesIt()
    {
        Assert.Null(CosmeticCardMapper.For(_halo, WardrobeWear.Worn).Request);
        Assert.Equal(Halo, CosmeticCardMapper.For(_halo, WardrobeWear.Owned).Request);
    }
}
