using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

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

    [Fact]
    public void VfxAccentPrefersFrameThenAuraThenCrownThenMantle()
    {
        Assert.Null(StandeeCosmetics.VfxAccentOf([]));

        HeroCosmeticDefinition mantle = Cosmetic("cos_m", CosmeticSlot.Mantle, "#112233", "#445566");
        HeroCosmeticDefinition crown = Cosmetic("cos_c", CosmeticSlot.Crown, "#223344", "#556677");
        HeroCosmeticDefinition aura = Cosmetic("cos_a", CosmeticSlot.Aura, "#334455", "#667788");
        HeroCosmeticDefinition frame = Cosmetic("cos_f", CosmeticSlot.Frame, "#445566", "#778899");

        Assert.Equal(new CommanderVfxAccent(Color.FromHtml("#112233"), Color.FromHtml("#445566")), StandeeCosmetics.VfxAccentOf([mantle]));
        Assert.Equal(new CommanderVfxAccent(Color.FromHtml("#223344"), Color.FromHtml("#556677")), StandeeCosmetics.VfxAccentOf([mantle, crown]));
        Assert.Equal(new CommanderVfxAccent(Color.FromHtml("#334455"), Color.FromHtml("#667788")), StandeeCosmetics.VfxAccentOf([mantle, crown, aura]));
        Assert.Equal(new CommanderVfxAccent(Color.FromHtml("#445566"), Color.FromHtml("#778899")), StandeeCosmetics.VfxAccentOf([mantle, crown, aura, frame]));
    }

    private static HeroCosmeticDefinition[] OnePerSlot() =>
    [
        Cosmetic("cos_crown", CosmeticSlot.Crown, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_aura", CosmeticSlot.Aura, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_frame", CosmeticSlot.Frame, "#FFFFFF", "#FFFFFF"),
        Cosmetic("cos_mantle", CosmeticSlot.Mantle, "#FFFFFF", "#FFFFFF"),
    ];

    private static HeroCosmeticDefinition Cosmetic(string id, CosmeticSlot slot, string primary, string secondary) => new(
        new CosmeticDefId(id),
        "Test Cosmetic",
        "A cosmetic for tests.",
        slot,
        CosmeticRarity.Rare,
        new CosmeticLook(CosmeticStyle.HaloTorus, HexColor.Parse(primary), HexColor.Parse(secondary)),
        new CosmeticAcquisition(CosmeticSetId.MachVanguard, CosmeticUnlockRule.EliteAndBoss));
}
