using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Twin-Phase Archon (<c>boss_eclipse_archon</c>): Act 2 Boss built on humanoid <c>Ual</c> hovering above the
/// ground in a sweeping split robe trailing below hidden feet. Strictly symmetrical in silhouette and armor
/// geometry via <see cref="Symmetry.ChestFrame"/> and paired attachments, while split cleanly down the vertical
/// midline into Solar-gold (<see cref="MaterialSlot.Gold"/> / <see cref="MaterialSlot.Lava"/> /
/// <see cref="MaterialSlot.Plate"/>) on the left half (<c>.L</c>) and Umbral-violet
/// (<see cref="MaterialSlot.Armor"/> / <see cref="MaterialSlot.Energy"/> / <see cref="MaterialSlot.Cloth"/>) on
/// the right half (<c>.R</c>). Wears a faceless split gold/ivory mask with an <see cref="MaterialSlot.Abyss"/>
/// center seam, grips a blazing flame-edged sun blade in <c>hand.L</c> and cradles a pitch-black umbral moon orb
/// ringed in glowing violet in <c>hand.R</c>, backed by a giant matte-black <see cref="SplitCorona"/> eclipse disc
/// with a split solar-orange / umbral-violet spiky corona. Elite adds wider split shoulder wings and a richer
/// corona; Champion adds an outer concentric twin-phase crescent halo, swept archon mantle panels, and larger
/// sun blade and moon orb.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseArchon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleEclipseArchon(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head", "spine.001", "spine.002", "spine.003", "hips",
                    "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Gold, ["shoulder.L", "upper_arm.L", "forearm.L", .. Hands.Of("hand.L")])
            .Paint(MaterialSlot.Armor, ["shoulder.R", "upper_arm.R", "forearm.R", .. Hands.Of("hand.R")])
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(elite ? 1.08f : 0.96f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(2.2f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        u.Lifted(u.Lift + 0.18f);
        EclipseArchonPose(u);
        AttachArchonSplitBody(u, elite, champion);
        AttachArchonMask(u, elite);
        AttachArchonWeapons(u, elite, champion);
        u.With(new SplitCorona
        {
            Centre = new Vector3(0f, 1.72f, -0.28f),
            Radius = champion ? 0.42f : elite ? 0.39f : 0.35f,
            Long = champion ? 0.25f : elite ? 0.22f : 0.18f,
            Short = champion ? 0.16f : elite ? 0.14f : 0.11f,
            Richer = elite,
            OuterHalo = champion,
        });
        return u;
    }

    private static UnitBuild StyleEclipseArchon(UnitBuild u) => u
        .Glow(Rgb.FromHex("#d47aff"))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5e4a8e")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#eae4dc")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#d89020")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0c050")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3c3450")))
        .Style(MaterialSlot.Energy, Ember("#d47aff"))
        .Style(MaterialSlot.Lava, Ember("#ff7a1a"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Backdropped(Rgb.FromHex("#231236"));

    private static void EclipseArchonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            float yOff = side > 0f ? -0.06f : -0.16f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.42f, lift + yOff)
                + (ScreenPlane.Toward(u) * 0.20f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.38f, -1f));
            Hands.Curl(u, "hand" + arm, side > 0f ? 75f : 42f);
        }
        Limbs.Aim(u, "hand.R", ScreenPlane.Mirrored(u, -1f, 0.35f, 0.25f) + (ScreenPlane.Toward(u) * 0.85f));
        u.Tilt("hand.R", -48f, 0f, 0f);
    }

    private static void AttachArchonSplitBody(UnitBuild u, bool elite, bool champion)
    {
        u.With(new SplitRobe
        {
            Solar = MaterialSlot.Cloth,
            Umbral = MaterialSlot.Gold,
            SolarTrim = MaterialSlot.Armor,
            UmbralTrim = MaterialSlot.Trim,
            Sash = MaterialSlot.Abyss,
            Top = 1.05f,
            Armoured = false,
        });

        AttachArchonSleeves(u);

        // Full-depth bilateral cuirass and elite hip plates split cleanly down the vertical midline.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.28f, 0.025f);
        Vector2[] cuirassHalf = [V(0.004f, -0.20f), V(0.21f, -0.14f), V(0.24f, 0.16f), V(0.004f, 0.20f)];
        u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.28f, 0.024f, cuirassHalf), chest);
        u.Rigid("spine.003", Slab(MaterialSlot.Armor, 0.28f, 0.024f, cuirassHalf), Mirror * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.028f, 0.44f, 0.30f, 0.004f), chest);
        if (elite)
        {
            Matrix4x4 hip = Symmetry.ChestFrame(u, 0.78f, 0.02f, "hips");
            Vector2[] tasset = [V(0.08f, -0.18f), V(0.26f, -0.14f), V(0.22f, 0.18f), V(0.06f, 0.18f)];
            u.Rigid("hips", Slab(MaterialSlot.Trim, 0.26f, 0.018f, tasset), hip);
            u.Rigid("hips", Slab(MaterialSlot.Armor, 0.26f, 0.018f, tasset), Mirror * hip);
        }

        AttachArchonShoulderWings(u, elite, champion);
    }

    private static void AttachArchonSleeves(UnitBuild u)
    {
        foreach (float side in new[] { 1f, -1f })
        {
            string bone = side > 0f ? "forearm.L" : "forearm.R";
            MaterialSlot sleeve = side > 0f ? MaterialSlot.Plate : MaterialSlot.Cloth;
            MaterialSlot cuff = side > 0f ? MaterialSlot.Gold : MaterialSlot.Armor;
            u.Rigid(bone, Cyl(sleeve, 0.068f, 0.24f, 10).Moved(Rot(90f)),
                At(0f, 0.14f, 0f) * u.Rig.Place(bone, 0.5f, Vector3.Zero));
            u.Rigid(bone, Cyl(cuff, 0.076f, 0.055f, 10).Moved(Rot(90f)),
                At(0f, 0.24f, 0f) * u.Rig.Place(bone, 0.5f, Vector3.Zero));
        }
    }

    private static void AttachArchonShoulderWings(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shFrame = Symmetry.ChestFrame(u, 1.48f, -0.02f);
        float wScale = champion ? 1.32f : elite ? 1.18f : 0.92f;
        Vector2[] wing =
        [
            V(0.16f, -0.04f), V(0.36f * wScale, 0.06f), V(0.46f * wScale, 0.22f * wScale),
            V(0.28f * wScale, 0.16f * wScale), V(0.16f, 0.08f),
        ];
        u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.055f, 0.012f, wing), shFrame);
        u.Rigid("spine.003", Slab(MaterialSlot.Armor, 0.055f, 0.012f, wing), Mirror * shFrame);
        u.Rigid("spine.003", Dome(MaterialSlot.Plate, 0.14f, 0.11f, seg: 14, lip: 0.02f),
            Rot(0f, 0f, -18f) * At(0.24f, 0.015f, 0.015f) * shFrame);
        u.Rigid("spine.003", Dome(MaterialSlot.Cloth, 0.14f, 0.11f, seg: 14, lip: 0.02f),
            Rot(0f, 0f, -18f) * At(0.24f, 0.015f, 0.015f) * Mirror * shFrame);
        if (elite)
        {
            Vector2[] upperWing =
            [
                V(0.20f, 0.06f), V(0.44f * wScale, 0.18f * wScale), V(0.56f * wScale, 0.36f * wScale),
                V(0.32f * wScale, 0.24f * wScale),
            ];
            u.Rigid("spine.003", Slab(MaterialSlot.Lava, 0.036f, 0.008f, upperWing), At(0f, 0.02f, -0.03f) * shFrame);
            u.Rigid("spine.003", Slab(MaterialSlot.Energy, 0.036f, 0.008f, upperWing),
                At(0f, 0.02f, -0.03f) * Mirror * shFrame);
        }
        if (!champion) return;
        Vector2[] lowerMantle = [V(0.14f, 0.44f), V(0.38f, 0.42f), V(0.56f, -0.70f), V(0.18f, -0.78f)];
        Matrix4x4 hip = Symmetry.ChestFrame(u, 0.94f, -0.08f, "hips");
        u.Rigid("hips", Slab(MaterialSlot.Plate, 0.032f, 0.008f, lowerMantle), hip);
        u.Rigid("hips", Slab(MaterialSlot.Cloth, 0.032f, 0.008f, lowerMantle), Mirror * hip);
    }

    private static void AttachArchonMask(UnitBuild u, bool elite)
    {
        Vector2[] cowl = [V(0.122f, 1.54f), V(0.120f, 1.66f), V(0.112f, 1.76f), V(0.088f, 1.81f), V(0.005f, 1.825f)];
        u.Rigid("head", Shell(MaterialSlot.Abyss, cowl, 0.018f, 250f, new(1f, 1.08f), 270f, 18), Id);
        u.Rigid("head", Dome(MaterialSlot.Abyss, 0.112f, 0.062f, 360f, new(1f, 1.08f), 90f, 18), At(0f, 1.765f, 0f));

        Vector2[] maskHalf = [V(0.004f, 1.56f), V(0.084f, 1.60f), V(0.098f, 1.68f), V(0.092f, 1.76f), V(0.004f, 1.80f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.08f, 0.014f, maskHalf), At(0.004f, 0f, 0.058f));
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.08f, 0.014f, maskHalf), At(0.004f, 0f, 0.058f) * Mirror);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.018f, 0.24f, 0.095f, 0.002f), At(0f, 1.68f, 0.064f));

        if (!elite) return;
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Trim, 0.052f, 0.015f, 0.44f), At(0f, 1.835f, 0.09f));
    }

    private static void AttachArchonWeapons(UnitBuild u, bool elite, bool champion)
    {
        float swordLen = champion ? 1.12f : elite ? 0.96f : 0.84f;
        u.With(new FlameSword
        {
            Hand = "hand.L",
            Aim = Vector3.Normalize(ScreenPlane.Mirrored(u, 1f, 0.36f, 1f) + (ScreenPlane.Toward(u) * 0.12f)),
            Facing = ScreenPlane.Toward(u),
            Length = swordLen,
            Width = champion ? 0.058f : 0.048f,
            Quillons = elite ? 0.17f : 0.145f,
            Core = MaterialSlot.Plate,
            FlameEdge = MaterialSlot.Lava,
            Grip = MaterialSlot.Cloth,
            Fittings = MaterialSlot.Gold,
            Fuller = MaterialSlot.Trim,
            SweptGuard = elite,
        });

        float orbR = champion ? 0.145f : elite ? 0.122f : 0.105f;
        Matrix4x4 palm = u.Rig.Place("hand.R", 1.0f, new Vector3(0f, 0.02f, orbR * 0.72f));
        u.Rigid("hand.R", Ball(MaterialSlot.Abyss, orbR, 14), palm);
        var ring = Enumerable.Range(0, 25).Select(k =>
        {
            float a = MathF.Tau * k / 24f;
            float r = orbR * 1.28f;
            return new Vector3(r * MathF.Cos(a), r * MathF.Sin(a) * 0.68f, r * MathF.Sin(a) * 0.72f);
        }).ToArray();
        u.Rigid("hand.R", Tube(MaterialSlot.Energy, ring, champion ? 0.026f : 0.020f, 8), Rot(28f, 18f, 0f) * palm);
        if (elite)
        {
            var outerRing = ring.Select(p => p * 1.16f).ToArray();
            u.Rigid("hand.R", Tube(MaterialSlot.Armor, outerRing, 0.014f, 6), Rot(-18f, 0f, 32f) * palm);
        }
    }
}
