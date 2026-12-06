using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Spore Skitterer: an Ossuary crawler like a woodlouse or trilobite. Five warm grey shell plates overlap from a narrow
/// tail to a broad front shield; at board size their laps merge into one smooth domed back, with nothing drawn across it.
/// A swollen spore sac sits low in a shell-coloured cup on the rear plates, one unbroken dome of green light. A low dark
/// head under the front shield's lip, its snout out ahead, looks straight along the body, its green eye pit showing in a dark ring, and its
/// two hooked bone mandibles open up and down in the body's midplane into a pincer, so the face stays symmetric and the
/// jaws reach out past it. It has no antennae: from the house camera a mirrored pair of whips either lines up into one
/// horn running on from the shell's top line or, raised, splays into two ears. Six legs in mirrored pairs bend at a
/// knee just outside the shell's edge and down to planted feet, in one flat grey. Everything is drawn in two flat tones but the
/// light, so nothing thin breaks into specks and the bone never outshines the sac. Elite swells the sac under three short
/// bone bars over its crown, each raising a thorn, a crown of three spikes. Champion rears a second, smaller head on a
/// thick raised neck behind the first, armed like it.
/// </summary>
public static partial class Designs
{
    private static readonly InsectPlan Skitterer = new()
    {
        Height = 0.32f, Tail = -0.9f, Waist = -0.2f, Chest = 0.25f, Neck = 0.5f, Snout = 0.82f, Span = 0.16f,
        Pairs = [(0.34f, 12f), (0.06f, 0f), (-0.18f, -15f)],
        Knee = V(0.44f, 0.3f), Ankle = V(0.62f, 0.04f), Toe = V(0.68f, 0f),
        Brow = new Vector3(0.08f, 0.45f, 0.74f), Feeler = new Vector3(0.11f, 0.75f, 0.78f),
    };

    /// <summary>
    /// The spore sac's centre and radii, which the elite's rib cage shares: low enough that its cup meets the shell close
    /// to level, where a cup standing proud folds into dark ticks along the join.
    /// </summary>
    private static readonly (Vector3 Centre, Vector3 Radii) SporeSacShape = (new Vector3(0, 0.36f, -0.38f), new Vector3(0.3f, 0.27f, 0.41f));

    private static UnitBuild SporeSkitterer(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var rig = new InsectRig(Skitterer);
        var u = new UnitBuild(rig, UnitFaction.Ossuary).Scaled(tier.Size());
        SkittererStyles(u);
        var head = new CrawlerHead { Width = 0.22f, Height = 0.15f, Mandible = 0.46f, Gape = 20f, Roll = 90f };
        (Vector3 eye, Vector3 look) = head.Eye(rig);
        Vector3 sac = SporeSacShape.Radii * (elite ? 1.15f : 1f);
        u.With(
            new SegmentedCarapace { From = -0.9f, To = 0.52f, Base = 0.22f, Arch = 0.28f, Width = 0.54f },
            new SporeSac { Centre = SporeSacShape.Centre, Radii = sac, Cup = 0.5f, Membrane = MaterialSlot.Armor },
            new JointedLegs { Femur = 0.05f, Tibia = 0.036f },
            head,
            Faces.Skitterer(eye, look));
        AttachCarapaceDetail(u, elite);
        if (elite) u.With(new ArchRibs { Centre = SporeSacShape.Centre, Radii = sac, Thickness = 0.026f });
        if (tier == Tier.Champion) SkittererCrown(u, head with { Mandible = 0.28f }, Faces.Skitterer(eye, look));
        return u;
    }

    /// <summary>
    /// Adds symmetrical segmented chitin bands and paired flank bone studs across the carapace on every tier so the
    /// trilobite shell reads with crisp armored texture instead of a flat slab.
    /// </summary>
    private static void AttachCarapaceDetail(UnitBuild u, bool elite)
    {
        (string Bone, float Z, float Swell)[] ribs =
        [
            ("chest", 0.36f, 0.96f),
            ("chest", 0.14f, 0.92f),
            ("body", -0.08f, 0.87f),
            ("abdomen", -0.74f, 0.72f),
        ];
        foreach (var (bone, z, swell) in ribs)
        {
            float w = (0.54f * swell) + 0.012f;
            float a = (0.28f * (0.6f + (0.4f * swell))) + 0.012f;
            Vector3[] arc = [.. Enumerable.Range(0, 11).Select(i =>
            {
                float ang = MathF.PI * i / 10f;
                return new Vector3(w * MathF.Cos(ang), 0.22f + (a * MathF.Sin(ang)), z);
            })];
            u.Rigid(bone, Tube(MaterialSlot.Hide, arc, 0.024f, 6), Id);
        }
        (string Bone, float Z, float X)[] studs =
        [
            ("chest", 0.28f, 0.49f),
            ("body", 0.04f, 0.46f),
            ("body", -0.20f, 0.42f),
            ("abdomen", -0.52f, 0.38f),
        ];
        foreach (var (bone, z, x) in studs)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                u.Rigid(bone, Ball(MaterialSlot.Bone, 0.036f, 0.028f, 0.048f, 8, 5),
                    At(side * x, 0.27f, z));
            }
        }
        if (elite)
        {
            u.Rigid("chest", Tube(MaterialSlot.Bone,
                [new(0f, 0.485f, 0.46f), new(0f, 0.505f, 0.26f), new(0f, 0.495f, 0.06f)],
                [0.026f, 0.030f, 0.024f], 6), Id);
        }
    }

    /// <summary>
    /// The crawler's two flat tones per material: a warm grey shell, a dark mauve head and neck, legs in one flat grey,
    /// and dimmed bone; and a sac glow kept to its bright tones, so its edge never shows a dark green stem.
    /// </summary>
    private static UnitBuild SkittererStyles(UnitBuild u) => u
        .Style(MaterialSlot.Armor, TwoTone.Of("#817567", 0.13f, 0.07f))
        .Style(MaterialSlot.Hide, TwoTone.Of("#524450", 0.10f, 0.04f))
        .Style(MaterialSlot.Gunmetal, TwoTone.Of("#58525f", 0.05f, 0.03f))
        .Style(MaterialSlot.Bone, TwoTone.Bone)
        .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#82d83a"), new RampStyle(Steps: 4, ShadowDrop: 0.08f, HighlightLift: 0.06f, HueShiftDegrees: 6f, ChromaScale: 1.3f)), 0f, 1f, true));

    /// <summary>
    /// Champion: a second, smaller head rearing on a thick neck from the front shield behind the first, nose down over it
    /// and armed like the first with shorter jaws, so the two heads step up in a line on the midplane: a slim neck reads as
    /// a goose, and a lower one sets the head on the sac's rim at board size.
    /// </summary>
    private static void SkittererCrown(UnitBuild u, CrawlerHead head, FaceSet face)
    {
        const float nod = 25f * MathF.PI / 180f;
        Vector3 neck = new(0, Skitterer.Height, Skitterer.Neck);
        Vector3 lift = new(0, 0.58f, -0.08f);
        Vector3 top = neck + lift;
        Vector3 root = new(0, 0.4f, 0.1f);
        var seat = new Seat("chest", Matrix4x4.Identity).Resized(neck, 0.9f, lift).Then(Matrix4x4.CreateRotationX(nod, top));
        Vector3[] stalk = [root, Vector3.Lerp(root, top, 0.5f) + new Vector3(0, 0.03f, -0.03f), top];
        u.Rigid("chest", Tube(MaterialSlot.Hide, stalk, [0.11f, 0.095f, 0.085f], 8), Id);
        u.With(head with { Seat = seat }, face with { Seat = seat });
    }
}
