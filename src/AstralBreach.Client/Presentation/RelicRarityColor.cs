using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>The accent a relic's rarity gives its card, strip and label on every screen that shows relics.</summary>
public static class RelicRarityColor
{
    /// <summary>The palette color for <paramref name="rarity"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">When <paramref name="rarity"/> is not a defined rarity.</exception>
    public static Color For(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Starter => AstralPalette.TextDim,
        RelicRarity.Common => AstralPalette.TextSecondary,
        RelicRarity.Rare => AstralPalette.PlayerAccent,
        RelicRarity.Boss => AstralPalette.AccentBrass,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a defined relic rarity.")
    };
}
