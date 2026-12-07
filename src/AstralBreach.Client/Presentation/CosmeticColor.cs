using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Single owner converting cosmetic colors, sets, rarities, and styles into UI colors and shader indices.</summary>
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

    public static float RarityBoost(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Uncommon => 0.0f,
        CosmeticRarity.Rare => 0.50f,
        CosmeticRarity.Mythic => 1.0f,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a cosmetic rarity.")
    };

    public static int SlotIndex(CosmeticSlot slot) => slot switch
    {
        CosmeticSlot.Crown => 0,
        CosmeticSlot.Aura => 1,
        CosmeticSlot.Frame => 2,
        CosmeticSlot.Mantle => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Unknown cosmetic slot.")
    };

    public static int StyleVariant(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HaloTorus or CosmeticStyle.HexShards or CosmeticStyle.BrassBevel or CosmeticStyle.WingPinions => 0,
        CosmeticStyle.TriSpire or CosmeticStyle.CinderRing or CosmeticStyle.PrismFoil or CosmeticStyle.ClockBlades => 1,
        CosmeticStyle.EmberCrest or CosmeticStyle.FrostOrbit or CosmeticStyle.MoltenRim or CosmeticStyle.AnvilShoulders => 2,
        CosmeticStyle.CrescentHorns or CosmeticStyle.SporeMotes or CosmeticStyle.LunarRim or CosmeticStyle.BoneSpines => 3,
        CosmeticStyle.LaurelArc or CosmeticStyle.CoronaRings or CosmeticStyle.HazardRim or CosmeticStyle.MoonArcs => 4,
        CosmeticStyle.OrbitDiadem or CosmeticStyle.KineticBands or CosmeticStyle.JadeRim or CosmeticStyle.JetFins => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown cosmetic style.")
    };
}
