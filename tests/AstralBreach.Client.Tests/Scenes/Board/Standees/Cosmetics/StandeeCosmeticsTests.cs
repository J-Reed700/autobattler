using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

public sealed class StandeeCosmeticsTests
{
    [Fact]
    public void TheSameCosmeticsInAnyOrderAreWornAlike() =>
        Assert.Equal(StandeeCosmetics.Worn(OnePerSlot()), StandeeCosmetics.Worn([.. Enumerable.Reverse(OnePerSlot())]));

    [Theory]
    [InlineData(CosmeticSlot.Crown)]
    [InlineData(CosmeticSlot.Aura)]
    [InlineData(CosmeticSlot.Frame)]
    [InlineData(CosmeticSlot.Mantle)]
    public void AnotherCosmeticInAnyOneSlotIsWornApart(CosmeticSlot slot)
    {
        HeroCosmeticDefinition[] other = [.. OnePerSlot().Select(cosmetic => cosmetic.Slot == slot ? Cosmetic("cos_other", slot) : cosmetic)];

        Assert.NotEqual(StandeeCosmetics.Worn(OnePerSlot()), StandeeCosmetics.Worn(other));
    }

    [Fact]
    public void NoCosmeticsAreWornApartFromAny() =>
        Assert.NotEqual(StandeeCosmetics.Worn([]), StandeeCosmetics.Worn([Cosmetic("cos_crown", CosmeticSlot.Crown)]));

    private static HeroCosmeticDefinition[] OnePerSlot() =>
    [
        Cosmetic("cos_crown", CosmeticSlot.Crown),
        Cosmetic("cos_aura", CosmeticSlot.Aura),
        Cosmetic("cos_frame", CosmeticSlot.Frame),
        Cosmetic("cos_mantle", CosmeticSlot.Mantle),
    ];

    private static HeroCosmeticDefinition Cosmetic(string id, CosmeticSlot slot) => new(
        new CosmeticDefId(id),
        "Test Cosmetic",
        "A cosmetic for tests.",
        slot,
        CosmeticRarity.Rare,
        new CosmeticLook("halo_torus", "#FFFFFF", "#FFFFFF"),
        "Elite & Boss Trophy Drop");
}
