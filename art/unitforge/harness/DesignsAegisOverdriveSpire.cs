using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Ion Amplifier (<c>aegis_overdrive_spire</c>): an Aegis stacked-coil emitter spire. Three heavy cobalt-and-stone
/// angled buttress footing fins anchor a tapering gunmetal core wound with five stacked gleaming gold induction
/// torus coils separated by glowing cyan plasma discs, crowned at the apex by two symmetric white forked tuning
/// prongs in a V with a bright cyan lightning arc bolt snapping between their glowing tips. Elite bolts heavy
/// armoured cobalt buttress shields over the footing and thickens both the stacked gold coils and plasma discs;
/// Champion projects a floating translucent glowing hardlight hex crown cleanly above the tuning prongs anchored
/// by vertical cyan lightning arcs.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AegisOverdriveSpire(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var bolt = new RampStyle(Steps: 5, ShadowDrop: 0.06f, HighlightLift: 0.35f, HueShiftDegrees: 10f,
            ChromaScale: 1.25f);
        var u = new UnitBuild(new StructureRig(0.32f, 1.32f, 2.16f, 0.55f), UnitFaction.Aegis)
            .Standing("Idle", 0f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#5f86b0", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#cfd8e2", 0.11f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d8a948", 0.11f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4a5262", 0.09f, 0.05f))
            .Style(MaterialSlot.Stone, TwoTone.Of("#6e7c8e", 0.10f, 0.05f))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#5ff2ff"), bolt), 0f, 1f,
                true))
            .Style(MaterialSlot.Crystal, Hardlight.Style)
            .Scaled(1.12f * tier.Size());

        Matrix4x4 view = ViewerFrame.On(u, "base", Vector3.Zero);
        IonFooting(u, view, elite);
        IonCoilStack(u, view, elite);
        IonProngsAndCrown(u, view, elite, champion);
        return u;
    }

    private static void IonFooting(UnitBuild u, Matrix4x4 view, bool elite)
    {
        float baseR = elite ? 0.42f : 0.35f;
        u.Rigid("base", Faceted.Slab(MaterialSlot.Stone, 6, Faceted.Viewer, baseR, 0f, 0.14f, 0.015f), view);

        float reach = elite ? 0.51f : 0.44f, topY = elite ? 0.56f : 0.48f;
        Shape fin = Slab(MaterialSlot.Armor, elite ? 0.090f : 0.068f, 0.01f,
            V(0.08f, 0.10f), V(reach, 0.10f), V(reach, 0.19f), V(0.18f, topY), V(0.08f, topY));
        Shape stoneToe = Box(MaterialSlot.Stone, 0.17f, 0.12f, 0.12f, 0.012f);

        // Two front symmetric buttresses via Symmetry.Pair + one rear buttress.
        Symmetry.Pair(u, "base", fin, Rot(0f, 32f, 0f) * At(0f, 0f, 0.02f), view);
        Symmetry.Pair(u, "base", stoneToe, Rot(0f, 32f, 0f) * At(reach * 0.88f, 0.06f, 0.02f), view);
        u.Rigid("base", fin, Rot(0f, 90f, 0f) * At(0f, 0f, -0.02f) * view);

        if (!elite) return;
        Shape shield = Slab(MaterialSlot.Armor, 0.115f, 0.012f,
            V(0.10f, 0.12f), V(reach + 0.05f, 0.12f), V(reach + 0.03f, 0.26f), V(0.20f, 0.60f), V(0.10f, 0.60f));
        Shape edgeTrim = Slab(MaterialSlot.Trim, 0.122f, 0.006f,
            V(reach, 0.12f), V(reach + 0.05f, 0.12f), V(reach + 0.03f, 0.26f), V(0.20f, 0.60f),
            V(0.16f, 0.58f), V(reach - 0.02f, 0.25f));
        Symmetry.Pair(u, "base", shield, Rot(0f, 32f, 0f) * At(0f, 0f, 0.02f), view);
        Symmetry.Pair(u, "base", edgeTrim, Rot(0f, 32f, 0f) * At(0f, 0f, 0.02f), view);
    }

    private static void IonCoilStack(UnitBuild u, Matrix4x4 view, bool elite)
    {
        // Tapering gunmetal core rising solidly from the stone plinth into the prong socket.
        u.Rigid("shaft", Shape.Lathe(MaterialSlot.Gunmetal,
            [V(0f, 0.12f), V(0.22f, 0.12f), V(0.115f, 1.32f), V(0f, 1.32f)], 14), view);
        u.Rigid("shaft", Cyl(MaterialSlot.Gunmetal, 0.145f, 0.12f, 12, 0.012f), At(0f, 1.30f, 0f) * view);
        u.Rigid("shaft", Cyl(MaterialSlot.Trim, 0.155f, 0.055f, 12, 0.008f), At(0f, 1.34f, 0f) * view);

        const int coils = 5;
        float tubeR = elite ? 0.058f : 0.045f;
        float scaleR = elite ? 1.13f : 1.0f;
        for (int k = 0; k < coils; k++)
        {
            float t = k / (float)(coils - 1);
            float y = 0.44f + (t * 0.72f);
            float majorR = float.Lerp(0.285f, 0.155f, t) * scaleR;
            u.Rigid("shaft", Torus.Of(MaterialSlot.Trim, majorR, tubeR, 20, 8), At(0f, y, 0f) * view);

            if (k == coils - 1) continue;
            float discY = y + 0.09f;
            float discR = float.Lerp(0.285f, 0.155f, t + 0.125f) * (elite ? 1.08f : 0.90f) * scaleR;
            u.Rigid("shaft", Cyl(MaterialSlot.Energy, discR, elite ? 0.044f : 0.036f, 16, 0.006f),
                At(0f, discY, 0f) * view);
        }
    }

    private static void IonProngsAndCrown(UnitBuild u, Matrix4x4 view, bool elite, bool champion)
    {
        float tipX = elite ? 0.30f : 0.27f, tipY = 1.66f;
        Vector3[] prongPath = [new(0.06f, 1.34f, 0f), new(tipX * 0.76f, 1.48f, 0f), new(tipX, tipY, 0f)];
        Shape prong = Tube(MaterialSlot.Plate, prongPath, [0.054f, 0.048f, 0.042f], 8);
        Shape collar = Cyl(MaterialSlot.Trim, 0.060f, 0.055f, 8, 0.008f);
        Shape tipOrb = Ball(MaterialSlot.Energy, 0.058f, 10);
        Symmetry.Pair(u, "crown", prong, Id, view);
        Symmetry.Pair(u, "crown", collar, At(tipX * 0.76f, 1.48f, 0f), view);
        Symmetry.Pair(u, "crown", tipOrb, At(tipX, tipY + 0.015f, 0f), view);

        // Thick jagged cyan lightning arc snapping between the two symmetric prong tips (>= 2px thick).
        Vector3 left = new(-tipX, tipY + 0.015f, 0f), right = new(tipX, tipY + 0.015f, 0f);
        Vector3[] arc =
        [
            left,
            Vector3.Lerp(left, right, 0.34f) + new Vector3(0f, 0.075f, 0f),
            Vector3.Lerp(left, right, 0.66f) + new Vector3(0f, -0.075f, 0f),
            right,
        ];
        u.Rigid("crown", Tube(MaterialSlot.Energy, arc, [0.028f, 0.036f, 0.036f, 0.028f], 6), view);

        if (!champion) return;
        IonHexCrown(u, view, tipX, tipY);
    }

    private static void IonHexCrown(UnitBuild u, Matrix4x4 view, float tipX, float tipY)
    {
        // Floating translucent hardlight hex crown hovering cleanly above the prongs + vertical arc anchors.
        const float crownY = 2.08f, radius = 0.35f, t = 0.022f;
        Matrix4x4 crownAt = Rot(24f, 0f, 0f) * At(0f, crownY, 0f) * view;
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, radius - 0.055f, radius, -t, t),
            crownAt);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Crystal, 6, Faceted.Viewer, radius * 0.56f, radius - 0.055f,
            -t * 0.75f, t * 0.75f), crownAt);
        u.Rigid("crown", Faceted.Band(MaterialSlot.Energy, 6, Faceted.Viewer, radius * 0.44f, radius * 0.56f, -t, t),
            crownAt);
        u.Rigid("crown", Faceted.Slab(MaterialSlot.Crystal, 6, Faceted.Viewer, radius * 0.44f, -t * 0.75f, t * 0.75f),
            crownAt);

        Vector3[] anchor =
        [
            new(tipX, tipY + 0.015f, 0f),
            new(tipX * 0.92f, float.Lerp(tipY, crownY, 0.48f), 0.025f),
            new(tipX * 0.80f, crownY - 0.10f, 0f),
        ];
        Symmetry.Pair(u, "crown", Tube(MaterialSlot.Energy, anchor, [0.026f, 0.030f, 0.026f], 6), Id, view);
    }
}
