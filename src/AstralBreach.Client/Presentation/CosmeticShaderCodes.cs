using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The one owner of the integers the cosmetic shaders and the standee cosmetics are keyed by: a slot's kind and a style's place among its slot's styles.</summary>
public static class CosmeticShaderCodes
{
    /// <summary>The kind the badge shader draws <paramref name="slot"/>'s motif by.</summary>
    public static int SlotKind(CosmeticSlot slot) => slot switch
    {
        CosmeticSlot.Crown => 0,
        CosmeticSlot.Aura => 1,
        CosmeticSlot.Frame => 2,
        CosmeticSlot.Mantle => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Unknown cosmetic slot.")
    };

    /// <summary>The place of <paramref name="style"/> among the styles of its slot, counted from 1.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="style"/> is not a defined style.</exception>
    public static int StyleCode(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HaloTorus or CosmeticStyle.HexShards or CosmeticStyle.BrassBevel or CosmeticStyle.WingPinions => 1,
        CosmeticStyle.TriSpire or CosmeticStyle.CinderRing or CosmeticStyle.PrismFoil or CosmeticStyle.ClockBlades => 2,
        CosmeticStyle.EmberCrest or CosmeticStyle.FrostOrbit or CosmeticStyle.MoltenRim or CosmeticStyle.AnvilShoulders => 3,
        CosmeticStyle.CrescentHorns or CosmeticStyle.SporeMotes or CosmeticStyle.LunarRim or CosmeticStyle.BoneSpines => 4,
        CosmeticStyle.LaurelArc or CosmeticStyle.CoronaRings or CosmeticStyle.HazardRim or CosmeticStyle.MoonArcs => 5,
        CosmeticStyle.OrbitDiadem or CosmeticStyle.KineticBands or CosmeticStyle.JadeRim or CosmeticStyle.JetFins => 6,
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown cosmetic style.")
    };

    /// <summary>The place of <paramref name="style"/> among the styles of its slot, counted from 0, as the badge and portrait shaders read it.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="style"/> is not a defined style.</exception>
    public static int StyleVariant(CosmeticStyle style) => StyleCode(style) - 1;
}
