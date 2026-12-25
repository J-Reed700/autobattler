using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// How a wardrobe shelves one slot's cosmetics: in its order (the ones the player has unlocked first, then the rarer
/// before the commoner, then by name), each with where it stands and what its button asks for. The title screen's
/// wardrobe and the deck viewer's both shelve a slot with it.
/// </summary>
public static class WardrobeShelf
{
    /// <summary>The cosmetics among <paramref name="cosmetics"/> made for <paramref name="slot"/>, in the wardrobe's order.</summary>
    public static IReadOnlyList<HeroCosmeticDefinition> InSlot(
        IEnumerable<HeroCosmeticDefinition> cosmetics, HeroCosmeticsSnapshot owned, CosmeticSlot slot)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        ArgumentNullException.ThrowIfNull(owned);
        return
        [
            .. cosmetics
                .Where(cosmetic => cosmetic.Slot == slot)
                .OrderBy(cosmetic => owned.IsUnlocked(cosmetic.Id) ? 0 : 1)
                .ThenByDescending(cosmetic => RarityRank(cosmetic.Rarity))
                .ThenBy(cosmetic => cosmetic.Name, StringComparer.Ordinal)
        ];
    }

    /// <summary>
    /// Where <paramref name="cosmetic"/> stands among <paramref name="owned"/> for a commander wearing
    /// <paramref name="worn"/> in its slot, or nothing there when that is null.
    /// </summary>
    public static WardrobeWear Wear(HeroCosmeticDefinition cosmetic, HeroCosmeticsSnapshot owned, CosmeticDefId? worn)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        ArgumentNullException.ThrowIfNull(owned);
        if (!owned.IsUnlocked(cosmetic.Id))
        {
            return WardrobeWear.Locked;
        }

        return worn == cosmetic.Id ? WardrobeWear.Worn : WardrobeWear.Owned;
    }

    /// <summary>
    /// What <paramref name="cosmetic"/>'s button asks its slot to wear while it stands at <paramref name="wear"/>:
    /// nothing once it is worn, so UNEQUIP empties the slot, and otherwise the cosmetic, which EQUIP puts on.
    /// </summary>
    public static CosmeticDefId? Request(HeroCosmeticDefinition cosmetic, WardrobeWear wear)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return wear switch
        {
            WardrobeWear.Locked => null,
            WardrobeWear.Owned => cosmetic.Id,
            WardrobeWear.Worn => null,
            _ => throw new ArgumentOutOfRangeException(nameof(wear), wear, "Unknown wardrobe wear state.")
        };
    }

    private static int RarityRank(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Uncommon => 0,
        CosmeticRarity.Rare => 1,
        CosmeticRarity.Mythic => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unknown cosmetic rarity.")
    };
}
