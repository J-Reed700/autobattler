using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// A mantle of fins spreading from behind a commander's card and swaying, leaned back with it. Each side has a fin in
/// the primary color, and for some styles a shorter one under it in the secondary.
/// </summary>
internal sealed class MantleCosmetic
{
    // Where behind the card the mantle spreads from: this high, and this far back.
    private const float Height = 0.92f;
    private const float Back = -0.28f;

    // How far the mantle leans back, as a share of the card's tilt.
    private const float Lean = 0.45f;

    // How far the mantle sways, in degrees, and how fast, in radians a second.
    private const float Sway = 2.6f;
    private const float SwaySpeed = 2.4f;

    private readonly Node3D _pivot = new() { Name = "CosmeticMantlePivot", Position = new Vector3(0.0f, Height, Back) };

    /// <summary>Builds a mantle of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="root"/>.</summary>
    public MantleCosmetic(Node3D root, string style, CosmeticPaint paint)
    {
        int tiers = TiersOf(style);
        root.AddChild(_pivot);
        StandardMaterial3D primary = paint.PrimaryMetal(1.85f);
        StandardMaterial3D secondary = paint.SecondaryMetal(1.65f);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int t = 0; t < tiers; t++)
            {
                _pivot.AddChild(new MeshInstance3D
                {
                    Mesh = new BoxMesh { Size = new Vector3(0.42f - (t * 0.10f), 0.12f, 0.04f) },
                    MaterialOverride = t == 0 ? primary : secondary,
                    Position = new Vector3(side * (0.72f - (t * 0.06f)), 0.14f - (t * 0.22f), -0.04f),
                    RotationDegrees = new Vector3(0.0f, -side * 16.0f, side * (22.0f - (t * 18.0f)))
                });
            }
        }
    }

    /// <summary>
    /// How many fins a side a mantle of <paramref name="style"/> has. No mantle is drawn in any other style, which
    /// throws.
    /// </summary>
    public static int TiersOf(string style) => style switch
    {
        "wing_pinions" or "clock_blades" or "bone_spines" => 2,
        "anvil_shoulders" or "moon_arcs" or "jet_fins" => 1,
        _ => throw new InvalidOperationException($"No mantle is drawn in the style '{style}'."),
    };

    public void Animate(StandeeBeat beat) =>
        _pivot.RotationDegrees = new Vector3(StandeeMotion.CardTiltDegrees * Lean, 0.0f, Sway * beat.Wave(SwaySpeed));
}
