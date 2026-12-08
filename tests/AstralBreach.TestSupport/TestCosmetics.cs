using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.TestSupport;

/// <summary>
/// Hero cosmetics for tests that need a plain one: a Rare piece of the Mach Vanguard set, unlocked by elite and boss
/// drops, painted white and black. A test that needs another rarity, set, unlock or look changes it with <c>with</c>.
/// </summary>
public static class TestCosmetics
{
    /// <summary>A cosmetic in the first style made for <paramref name="slot"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="slot"/> is not a defined slot.</exception>
    public static HeroCosmeticDefinition InSlot(string id, CosmeticSlot slot)
    {
        CosmeticStyle[] styles = [.. Enum.GetValues<CosmeticStyle>().Where(style => CosmeticStyles.SlotOf(style) == slot)];
        return styles.Length == 0
            ? throw new ArgumentOutOfRangeException(nameof(slot), slot, "No cosmetic style is made for this slot.")
            : InStyle(id, styles[0]);
    }

    /// <summary>A cosmetic in <paramref name="style"/>, worn in the slot that style is made for.</summary>
    public static HeroCosmeticDefinition InStyle(string id, CosmeticStyle style) => new(
        new CosmeticDefId(id),
        id,
        "A cosmetic for tests.",
        CosmeticRarity.Rare,
        new CosmeticLook(style, HexColor.Parse("#FFFFFF"), HexColor.Parse("#000000")),
        new CosmeticAcquisition(CosmeticSetId.MachVanguard, new BattleTrophyUnlock(TrophyTier.EliteAndBoss)));

    /// <summary>The cosmetic, unlocked by <paramref name="unlock"/>.</summary>
    public static HeroCosmeticDefinition UnlockedBy(this HeroCosmeticDefinition cosmetic, CosmeticUnlockRule unlock) =>
        cosmetic with { Acquisition = cosmetic.Acquisition with { Unlock = unlock } };

    /// <summary>The cosmetic, a piece of <paramref name="setId"/>.</summary>
    public static HeroCosmeticDefinition InSet(this HeroCosmeticDefinition cosmetic, CosmeticSetId setId) =>
        cosmetic with { Acquisition = cosmetic.Acquisition with { SetId = setId } };

    /// <summary>The cosmetic, of <paramref name="rarity"/>.</summary>
    public static HeroCosmeticDefinition OfRarity(this HeroCosmeticDefinition cosmetic, CosmeticRarity rarity) =>
        cosmetic with { Rarity = rarity };

    /// <summary>The cosmetic, named <paramref name="name"/>.</summary>
    public static HeroCosmeticDefinition Named(this HeroCosmeticDefinition cosmetic, string name) =>
        cosmetic with { Name = name };

    /// <summary>The cosmetic, painted in the colors <paramref name="primary"/> and <paramref name="secondary"/>.</summary>
    public static HeroCosmeticDefinition Painted(this HeroCosmeticDefinition cosmetic, string primary, string secondary) =>
        cosmetic with { Look = cosmetic.Look with { PrimaryColor = HexColor.Parse(primary), SecondaryColor = HexColor.Parse(secondary) } };
}
