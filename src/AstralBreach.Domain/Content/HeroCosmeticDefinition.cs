using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Strictly cosmetic Commander trophy awarded on top of Elite/Boss loot or prestige mastery.
/// Carries zero combat stats and cannot affect simulation determinism or difficulty.
/// </summary>
/// <param name="Id">The cosmetic's ID.</param>
/// <param name="Name">The name the cosmetic is shown by.</param>
/// <param name="Description">What the cosmetic is, in words.</param>
/// <param name="Rarity">How rare the cosmetic is.</param>
/// <param name="Look">How the cosmetic is drawn.</param>
/// <param name="Acquisition">Which set the cosmetic belongs to and how it is unlocked.</param>
public sealed record HeroCosmeticDefinition(
    CosmeticDefId Id,
    string Name,
    string Description,
    CosmeticRarity Rarity,
    CosmeticLook Look,
    CosmeticAcquisition Acquisition)
{
    /// <summary>Where on the commander the cosmetic is worn: the one slot its style is made for.</summary>
    public CosmeticSlot Slot => CosmeticStyles.SlotOf(Look.Style);

    /// <summary>Whether the cosmetic can be worn in <paramref name="slot"/>: only the slot it is made for.</summary>
    public bool FitsSlot(CosmeticSlot slot) => Slot == slot;
}
