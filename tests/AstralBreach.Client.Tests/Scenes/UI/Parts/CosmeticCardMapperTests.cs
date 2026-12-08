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
    public void ACardIsTitledWithItsNameAndRarityAndNamedWithItsSet()
    {
        CosmeticCardModel card = CosmeticCardMapper.For(_halo, WardrobeWear.Owned, isNew: false);

        Assert.Equal($"{_halo.Name} · UNCOMMON", card.Copy.Title);
        Assert.Equal("MACH VANGUARD", card.Copy.SetLabel);
    }

    [Fact]
    public void AnUnlockedCardDescribesTheCosmeticAndALockedOneSaysWhereItDrops()
    {
        Assert.Equal(_halo.Description, CosmeticCardMapper.For(_halo, WardrobeWear.Worn, isNew: false).Copy.Description);
        Assert.Equal("LOCKED — Elite & Boss Trophy", CosmeticCardMapper.For(_halo, WardrobeWear.Locked, isNew: false).Copy.Description);
    }

    [Fact]
    public void AWornCardsButtonEmptiesTheSlotAndAnOwnedOnesDressesIt()
    {
        Assert.Null(CosmeticCardMapper.For(_halo, WardrobeWear.Worn, isNew: false).Request);
        Assert.Equal(Halo, CosmeticCardMapper.For(_halo, WardrobeWear.Owned, isNew: false).Request);
    }
}
