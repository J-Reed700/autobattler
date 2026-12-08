using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Single owner converting cosmetic hex colors, sets and rarities into UI colors.</summary>
public static class CosmeticColor
{
    public static Color FromHex(HexColor hex) =>
        new(hex.R / 255.0f, hex.G / 255.0f, hex.B / 255.0f, 1.0f);

    public static Color Primary(HeroCosmeticDefinition cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return FromHex(cosmetic.Look.PrimaryColor);
    }

    public static Color Secondary(HeroCosmeticDefinition cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return FromHex(cosmetic.Look.SecondaryColor);
    }

    public static Color ForSet(CosmeticSetId setId) => setId switch
    {
        CosmeticSetId.CitadelCommand => AstralPalette.PlayerAccent,
        CosmeticSetId.CrucibleForge => AstralPalette.ForgeMoltenGold,
        CosmeticSetId.EclipseSolstice => AstralPalette.EclipseViolet,
        CosmeticSetId.MachVanguard => AstralPalette.KineticCrimson,
        CosmeticSetId.ChronoStasis => AstralPalette.ChronoEmerald,
        CosmeticSetId.AbyssalPrism => AstralPalette.TierApexGold,
        _ => throw new ArgumentOutOfRangeException(nameof(setId), setId, "Unknown cosmetic set.")
    };

    public static Color ForRarity(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Uncommon => AstralPalette.PlayerAccent,
        CosmeticRarity.Rare => AstralPalette.EclipseViolet,
        CosmeticRarity.Mythic => AstralPalette.TierApexGold,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a cosmetic rarity.")
    };
}
