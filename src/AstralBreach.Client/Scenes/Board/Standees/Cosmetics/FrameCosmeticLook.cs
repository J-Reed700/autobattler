using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>The shader style and dual-tone colors of a frame cosmetic worn on a commander's standee.</summary>
internal readonly record struct FrameCosmeticLook(int StyleCode, Color Primary, Color Secondary)
{
    /// <summary>Builds the frame look for <paramref name="style"/> in <paramref name="paint"/>.</summary>
    public static FrameCosmeticLook Of(CosmeticStyle style, CosmeticPaint paint) =>
        new(StyleCodeOf(style), paint.Primary, paint.Secondary);

    /// <summary>Maps a frame <paramref name="style"/> to its shader style code (1..6). Throws for any non-frame style.</summary>
    public static int StyleCodeOf(CosmeticStyle style) => style switch
    {
        CosmeticStyle.BrassBevel => 1,
        CosmeticStyle.PrismFoil => 2,
        CosmeticStyle.MoltenRim => 3,
        CosmeticStyle.LunarRim => 4,
        CosmeticStyle.HazardRim => 5,
        CosmeticStyle.JadeRim => 6,
        CosmeticStyle.HaloTorus or CosmeticStyle.TriSpire or CosmeticStyle.EmberCrest
            or CosmeticStyle.CrescentHorns or CosmeticStyle.LaurelArc or CosmeticStyle.OrbitDiadem
            or CosmeticStyle.HexShards or CosmeticStyle.CinderRing or CosmeticStyle.FrostOrbit
            or CosmeticStyle.SporeMotes or CosmeticStyle.CoronaRings or CosmeticStyle.KineticBands
            or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
            or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins =>
            throw new InvalidOperationException($"No frame is drawn in the style '{style}'."),
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style."),
    };
}
