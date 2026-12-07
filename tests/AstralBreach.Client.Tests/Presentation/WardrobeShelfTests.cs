using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class WardrobeShelfTests
{
    [Fact]
    public void ASlotsCosmeticsAreShelvedUnlockedFirstThenRarerFirstThenByName()
    {
        HeroCosmeticDefinition lockedMythic = Cosmetic("cos_a", "Zenith", CosmeticSlot.Crown, CosmeticRarity.Mythic);
        HeroCosmeticDefinition ownedUncommon = Cosmetic("cos_b", "Beacon", CosmeticSlot.Crown, CosmeticRarity.Uncommon);
        HeroCosmeticDefinition ownedRareLater = Cosmetic("cos_c", "Lantern", CosmeticSlot.Crown, CosmeticRarity.Rare);
        HeroCosmeticDefinition ownedRareEarlier = Cosmetic("cos_d", "Halo", CosmeticSlot.Crown, CosmeticRarity.Rare);
        HeroCosmeticDefinition otherSlot = Cosmetic("cos_e", "Aurora", CosmeticSlot.Aura, CosmeticRarity.Mythic);
        HeroCosmeticsSnapshot owned = Owning(ownedUncommon, ownedRareLater, ownedRareEarlier, otherSlot);

        IReadOnlyList<HeroCosmeticDefinition> shelf = WardrobeShelf.InSlot(
            [lockedMythic, ownedUncommon, ownedRareLater, otherSlot, ownedRareEarlier],
            owned,
            CosmeticSlot.Crown);

        Assert.Equal(["Halo", "Lantern", "Beacon", "Zenith"], shelf.Select(cosmetic => cosmetic.Name));
    }

    [Fact]
    public void NamesAreOrderedByTheirCharactersNotTheCulture()
    {
        HeroCosmeticDefinition lower = Cosmetic("cos_a", "aegis", CosmeticSlot.Frame, CosmeticRarity.Rare);
        HeroCosmeticDefinition upper = Cosmetic("cos_b", "Zephyr", CosmeticSlot.Frame, CosmeticRarity.Rare);

        IReadOnlyList<HeroCosmeticDefinition> shelf = WardrobeShelf.InSlot([lower, upper], HeroCosmeticsSnapshot.Empty, CosmeticSlot.Frame);

        Assert.Equal(["Zephyr", "aegis"], shelf.Select(cosmetic => cosmetic.Name));
    }

    [Fact]
    public void ASlotWithNoCosmeticsHasAnEmptyShelf() =>
        Assert.Empty(WardrobeShelf.InSlot([Cosmetic("cos_a", "Aurora", CosmeticSlot.Aura, CosmeticRarity.Rare)], HeroCosmeticsSnapshot.Empty, CosmeticSlot.Mantle));

    [Fact]
    public void ACosmeticIsLockedUntilUnlockedThenWornOnlyWhereItsSlotWearsIt()
    {
        HeroCosmeticDefinition halo = Cosmetic("cos_a", "Halo", CosmeticSlot.Crown, CosmeticRarity.Rare);
        HeroCosmeticDefinition beacon = Cosmetic("cos_b", "Beacon", CosmeticSlot.Crown, CosmeticRarity.Rare);

        Assert.Equal(WardrobeWear.Locked, WardrobeShelf.Wear(halo, Owning(beacon), worn: halo.Id));
        Assert.Equal(WardrobeWear.Owned, WardrobeShelf.Wear(halo, Owning(halo), worn: null));
        Assert.Equal(WardrobeWear.Owned, WardrobeShelf.Wear(halo, Owning(halo, beacon), worn: beacon.Id));
        Assert.Equal(WardrobeWear.Worn, WardrobeShelf.Wear(halo, Owning(halo), worn: halo.Id));
    }

    [Fact]
    public void AButtonAsksForItsCosmeticUntilItIsWornThenToEmptyTheSlot()
    {
        HeroCosmeticDefinition halo = Cosmetic("cos_a", "Halo", CosmeticSlot.Crown, CosmeticRarity.Rare);

        Assert.Equal(halo.Id, WardrobeShelf.Request(halo, WardrobeWear.Owned));
        Assert.Equal(halo.Id, WardrobeShelf.Request(halo, WardrobeWear.Locked));
        Assert.Null(WardrobeShelf.Request(halo, WardrobeWear.Worn));
    }

    private static HeroCosmeticDefinition Cosmetic(string id, string name, CosmeticSlot slot, CosmeticRarity rarity) =>
        new(
            new CosmeticDefId(id),
            name,
            "A trophy.",
            slot,
            rarity,
            new CosmeticLook(CosmeticStyle.HaloTorus, HexColor.Parse("#FF8C3B"), HexColor.Parse("#B8C4D4")),
            new CosmeticAcquisition(CosmeticSetId.MachVanguard, CosmeticUnlockRule.EliteAndBoss));

    private static HeroCosmeticsSnapshot Owning(params HeroCosmeticDefinition[] cosmetics) => new(
        cosmetics.Select(cosmetic => cosmetic.Id).ToFrozenSet(),
        FrozenDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>.Empty,
        FrozenDictionary<CommanderDefId, Application.Snapshots.ActiveCosmeticSetSnapshot>.Empty);
}
