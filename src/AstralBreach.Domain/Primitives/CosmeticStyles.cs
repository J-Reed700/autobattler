namespace AstralBreach.Domain.Primitives;

/// <summary>Single owner mapping each <see cref="CosmeticStyle"/> to its <see cref="CosmeticSlot"/>.</summary>
public static class CosmeticStyles
{
    /// <summary>Returns the slot that <paramref name="style"/> belongs to.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="style"/> is not a defined cosmetic style.</exception>
    public static CosmeticSlot SlotOf(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HaloTorus or
        CosmeticStyle.TriSpire or
        CosmeticStyle.EmberCrest or
        CosmeticStyle.CrescentHorns or
        CosmeticStyle.LaurelArc or
        CosmeticStyle.OrbitDiadem => CosmeticSlot.Crown,

        CosmeticStyle.HexShards or
        CosmeticStyle.CinderRing or
        CosmeticStyle.FrostOrbit or
        CosmeticStyle.SporeMotes or
        CosmeticStyle.CoronaRings or
        CosmeticStyle.KineticBands => CosmeticSlot.Aura,

        CosmeticStyle.BrassBevel or
        CosmeticStyle.PrismFoil or
        CosmeticStyle.MoltenRim or
        CosmeticStyle.LunarRim or
        CosmeticStyle.HazardRim or
        CosmeticStyle.JadeRim => CosmeticSlot.Frame,

        CosmeticStyle.WingPinions or
        CosmeticStyle.ClockBlades or
        CosmeticStyle.AnvilShoulders or
        CosmeticStyle.BoneSpines or
        CosmeticStyle.MoonArcs or
        CosmeticStyle.JetFins => CosmeticSlot.Mantle,

        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown cosmetic style.")
    };

    /// <summary>Asserts that <paramref name="style"/> belongs to <paramref name="expected"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="style"/> is not a defined cosmetic style.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="style"/> belongs to a different slot.</exception>
    public static void RequireSlot(CosmeticStyle style, CosmeticSlot expected)
    {
        CosmeticSlot actual = SlotOf(style);
        if (actual != expected)
        {
            throw new InvalidOperationException($"Style '{style}' belongs to {actual}, not {expected}.");
        }
    }
}
