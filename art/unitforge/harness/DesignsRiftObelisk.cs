using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Chrono Beacon (<c>rift_obelisk</c>): a Dead Space Marker-inspired dark obsidian double-helix monolith with
/// Chrono teal, champagne-gold, and glowing mint rift energy. A stepped octagonal obsidian-and-gold pedestal
/// with recessed glowing mint rift channels raises twin thick, beveled, twisting obsidian prongs that spiral around
/// a glowing rift core, sweep outward at mid-height, and curve back inward at the top to form twin converging
/// horns framing a hollow rift eye-slit, etched with glowing mint-cyan rune ribs. Elite adds flared champagne-and-gold
/// pedestal buttress claws, heavier armoured helix spires, bolder rune bands, and an orbiting ring of monolith
/// shards tethered by mint rift energy; Champion intensifies the glowing rift eye inside the upper horn gap, adds
/// upper orbiting rune fragments, and crowns the apex with a hovering gold-and-mint chrono astrolabe halo ring.
/// </summary>
public static partial class Designs
{
    private static UnitBuild RiftObelisk(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var mint = new RampStyle(Steps: 4, ShadowDrop: 0.06f, HighlightLift: 0.24f, HueShiftDegrees: 6f,
            ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.24f, 1.62f, 2.34f, 0.55f), UnitFaction.Chrono)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#26343a", 0.08f, 0.08f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3f8a86", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#c4b68c", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e0b452", 0.10f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#495556", 0.10f, 0.04f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5fffd0"), mint), 0f, 1f,
                true))
            .Glow(Rgb.FromHex("#5fffd0"))
            .Backdropped(Rgb.FromHex("#0f262b"))
            .Scaled(1.12f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        MarkerPedestal(u, view, elite);
        MarkerHelixSpires(u, view, elite, champion);
        if (elite) MarkerOrbitShards(u, view, champion);
        MarkerApex(u, view, elite, champion);
        return u;
    }

    private static Vector3 HelixPoint(float t, float phase, bool tall)
    {
        float maxH = tall ? 1.54f : 1.44f;
        float y = 0.22f + (t * maxH);
        float theta = phase + (t * 1.12f * MathF.PI);
        float radius = (0.145f * (1f - t)) + (0.21f * MathF.Sin(t * MathF.PI)) + (0.045f * (1f - (t * t)));
        if (t > 0.74f)
        {
            float pinch = (t - 0.74f) / 0.26f;
            radius = float.Lerp(radius, 0.068f, pinch * pinch);
        }
        return new Vector3(MathF.Cos(theta) * radius, y, MathF.Sin(theta) * radius * 0.72f);
    }

    private static void MarkerPedestal(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float r0 = elite ? 0.50f : 0.44f, r1 = elite ? 0.39f : 0.34f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 8, Faceted.Viewer, r0, 0f, 0.12f, 0.015f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Energy, 8, Faceted.Viewer, r1 - 0.01f, r1 + 0.025f, 0.115f, 0.155f),
            view);
        u.Rigid("base", Faceted.Slab(MaterialSlot.Gunmetal, 8, Faceted.Viewer, r1, 0.14f, 0.255f), view);
        u.Rigid("base", Faceted.Band(MaterialSlot.Trim, 8, Faceted.Viewer, r1 - 0.015f, r1 + 0.022f, 0.195f, 0.255f),
            view);

        if (!elite) return;
        Shape claw = Slab(MaterialSlot.Trim, 0.082f, 0.012f,
            V(-0.04f, 0f), V(0.18f, 0f), V(0.13f, 0.22f), V(0.03f, 0.44f), V(-0.04f, 0.44f));
        Shape inlay = Slab(MaterialSlot.Plate, 0.098f, 0.008f,
            V(0f, 0.06f), V(0.11f, 0.06f), V(0.07f, 0.22f), V(0.02f, 0.38f), V(0f, 0.38f));
        Symmetry.Pair(u, "base", claw, Rot(0f, -20f, 0f) * At(0.36f, 0.04f, 0.14f), view);
        Symmetry.Pair(u, "base", inlay, Rot(0f, -20f, 0f) * At(0.36f, 0.04f, 0.14f), view);
        Symmetry.Pair(u, "base", claw, Rot(0f, 20f, 0f) * At(0.36f, 0.04f, -0.14f), view);
    }

    private static void MarkerHelixSpires(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        bool tall = elite || champion;
        const int steps = 16;
        float[] radii =
        [
            .. Enumerable.Range(0, steps).Select(i =>
            {
                float t = i / (steps - 1f);
                float r = (0.096f * (1f - (0.38f * t))) - (0.036f * MathF.Pow(t, 3f));
                return elite ? r * 1.12f : r;
            }),
        ];
        for (int s = 0; s < 2; s++)
        {
            float phase = s == 0 ? 0f : MathF.PI;
            Vector3[] path = [.. Enumerable.Range(0, steps).Select(i => HelixPoint(i / (steps - 1f), phase, tall))];
            u.Rigid("shaft", Tube(MaterialSlot.Gunmetal, path, radii, 4, 0.72f, faceted: true), view);
            foreach (int k in new[] { 5, 11 })
            {
                MarkerSpireBand(u, path, k, radii[k] * 1.18f, elite ? 0.056f : 0.048f, MaterialSlot.Energy, view);
            }
            if (elite) MarkerSpireBand(u, path, 8, radii[8] * 1.18f, 0.068f, MaterialSlot.Armor, view);
        }
        float coreTop = tall ? 0.96f : 0.88f;
        u.Rigid("shaft", Tube(MaterialSlot.Energy, [new(0f, 0.24f, 0f), new(0f, coreTop, 0f)],
            [0.056f, 0.034f], 8), view);
    }

    private static void MarkerSpireBand(
        UnitBuild u, Vector3[] path, int k, float radius, float height, MaterialSlot slot, Matrix4x4 view)
    {
        Vector3 dir = Vector3.Normalize(path[Math.Min(k + 1, path.Length - 1)] - path[Math.Max(k - 1, 0)]);
        Matrix4x4 rot = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir));
        u.Rigid("shaft", Cyl(slot, radius, height, 6, 0.006f), rot * At(path[k]) * view);
    }

    private static void MarkerOrbitShards(UnitBuild u, Matrix4x4 view, bool champion)
    {
        // Dark obsidian rune-carved monolith fragments tethered cleanly to the Marker flanks by mint energy arcs.
        float waistY = champion ? 0.96f : 0.88f;
        Shape darkShard = Faceted.Solid(MaterialSlot.Gunmetal, 4, Faceted.Viewer,
            V(0f, -0.14f), V(0.068f, -0.02f), V(0.056f, 0.07f), V(0f, 0.16f));
        Shape runeStripe = Faceted.Band(MaterialSlot.Energy, 4, Faceted.Viewer, 0.056f, 0.072f, -0.028f, 0.028f);
        Shape waistArc = Tube(MaterialSlot.Energy,
            [new(0.14f, waistY, 0f), new(0.25f, waistY, 0.01f), new(0.36f, waistY, 0.02f)],
            [0.036f, 0.038f, 0.034f], 6);

        Symmetry.Pair(u, "shaft", waistArc, Id, view);
        Symmetry.Pair(u, "shaft", darkShard, At(0.36f, waistY, 0.02f), view);
        Symmetry.Pair(u, "shaft", runeStripe, At(0.36f, waistY, 0.02f), view);

        if (!champion) return;
        Shape upperArc = Tube(MaterialSlot.Energy,
            [new(0.12f, 1.38f, 0f), new(0.21f, 1.38f, 0.01f), new(0.31f, 1.38f, 0.02f)],
            [0.036f, 0.038f, 0.034f], 6);
        Symmetry.Pair(u, "crown", upperArc, Id, view);
        Symmetry.Pair(u, "crown", darkShard, Rot(0f, 0f, -12f) * At(0.31f, 1.38f, 0.02f), view);
        Symmetry.Pair(u, "crown", runeStripe, Rot(0f, 0f, -12f) * At(0.31f, 1.38f, 0.02f), view);
    }

    private static void MarkerApex(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        bool tall = elite || champion;
        float eyeY = tall ? 1.52f : 1.44f;
        u.Rigid("crown", Ball(MaterialSlot.Energy, champion ? 0.086f : 0.058f,
            champion ? 0.155f : 0.105f, champion ? 0.070f : 0.052f, 10, 8),
            At(0f, eyeY, 0f) * view);

        if (!champion) return;
        // Hovering champagne-gold & mint chrono astrolabe halo ring cleanly above the converging Marker tips.
        Matrix4x4 halo = At(0f, 2.13f, 0f) * view;
        u.Rigid("crown", Torus.Of(MaterialSlot.Energy, 0.195f, 0.030f, 24, 8), Rot(74f, 0f, 0f) * halo);
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.250f, 0.026f, 24, 6), Rot(74f, 0f, 0f) * halo);
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.056f, 0.088f, 0.056f, 10, 8), halo);
        for (int k = 0; k < 4; k++)
        {
            float a = k * MathF.PI / 2f;
            u.Rigid("crown", Clockwork.Needle(MaterialSlot.Plate, 0.085f, 0.042f, 0.032f),
                Rot(0f, 0f, (k * 90f) - 90f) * At(MathF.Cos(a) * 0.250f, MathF.Sin(a) * 0.250f, 0f) * halo);
        }
    }
}
