using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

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
        HeroCosmeticDefinition[] other = [.. OnePerSlot().Select(cosmetic => cosmetic.Slot == slot ? Cosmetic("cos_other", slot, "#FFFFFF", "#FFFFFF") : cosmetic)];

        Assert.NotEqual(StandeeCosmetics.Worn(OnePerSlot()), StandeeCosmetics.Worn(other));
    }

    [Fact]
    public void NoCosmeticsAreWornApartFromAny() =>
        Assert.NotEqual(StandeeCosmetics.Worn([]), StandeeCosmetics.Worn([Cosmetic("cos_crown", CosmeticSlot.Crown, "#FFFFFF", "#FFFFFF")]));

    private static HeroCosmeticDefinition[] OnePerSlot() =>
    [
        Cosmetic("cos_crown", CosmeticSlot.Crown, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_aura", CosmeticSlot.Aura, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_frame", CosmeticSlot.Frame, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_mantle", CosmeticSlot.Mantle, "#FFFFFF", "#FFFFFF"),
    ];

    private static HeroCosmeticDefinition Cosmetic(string id, CosmeticSlot slot, string primary, string secondary) =>
        TestCosmetics.InSlot(id, slot).Painted(primary, secondary);
}
