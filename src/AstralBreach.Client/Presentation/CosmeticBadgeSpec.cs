using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Inputs for rendering a dual-tone shader medallion badge.</summary>
public sealed record CosmeticBadgeSpec(
    CosmeticSlot Slot,
    CosmeticStyle Style,
    Color Primary,
    Color Secondary,
    CosmeticRarity Rarity,
    bool Unlocked,
    bool Worn)
{
    public static CosmeticBadgeSpec From(HeroCosmeticDefinition cosmetic, bool unlocked, bool worn)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return new CosmeticBadgeSpec(
            cosmetic.Slot,
            cosmetic.Look.Style,
            CosmeticColor.Primary(cosmetic),
            CosmeticColor.Secondary(cosmetic),
            cosmetic.Rarity,
            unlocked,
            worn);
    }
}
