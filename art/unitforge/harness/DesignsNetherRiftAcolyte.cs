using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Rift Acolyte (<c>nether_rift_acolyte</c>): a levitating Act 5 Void Dimension eldritch hierophant on
/// <see cref="FloatRig"/>. Escalates cleanly from a Gothic obsidian-cowled void cultist with a giant slit-pupil
/// central eye and five sinuous tendrils (Standard), to a horned tri-ocular conduit with sweeping violet-lined
/// obsidian shoulder-wings and six tendrils (Elite), to an Abyssal Arch-Hierophant (Champion) with a cleanly split
/// Gothic cathedral hood, three unmistakable piercing eyes, grand sweeping violet-lined obsidian wing-petals,
/// seven graceful separated tendrils, and a blazing floating singularity star framed high above by twin curved horns.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherRiftAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float top = champion ? 2.04f : elite ? 1.90f : 1.76f;
        float crown = champion ? 2.52f : elite ? 2.26f : 2.06f;
        var magRamp = new RampStyle(3, 0.28f, 0.015f, 6f, 1.38f);
        var cyanRamp = new RampStyle(3, 0.24f, 0.02f, 5f, 1.30f);
        var violetRamp = new RampStyle(3, 0.24f, 0.02f, 6f, 1.32f);
        var u = new UnitBuild(new FloatRig(0.58f, top, crown), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#120c24", 0.09f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#22123d", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#422274", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7f54b8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8e0f8", 0.09f, 0.04f))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a838ff"), violetRamp), 0f, 1f, true))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#05020b")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e6187c"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#36eeff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#10061c"))
            .Scaled(0.98f * tier.Size());

        Matrix4x4 body = Rot(4f, -6f, 0f) * ViewerFrame.On(u, "body", new Vector3(0f, 1.24f, 0f));
        AttachAcolyteCathedralHood(u, body, elite, champion);
        AttachAcolyteVoidFace(u, body, elite, champion);
        AttachAcolyteWingedMantle(u, body, elite, champion);
        AttachAcolyteTendrils(u, body, elite, champion);
        AttachAcolyteCrown(u, body, elite, champion);
        return u;
    }

    private static void AttachAcolyteCathedralHood(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float g = champion ? 1.10f : elite ? 1.05f : 1f;
        Matrix4x4 hood = At(0f, 0.34f, -0.02f) * body;

        if (!champion)
        {
            // Tall, sleek Gothic obsidian cathedral cowl-hood with carved architectural ribs & arched brow-piping.
            Vector2[] cowl =
            [
                V(0.45f * g, -0.08f), V(0.41f * g, 0.12f), V(0.31f * g, 0.30f * g),
                V(0.15f * g, 0.46f * g), V(0.05f * g, 0.56f * g), V(0f, 0.60f * g),
            ];
            u.Rigid("body", Shape.Lathe(MaterialSlot.Gunmetal, cowl, 8, faceted: true), hood);
            u.Rigid("body", Dome(MaterialSlot.Abyss, 0.38f * g, 0.24f * g, 360f, null, 90f, 12),
                At(0f, -0.06f, 0.02f) * hood);

            // Central vertical Gothic cathedral keel-rib breaking up the dark cowl front.
            Vector3[] centerKeel =
            [
                new(0f, -0.07f, 0.44f * g), new(0f, 0.12f, 0.40f * g),
                new(0f, 0.30f * g, 0.30f * g), new(0f, 0.47f * g, 0.14f * g), new(0f, 0.58f * g, 0.04f * g),
            ];
            u.Rigid("body", Tube(MaterialSlot.Armor, centerKeel, [0.044f, 0.040f, 0.034f, 0.026f, 0.016f], 6), hood);
            u.Rigid("body", Tube(MaterialSlot.Plate, centerKeel, [0.020f, 0.018f, 0.016f, 0.014f, 0.010f], 5)
                .Moved(At(0f, 0f, 0.028f)), hood);

            // Symmetrical Gothic brow-fold, arched brow-piping, and carved lateral cathedral fluting-ribs.
            Vector2[] browFold = [V(0.05f, 0.56f * g), V(0.34f * g, 0.22f * g), V(0.47f * g, -0.10f), V(0.38f * g, -0.12f)];
            Vector3[] sideRib = new Curve(
                new(0.04f, 0.54f * g, 0.08f), new(0.18f * g, 0.36f * g, 0.28f * g),
                new(0.28f * g, 0.14f, 0.34f * g), new(0.26f * g, -0.07f, 0.38f * g)).Path(7);
            Vector3[] browArch = new Curve(
                new(0.00f, -0.03f, 0.45f * g), new(0.16f * g, -0.06f, 0.43f * g),
                new(0.32f * g, -0.09f, 0.32f * g), new(0.44f * g, -0.10f, 0.14f * g)).Path(7);
            Symmetry.Pair(u, "body", [
                Slab(MaterialSlot.Armor, 0.084f, 0.012f, browFold).Moved(At(0f, 0f, 0.09f)),
                Tube(MaterialSlot.Armor, sideRib, [0.016f, 0.022f, 0.026f, 0.028f, 0.026f, 0.024f, 0.022f], 5),
                Tube(MaterialSlot.Plate, browArch, [0.022f, 0.022f, 0.020f, 0.020f, 0.018f, 0.018f, 0.016f], 5),
            ], Id, hood);

            if (elite)
            {
                // Subtle violet Gothic piping recessed along the lateral cowl ribs on Elite.
                Symmetry.Pair(u, "body", [
                    Tube(MaterialSlot.Plate, sideRib, [0.010f, 0.013f, 0.015f, 0.016f, 0.015f, 0.014f, 0.012f], 5)
                        .Moved(At(0f, 0f, 0.016f)),
                ], Id, hood);
            }
            return;
        }

        // Champion: Tall sculpted dark-obsidian cathedral hood SPLIT CLEANLY along the crown into twin Gothic spires.
        Vector2[] splitSpire =
        [
            V(0.12f, -0.10f), V(0.44f, -0.12f), V(0.56f, 0.16f),
            V(0.48f, 0.52f), V(0.32f, 0.72f), V(0.24f, 0.42f), V(0.24f, 0.10f),
        ];
        Vector2[] innerRim =
        [
            V(0.21f, 0.04f), V(0.29f, 0.14f), V(0.29f, 0.42f), V(0.33f, 0.64f), V(0.38f, 0.40f), V(0.35f, 0.10f),
        ];
        Vector3[] outerTrimRib = new Curve(
            new(0.42f, -0.10f, 0.08f), new(0.54f, 0.16f, 0.08f),
            new(0.46f, 0.48f, 0.07f), new(0.32f, 0.70f, 0.06f)).Path(7);
        Vector3[] innerArchTrim = new Curve(
            new(0.00f, 0.12f, 0.06f), new(0.16f, 0.18f, 0.07f),
            new(0.30f, 0.12f, 0.06f), new(0.38f, -0.08f, 0.04f)).Path(6);
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Gunmetal, 0.17f, 0.014f, splitSpire).Moved(Rot(0f, -10f, -10f)),
            Slab(MaterialSlot.Armor, 0.14f, 0.010f,
                V(0.38f, -0.08f), V(0.54f, 0.16f), V(0.46f, 0.48f), V(0.40f, 0.40f), V(0.44f, 0.16f))
                .Moved(Rot(0f, -10f, -10f) * At(0f, 0f, 0.04f)),
            Tube(MaterialSlot.Plate, outerTrimRib, [0.022f, 0.024f, 0.024f, 0.022f, 0.020f, 0.018f, 0.012f], 5)
                .Moved(Rot(0f, -10f, -10f)),
            Slab(MaterialSlot.Trim, 0.08f, 0.005f, innerRim).Moved(Rot(0f, -10f, -10f) * At(-0.01f, 0f, 0.06f)),
            Tube(MaterialSlot.Plate, innerArchTrim, [0.018f, 0.020f, 0.020f, 0.018f, 0.016f, 0.014f], 5),
        ], Id, hood);

        // Deep pitch-black Abyss void interior with a crisp recessed Gothic arch beneath the split crown.
        u.Rigid("body", Slab(MaterialSlot.Abyss, 0.16f, 0.012f,
            V(-0.36f, -0.16f), V(0.36f, -0.16f), V(0.38f, 0.10f), V(0.18f, 0.18f),
            V(0f, 0.14f), V(-0.18f, 0.18f), V(-0.38f, 0.10f)), At(0f, -0.02f, -0.06f) * hood);
    }

    private static void AttachAcolyteVoidFace(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.06f : 1f;
        Matrix4x4 core = At(0f, -0.04f, 0.04f) * body;

        // Clean pitch-black dimensional tear void beneath the hood.
        float tearH = champion ? 0.48f : elite ? 0.40f : 0.32f;
        Vector2[] tearVoid =
        [
            V(0f, tearH), V(0.20f * g, tearH * 0.42f), V(0.26f * g, 0.04f),
            V(0.18f * g, -tearH * 0.52f), V(0f, -tearH), V(-0.18f * g, -tearH * 0.52f),
            V(-0.26f * g, 0.04f), V(-0.20f * g, tearH * 0.42f),
        ];
        u.Rigid("body", Slab(MaterialSlot.Abyss, 0.20f, 0.010f, tearVoid), At(0f, 0f, -0.02f) * core);

        // ONE huge hypnotic hooded slit-pupil dominant central eye peering menacingly from the dark void interior.
        float eyeR = champion ? 0.195f : elite ? 0.176f : 0.164f;
        AttachWatcherEye(u, core, new Vector3(0f, 0.05f, 0.10f), eyeR, MaterialSlot.Energy, MaterialSlot.Crystal, hooded: true);

        // Sleek, tapered pale-bone cheek-arcs gracefully framing the void face with subtle dark-violet under-trim.
        Vector3[] cheekArc = new Curve(
            new(0.32f * g, 0.23f, 0.07f), new(0.34f * g, 0.02f, 0.13f),
            new(0.23f * g, -0.18f, 0.10f), new(0.06f, -0.35f * g, 0.04f)).Path(7);
        Symmetry.Pair(u, "body", [
            Tube(MaterialSlot.Armor, cheekArc, [0.028f, 0.036f, 0.036f, 0.034f, 0.030f, 0.024f, 0.014f], 6)
                .Moved(At(0.012f, 0f, -0.018f)),
            Tube(MaterialSlot.Bone, cheekArc, [0.016f, 0.028f, 0.030f, 0.028f, 0.024f, 0.018f, 0.010f], 6),
        ], Id, core);

        // Disciplined tri-ocular escalation (Elite & Champion): 2 clean hooded watcher eyes in the shoulder-mantles (3 eyes total).
        if (!elite) return;
        float sideX = champion ? 0.49f : 0.45f;
        float sideR = champion ? 0.084f : 0.074f;
        AttachWatcherEye(u, core, new Vector3(sideX, 0.12f, 0.10f), sideR, MaterialSlot.Crystal, MaterialSlot.Energy, hooded: false);
        AttachWatcherEye(u, core, new Vector3(-sideX, 0.12f, 0.10f), sideR, MaterialSlot.Crystal, MaterialSlot.Energy, hooded: false);
    }

    private static void AttachWatcherEye(
        UnitBuild u, Matrix4x4 frame, Vector3 pos, float r, MaterialSlot outerGlow, MaterialSlot irisGlow, bool hooded)
    {
        Matrix4x4 at = At(pos) * frame;
        // Deep Abyss socket + layered concentric iris glow (rich 3-tone + catchlight on the dominant central eye).
        u.Rigid("body", Ball(MaterialSlot.Abyss, r * 1.26f, r * 1.10f, r * 0.72f, 10, 6), At(0f, 0f, -r * 0.22f) * at);
        u.Rigid("body", Ball(outerGlow, r, r * 0.88f, r * 0.74f, 12, 7), at);
        if (hooded)
        {
            u.Rigid("body", Ball(MaterialSlot.Trim, r * 0.78f, r * 0.74f, r * 0.66f, 10, 6), At(0f, 0f, r * 0.24f) * at);
        }
        u.Rigid("body", Ball(irisGlow, r * (hooded ? 0.60f : 0.64f), r * 0.62f, r * 0.58f, 10, 6), At(0f, 0f, r * 0.42f) * at);

        // Razor-sharp dark vertical slit pupil (+ crisp white specular catchlight on the dominant eye).
        Vector2[] slit = [V(0f, r * 0.66f), V(r * (hooded ? 0.15f : 0.18f), 0f), V(0f, -r * 0.66f), V(-r * (hooded ? 0.15f : 0.18f), 0f)];
        u.Rigid("body", Slab(MaterialSlot.Abyss, r * 0.30f, 0.003f, slit), At(0f, 0f, r * 0.94f) * at);
        if (hooded)
        {
            u.Rigid("body", Ball(MaterialSlot.Bone, r * 0.135f, 6), At(-r * 0.24f, r * 0.24f, r * 0.96f) * at);
        }

        // Sculpted dark hooded eyelids curving tightly into a menacing almond glare.
        Vector3[] upperLid = new Curve(
            new(-r * 1.18f, r * 0.04f, r * 0.14f), new(-r * 0.46f, r * (hooded ? 0.78f : 0.92f), r * 0.64f),
            new(r * 0.46f, r * (hooded ? 0.78f : 0.92f), r * 0.64f), new(r * 1.18f, r * 0.04f, r * 0.14f)).Path(7);
        float lidR = r * (hooded ? 0.24f : 0.22f);
        u.Rigid("body", Tube(MaterialSlot.Gunmetal, upperLid,
            [lidR * 0.55f, lidR * 0.85f, lidR, lidR * 1.05f, lidR, lidR * 0.85f, lidR * 0.55f], 6), at);
        if (!hooded) return;

        // Dominant eye gets a sculpted upper violet brow-rim + dark lower eyelid fold.
        u.Rigid("body", Tube(MaterialSlot.Plate, upperLid,
            [lidR * 0.30f, lidR * 0.48f, lidR * 0.54f, lidR * 0.56f, lidR * 0.54f, lidR * 0.48f, lidR * 0.30f], 5)
            .Moved(At(0f, r * 0.10f, r * 0.10f)), at);
        Vector3[] lowerLid = new Curve(
            new(-r * 1.14f, -r * 0.04f, r * 0.12f), new(-r * 0.44f, -r * 0.86f, r * 0.54f),
            new(r * 0.44f, -r * 0.86f, r * 0.54f), new(r * 1.14f, -r * 0.04f, r * 0.12f)).Path(7);
        u.Rigid("body", Tube(MaterialSlot.Armor, lowerLid,
            [lidR * 0.45f, lidR * 0.72f, lidR * 0.82f, lidR * 0.86f, lidR * 0.82f, lidR * 0.72f, lidR * 0.45f], 6), at);
    }

    private static void AttachAcolyteWingedMantle(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        // Standard: sleek tapered dark-obsidian shoulder mantle with crisp Gothic rim piping (clean silhouette).
        Vector2[] shoulderDrape = [V(0.28f, 0.24f), V(0.54f, 0.12f), V(0.46f, -0.16f), V(0.26f, -0.08f)];
        Vector3[] mantlePiping = [new(0.30f, 0.23f, 0.06f), new(0.53f, 0.12f, 0.06f), new(0.46f, -0.14f, 0.05f)];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Hide, 0.11f, 0.012f, shoulderDrape),
            Slab(MaterialSlot.Armor, 0.12f, 0.008f,
                V(0.36f, 0.20f), V(0.52f, 0.10f), V(0.44f, -0.10f), V(0.34f, -0.02f)),
            Tube(MaterialSlot.Plate, mantlePiping, [0.018f, 0.020f, 0.014f], 5),
        ], Id, body);

        if (!elite) return;

        // Elite & Champion: TWO sculpted Gothic stained-glass void-wings with sharp sweeping wingtips and
        // crisp dark-obsidian structural rib-veins dividing the glowing violet membrane!
        Vector2[] wingOuter = champion
            ? [
                V(0.38f, 0.26f), V(0.76f, 0.56f), V(1.18f, 0.72f),
                V(1.06f, 0.26f), V(0.84f, -0.14f), V(0.44f, -0.06f),
            ]
            : [
                V(0.36f, 0.24f), V(0.68f, 0.42f), V(0.96f, 0.49f),
                V(0.84f, 0.12f), V(0.66f, -0.13f), V(0.40f, -0.02f),
            ];
        Vector2[] wingLining = champion
            ? [
                V(0.52f, 0.24f), V(0.82f, 0.48f), V(1.06f, 0.59f),
                V(0.96f, 0.24f), V(0.76f, -0.04f), V(0.54f, 0.06f),
            ]
            : [
                V(0.50f, 0.22f), V(0.72f, 0.34f), V(0.87f, 0.39f),
                V(0.76f, 0.12f), V(0.62f, -0.03f), V(0.52f, 0.06f),
            ];

        // Curved dark-obsidian structural stained-glass ribs fanning cleanly across the glowing violet membrane.
        Vector3[] leadArch = champion
            ? new Curve(new(0.40f, 0.26f, 0.02f), new(0.74f, 0.54f, 0.01f), new(0.96f, 0.64f, 0f), new(1.18f, 0.72f, -0.02f)).Path(7)
            : new Curve(new(0.38f, 0.24f, 0.02f), new(0.66f, 0.41f, 0.01f), new(0.82f, 0.46f, 0f), new(0.96f, 0.49f, -0.02f)).Path(7);
        Vector3[] midVein = champion
            ? new Curve(new(0.46f, 0.18f, 0.02f), new(0.74f, 0.32f, 0.02f), new(0.92f, 0.36f, 0.01f), new(1.06f, 0.28f, 0f)).Path(6)
            : new Curve(new(0.44f, 0.16f, 0.02f), new(0.64f, 0.24f, 0.02f), new(0.76f, 0.22f, 0.01f), new(0.84f, 0.14f, 0f)).Path(6);
        Vector3[] lowVein = champion
            ? new Curve(new(0.46f, 0.10f, 0.02f), new(0.68f, 0.12f, 0.02f), new(0.80f, 0.02f, 0.01f), new(0.86f, -0.10f, 0f)).Path(6)
            : new Curve(new(0.44f, 0.08f, 0.02f), new(0.58f, 0.08f, 0.02f), new(0.66f, 0.00f, 0.01f), new(0.68f, -0.10f, 0f)).Path(6);

        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Gunmetal, 0.086f, 0.012f, wingOuter).Moved(At(0f, 0f, -0.06f)),
            Slab(MaterialSlot.Trim, 0.096f, 0.006f, wingLining).Moved(At(0f, 0f, -0.04f)),
            Tube(MaterialSlot.Plate, leadArch, [0.026f, 0.025f, 0.023f, 0.021f, 0.018f, 0.015f, 0.011f], 5),
            Tube(MaterialSlot.Gunmetal, midVein, [0.032f, 0.030f, 0.028f, 0.025f, 0.022f, 0.019f], 6),
            Tube(MaterialSlot.Gunmetal, lowVein, [0.028f, 0.026f, 0.024f, 0.022f, 0.020f, 0.018f], 6),
        ], Id, body);

        if (!champion) return;

        // Sculpted obsidian Gothic shoulder-plate ridge anchoring each grand wing cleanly into the mantle.
        Vector2[] wingRib = [V(0.40f, 0.26f), V(0.78f, 0.54f), V(1.12f, 0.68f), V(0.98f, 0.52f), V(0.46f, 0.18f)];
        Symmetry.Pair(u, "body", [
            Slab(MaterialSlot.Armor, 0.104f, 0.010f, wingRib).Moved(At(0f, 0f, -0.03f)),
        ], Id, body);
    }

    private static void AttachAcolyteTendrils(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float reach = champion ? 1.10f : elite ? 1.03f : 0.97f;
        float g = champion ? 1.10f : elite ? 1.05f : 1f;

        // 5 clean sinuous downward tendrils (Standard base) — smooth organic S-curves, wide gaps, ZERO barnacles.
        AttachOneTendril(u, body, new Curve(
            new(-0.34f, -0.06f, 0.02f), new(-0.58f, -0.36f, 0.06f),
            new(-0.40f, -0.70f * reach, 0.04f), new(-0.56f, -0.98f * reach, 0.02f)).Path(10),
            0.056f * g, MaterialSlot.Hide, MaterialSlot.Crystal);
        AttachOneTendril(u, body, new Curve(
            new(-0.18f, -0.22f, 0.04f), new(-0.36f, -0.50f, 0.06f),
            new(-0.12f, -0.80f * reach, 0.04f), new(-0.27f, -1.04f * reach, 0.02f)).Path(10),
            0.052f * g, MaterialSlot.Gunmetal, MaterialSlot.Energy);
        AttachOneTendril(u, body, new Curve(
            new(0.00f, -0.30f, 0.02f), new(0.16f, -0.55f, 0.05f),
            new(-0.10f, -0.82f * reach, 0.04f), new(0.06f, -1.06f * reach, 0.02f)).Path(10),
            0.054f * g, MaterialSlot.Hide, MaterialSlot.Crystal);
        AttachOneTendril(u, body, new Curve(
            new(0.18f, -0.22f, 0.04f), new(0.38f, -0.50f, 0.06f),
            new(0.16f, -0.80f * reach, 0.04f), new(0.31f, -1.04f * reach, 0.02f)).Path(10),
            0.052f * g, MaterialSlot.Gunmetal, MaterialSlot.Energy);
        AttachOneTendril(u, body, new Curve(
            new(0.34f, -0.06f, 0.02f), new(0.60f, -0.36f, 0.06f),
            new(0.44f, -0.70f * reach, 0.04f), new(0.60f, -0.98f * reach, 0.02f)).Path(10),
            0.056f * g, MaterialSlot.Hide, MaterialSlot.Energy);

        if (!elite) return;

        // 6th graceful outer flanking tendril on Elite (clean wide gap from inner tendrils).
        AttachOneTendril(u, body, new Curve(
            new(-0.46f, -0.02f, -0.02f), new(-0.80f, -0.32f, 0.02f),
            new(-0.66f, -0.66f * reach, 0.04f), new(-0.84f, -0.90f * reach, 0.04f)).Path(10),
            0.054f * g, MaterialSlot.Armor, MaterialSlot.Crystal);

        if (!champion) return;

        // 7th symmetrical sweeping outer tendril on Champion (flows cleanly downward-outward, never curling into wings).
        AttachOneTendril(u, body, new Curve(
            new(0.46f, -0.02f, -0.02f), new(0.82f, -0.32f, 0.02f),
            new(0.68f, -0.66f * reach, 0.04f), new(0.86f, -0.90f * reach, 0.04f)).Path(10),
            0.054f * g, MaterialSlot.Armor, MaterialSlot.Crystal);
    }

    private static void AttachOneTendril(
        UnitBuild u, Matrix4x4 body, Vector3[] path, float baseR, MaterialSlot skin, MaterialSlot glow)
    {
        float[] rad = Enumerable.Range(0, path.Length)
            .Select(k => float.Lerp(baseR, 0.017f, k / (float)(path.Length - 1))).ToArray();
        u.Rigid("body", Tube(skin, path, rad, 7), body);
        // Sleek tapered crystalline teardrop tip aligned smoothly along the tendril's tangent (no blunt beads).
        Vector3 tipDir = Vector3.Normalize(path[^1] - path[^2]);
        Matrix4x4 tipFrame = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, tipDir)) * At(path[^1]) * body;
        u.Rigid("body", Ball(glow, 0.024f, 6), At(path[^1]) * body);
        u.Rigid("body", Spike(glow, 0.024f, 0.092f, 6), tipFrame);
    }

    private static void AttachAcolyteCrown(UnitBuild u, Matrix4x4 body, bool elite, bool champion)
    {
        float g = champion ? 1.10f : elite ? 1.05f : 1f;
        Matrix4x4 apex = At(0f, 0.90f * g, 0f) * body;

        if (!champion)
        {
            float spireH = elite ? 0.42f : 0.34f;
            u.Rigid("crown", Spike(MaterialSlot.Gunmetal, 0.082f * g, spireH, 6), apex);
            u.Rigid("crown", Tube(MaterialSlot.Plate, [new(0f, 0f, 0.058f * g), new(0f, spireH * 0.92f, 0.01f)],
                [0.018f, 0.008f], 5), apex);
            u.Rigid("crown", Spike(MaterialSlot.Energy, 0.036f * g, elite ? 0.32f : 0.24f, 5),
                At(0f, 0.04f, 0.046f) * apex);
            if (!elite) return;

            // Twin sleek curved pale-bone eldritch horns anchored in dark collars and tapering to clean razor points.
            Vector3[] crownHorn = new Curve(
                new(0.14f, -0.04f, 0f), new(0.36f, 0.14f, 0f),
                new(0.42f, 0.38f, 0.02f), new(0.25f, 0.58f, 0.04f)).Path(7);
            Symmetry.Pair(u, "crown", [
                Ball(MaterialSlot.Armor, 0.046f, 7).Moved(At(crownHorn[0])),
                Tube(MaterialSlot.Bone, crownHorn, [0.038f, 0.034f, 0.029f, 0.024f, 0.019f, 0.014f, 0.009f], 6),
            ], Id, apex);
            return;
        }

        // Champion: ONE razor-crisp geometric cosmic singularity star floating HIGH ABOVE the split hood in clean dark space.
        Matrix4x4 star = At(0f, 1.12f, 0.04f) * body;
        u.Rigid("crown", Ball(MaterialSlot.Energy, 0.125f, 12), star);
        u.Rigid("crown", Slab(MaterialSlot.Crystal, 0.040f, 0.004f,
            V(0f, 0.36f), V(0.048f, 0.048f), V(0.34f, 0f), V(0.048f, -0.048f),
            V(0f, -0.30f), V(-0.048f, -0.048f), V(-0.34f, 0f), V(-0.048f, 0.048f)), At(0f, 0f, 0.05f) * star);
        u.Rigid("crown", Slab(MaterialSlot.Energy, 0.034f, 0.004f,
            V(0f, 0.23f), V(0.040f, 0.040f), V(0.23f, 0f), V(0.040f, -0.040f),
            V(0f, -0.23f), V(-0.040f, -0.040f), V(-0.23f, 0f), V(-0.040f, 0.040f))
            .Moved(Rot(0f, 0f, 45f)), At(0f, 0f, 0.03f) * star);
        // Crisp glowing violet inner halo ring framing a blazing cyan-and-white singularity core for sharp geometric contrast.
        u.Rigid("crown", Torus.Of(MaterialSlot.Trim, 0.102f, 0.018f, 20, 6).Moved(Rot(90f)),
            At(0f, 0f, 0.072f) * star);
        u.Rigid("crown", Ball(MaterialSlot.Crystal, 0.076f, 10), At(0f, 0f, 0.068f) * star);
        u.Rigid("crown", Ball(MaterialSlot.Bone, 0.038f, 8), At(0f, 0f, 0.105f) * star);

        // Twin tall graceful curved pale-bone horns anchored in sculpted collars, framing the singularity star.
        Vector3[] archHorn = new Curve(
            new(0.40f, -0.34f, 0f), new(0.65f, -0.08f, 0f),
            new(0.65f, 0.20f, 0.02f), new(0.40f, 0.40f, 0.04f)).Path(7);
        Symmetry.Pair(u, "crown", [
            Ball(MaterialSlot.Armor, 0.052f, 7).Moved(At(archHorn[0])),
            Tube(MaterialSlot.Bone, archHorn, [0.044f, 0.038f, 0.032f, 0.026f, 0.020f, 0.015f, 0.009f], 6),
        ], Id, star);
    }
}
