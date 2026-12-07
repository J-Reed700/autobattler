using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Celestial Seraph (<c>eclipse_celestial_seraph</c>): an Eclipse Heroic Mythic-Contender majestic winged
/// arch-seraph with dual solar-gold and lunar-violet feathered wings, an eclipsed sun halo corona framing a unified
/// gilded seraph war-helm with radiant violet eyes, royal violet-and-gold armored vestments, a cradled lunar orb in
/// the left palm, and a towering escalating celestial polearm in the right hand. Standard wields a radiant crescent
/// glaive-staff with twin astral wings; Elite broadens the seraph with armored vestments, gilded collar and shoulder
/// wings, multi-layered dual wings, and a gleaming sun-moon war-halberd; Champion unfolds majestic four-winged
/// Celestial Arch-Seraph wings, adds a grand outer eclipse corona halo and astral diadem, drapes a sweeping royal
/// cloak, and raises a towering Celestial Eclipse Great-Scythe with a blazing violet-and-gold twin-crescent
/// singularity blade.
/// </summary>
public static partial class Designs
{
    private static float[] SeraphUpperAngles => [24f, 43f, 62f, 81f, 100f];

    private static float[] SeraphUpperLengths => [0.82f, 0.74f, 0.64f, 0.52f, 0.40f];

    private static float[] SeraphLowerAngles => [116f, 134f, 152f];

    private static float[] SeraphLowerLengths => [0.56f, 0.46f, 0.36f];

    private static UnitBuild EclipseCelestialSeraph(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = SeraphPalette(new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L")])
            .Bones(king ? 1.16f : elite ? 1.14f : 1.10f, king ? 1.18f : elite ? 1.14f : 1.08f,
                "spine.001")
            .Bones(king ? 1.32f : elite ? 1.26f : 1.18f, king ? 1.18f : elite ? 1.14f : 1.08f,
                "spine.002", "spine.003")
            .Bones(king ? 1.14f : elite ? 1.10f : 1.06f, king ? 1.28f : elite ? 1.22f : 1.14f,
                "shoulder.L", "shoulder.R")
            .Bones(king ? 1.26f : elite ? 1.20f : 1.12f, king ? 1.28f : elite ? 1.24f : 1.20f,
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.24f : elite ? 1.18f : 1.12f, king ? 1.24f : elite ? 1.18f : 1.12f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, "hand.L", "hand.R")
            .Bones(1.22f, 1.16f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.30f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        SeraphPose(u);
        SeraphBodyAndCorona(u, elite, king);
        SeraphWingsAndWeapon(u, tier, elite, king);
        return u;
    }

    private static UnitBuild SeraphPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#5a4498", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#f2e4c2", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#f6c64c", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#ecb840", 0.16f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#281446")))
        .Style(MaterialSlot.Gunmetal, Dulled("#38304e", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Style(MaterialSlot.Energy, Capped("#de82ff"))
        .Style(MaterialSlot.Lava, Ember("#ff9628"))
        .Glow(Rgb.FromHex("#de82ff"))
        .Backdropped(Rgb.FromHex("#221136"));

    private static void SeraphPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.72f, -0.66f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.70f, -0.06f, 0.71f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.76f, -0.62f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.80f, -0.04f, 0.60f));
        Hands.Curl(u, "hand.L", 58f);
    }

    private static void SeraphBodyAndCorona(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Gold, Trim = MaterialSlot.Plate, Hem = MaterialSlot.Armor,
                Dome = king ? 0.54f : 1f, Flare = king ? 0.08f : elite ? 0.04f : 0f,
                Brow = king ? 0.012f : elite ? 0.008f : 0.005f,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
                Visor = 0.032f, VisorSweep = 100f, Tee = false, Ridge = !king,
            },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#de82ff", "#f6e8ff"),
            new SplitRobe { Top = 1.04f, Armoured = false },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.14f : elite ? 1.10f : 1.04f, BoldCollar = elite,
                Plackart = king ? MaterialSlot.Gold : elite ? MaterialSlot.Plate : null,
                PlackartTrim = elite,
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                Size = king ? 1.20f : elite ? 1.12f : 1.04f,
                Banded = elite, Couter = elite ? MaterialSlot.Gold : null, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = elite,
                Girth = king ? 1.15f : elite ? 1.10f : 1.06f,
                Sabatons = king ? 1.26f : elite ? 1.18f : 1.10f,
            },
            new PalmOrb { Hand = "hand.L", Material = MaterialSlot.Energy, Radius = king ? 0.082f : elite ? 0.068f : 0.054f });
        SeraphEclipseHalo(u, elite, king);
        SeraphVestments(u, elite, king);
    }

    private static void SeraphEclipseHalo(UnitBuild u, bool elite, bool king)
    {
        // Thick, solid-outlined twin-phase Solar-Lunar Eclipse Corona Halo behind the head.
        Matrix4x4 frame = Symmetry.ChestFrame(u, 1.80f, -0.24f, "spine.003");
        float r = king ? 0.30f : elite ? 0.25f : 0.20f;
        float rayLen = king ? 0.145f : elite ? 0.12f : 0.09f;
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Gold, r, 0.034f, 28, 10).Moved(Rot(90f)), frame);
        int halfRays = king ? 4 : elite ? 4 : 3;
        for (int k = 0; k < halfRays; k++)
        {
            float a = (-0.20f * MathF.PI) + (0.64f * MathF.PI * (k + 0.5f) / halfRays);
            float cx = MathF.Cos(a), sy = MathF.Sin(a);
            float len = k % 2 == 0 ? rayLen : rayLen * 0.74f;
            Shape solar = Slab(MaterialSlot.Gold, 0.036f, 0.006f, V(-0.052f, 0f), V(0.052f, 0f), V(0f, len));
            Shape lunar = Slab(MaterialSlot.Plate, 0.036f, 0.006f, V(-0.052f, 0f), V(0.052f, 0f), V(0f, len));
            u.Rigid("spine.003", solar.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(r * cx, r * sy, 0f)), frame);
            u.Rigid("spine.003", lunar.Moved(Matrix4x4.CreateRotationZ((MathF.PI / 2f) - a) * At(-r * cx, r * sy, 0f)), frame);
        }
        if (!king) return;
        float rOut = r + rayLen + 0.045f;
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Trim, rOut, 0.036f, 32, 10).Moved(Rot(90f)), At(0f, 0f, -0.02f) * frame);
    }

    private static void SeraphVestments(UnitBuild u, bool elite, bool king)
    {
        // Escalating sculpted golden solar-lunar chest star medallion centered directly under the visor centerline.
        Matrix4x4 chest = CenteredSeraphChestFrame(u, 1.36f, king ? 0.244f : elite ? 0.232f : 0.218f);
        float cr = king ? 0.130f : elite ? 0.112f : 0.096f;
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.042f, 0.007f, Polygons.Regular(8, cr)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.050f, 0.004f, Polygons.Regular(8, cr * 0.76f)), chest);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Energy, cr * 0.88f, 0.058f, 0.36f), chest);
        u.With(new PlatePauldrons
        {
            Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
            Lames = king ? 3 : elite ? 2 : 1,
            Size = king ? 1.18f : elite ? 1.08f : 0.96f,
            Tip = 32f,
            Offset = king ? new Vector3(0.044f, 0.022f, -0.008f) : elite ? new Vector3(0.032f, 0.016f, -0.006f) : new Vector3(0.020f, 0.012f, -0.004f),
        });
        if (elite)
        {
            // Sweeping armored solar-gold and umbral-plate shoulder wing-crests.
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.56f, -0.05f, "spine.003");
            float cw = king ? 0.50f : 0.42f, ch = king ? 0.26f : 0.19f;
            Vector2[] fin = [V(0.21f, 0f), V(cw, ch * 0.66f), V(cw - 0.06f, ch), V(0.20f, 0.10f)];
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.042f, 0.007f, fin), sh);
            u.Rigid("spine.003", Slab(MaterialSlot.Plate, 0.042f, 0.007f, fin), Mirror * sh);
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                    Height = king ? 1.58f : 1.54f, Flare = king ? 1.16f : 1.10f, Width = king ? 1.14f : 1.08f, Sweep = 148f,
                },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                    Lames = king ? 3 : 2,
                    Width = king ? 1.00f : 0.94f,
                    Offset = king ? 0.016f : 0.012f,
                });
        }
        if (king)
        {
            u.With(
                new StarCrown
                {
                    Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.44f, new(0, 0.024f, 0)),
                    Tall = 0.155f, Gold = MaterialSlot.Trim,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                    Hem = 0.16f, Flare = 1.84f, Sweep = 195f, BackOffset = 0.05f,
                });
        }
    }

    private static Matrix4x4 CenteredSeraphChestFrame(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.712f, 0.134f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void SeraphWingsAndWeapon(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Straight, architectural metallic sword-pinion wings: solid Gold (+X solar) and solid Moon-Plate (-X lunar)
        // with clean geometric separation and zero thin overlapping glow clutter so every wing outline is razor-straight.
        Matrix4x4 wingFrame = Symmetry.ChestFrame(u, 1.44f, -0.20f, "spine.003");
        int upperCount = king ? 5 : elite ? 4 : 4;
        float scale = king ? 1.20f : elite ? 1.04f : 0.88f;
        float rootX = king ? 0.17f : elite ? 0.16f : 0.15f;
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.30f, 0.20f, 0.068f, 0.012f), wingFrame);
        foreach (float side in new[] { -1f, 1f })
        {
            MaterialSlot frameMat = side > 0f ? MaterialSlot.Gold : MaterialSlot.Armor;
            Vector2[] wingArm =
            [
                V(0f, -0.06f), V(side * (rootX + 0.18f), 0.04f), V(side * (rootX + 0.12f), 0.22f), V(0f, 0.10f),
            ];
            if (side < 0f) Array.Reverse(wingArm);
            u.Rigid("spine.003", Slab(frameMat, 0.056f, 0.010f, wingArm), At(0f, 0f, -0.01f) * wingFrame);
            SeraphFeatherFan(u, wingFrame, side, upperCount, scale, rootX, false);
            if (elite) SeraphFeatherFan(u, wingFrame, side, king ? 3 : 2, king ? 1.18f : 0.96f, rootX + 0.04f, true);
        }
        SeraphPolearm(u, tier);
    }

    private static void SeraphFeatherFan(
        UnitBuild u, Matrix4x4 frame, float side, int count, float scale, float rootX, bool lower)
    {
        // Pure solid metallic outer sword-feathers with strictly straight edges and thick Z depth for razor-sharp outlines.
        MaterialSlot outer = side > 0f ? MaterialSlot.Gold : MaterialSlot.Plate;
        float[] angles = lower ? SeraphLowerAngles : SeraphUpperAngles;
        float[] lengths = lower ? SeraphLowerLengths : SeraphUpperLengths;
        float yBase = lower ? -0.10f : 0.06f;
        for (int k = 0; k < count; k++)
        {
            float len = lengths[k] * scale;
            float wBase = (lower ? 0.046f : 0.054f) - (k * 0.003f);
            float wTip = (lower ? 0.056f : 0.068f) - (k * 0.004f);
            float zStep = (lower ? -0.052f : -0.020f) - (k * 0.012f);
            Matrix4x4 at = Rot(0f, 0f, -side * angles[k])
                * At(side * rootX, yBase - (k * 0.018f), zStep) * frame;
            Vector2[] blade =
            [
                V(-wBase, 0f), V(wBase, 0f), V(wTip, len * 0.76f), V(0f, len), V(-wTip, len * 0.76f),
            ];
            u.Rigid("spine.003", Slab(outer, 0.046f, 0.008f, blade), at);
        }
    }

    private static void SeraphPolearm(UnitBuild u, Tier tier)
    {
        Vector3 aim = tier == Tier.Champion ? new(-0.22f, 0.96f, 0.10f) : new(-0.18f, 0.97f, 0.10f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float above = tier == Tier.Champion ? 0.68f : tier == Tier.Elite ? 0.64f : 0.58f;
        float below = tier == Tier.Champion ? 0.64f : 0.60f;
        Vector3[] pts = [new(0, -below, 0), new(0, -0.07f, 0), new(0, -0.055f, 0), new(0, 0.055f, 0), new(0, 0.07f, 0), new(0, above, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, [0.024f, 0.024f, 0.016f, 0.016f, 0.026f, 0.028f], 8), fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.032f, 0.16f, 6).Moved(Rot(0, 0, 180)), At(0f, -below, 0) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.040f, 0.042f, 10), At(0f, 0.12f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.046f, 0.048f, 10), At(0f, above - 0.10f, 0f) * fist);
        Matrix4x4 head = At(0f, above, 0f) * fist;
        if (tier == Tier.Standard) SeraphCrescentStaff(u, head);
        else if (tier == Tier.Elite) SeraphSunMoonHalberd(u, head);
        else SeraphEclipseGreatScythe(u, head);
    }

    private static void SeraphCrescentStaff(UnitBuild u, Matrix4x4 head)
    {
        // T1: Radiant Crescent Glaive-Staff with glowing solar orb core.
        u.Rigid("hand.R", Ball(MaterialSlot.Lava, 0.072f, 12), head);
        Vector2[] crescent = [V(-0.02f, -0.14f), V(-0.20f, -0.20f), V(-0.26f, 0.02f), V(-0.18f, 0.24f), V(-0.02f, 0.14f), V(-0.12f, 0.02f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.024f, 0.006f, crescent), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.036f, 0.24f, 6), At(0f, 0.07f, 0f) * head);
    }

    private static void SeraphSunMoonHalberd(UnitBuild u, Matrix4x4 head)
    {
        // T2: Gleaming Sun-Moon War-Halberd with curved lunar-violet blade & solar back-spike.
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.10f, 0.022f, 18, 7).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Ball(MaterialSlot.Lava, 0.068f, 12), head);
        Vector2[] blade = [V(-0.06f, -0.18f), V(-0.28f, -0.30f), V(-0.34f, 0.02f), V(-0.26f, 0.32f), V(-0.06f, 0.16f)];
        Vector2[] glow = [V(-0.23f, -0.26f), V(-0.30f, -0.32f), V(-0.37f, 0.02f), V(-0.28f, 0.34f), V(-0.21f, 0.26f), V(-0.27f, 0.02f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.024f, 0.006f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.030f, 0.004f, glow), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.042f, 0.20f, 5).Moved(Rot(0, 0, -90)), At(0.09f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.044f, 0.32f, 6), At(0f, 0.10f, 0f) * head);
    }

    private static void SeraphEclipseGreatScythe(UnitBuild u, Matrix4x4 head)
    {
        // T3: TOWERING Celestial Eclipse Great-Scythe / Twin-Crescent Arch-Glaive with massive violet-gold
        // singularity scythe-blade, radiant solar counter-crescent, and blazing eclipse core.
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, 0.145f, 0.028f, 22, 8).Moved(Rot(90f)), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Abyss, 0.046f, 0.006f, Polygons.Regular(16, 0.095f)), head);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Lava, 0.102f, 0.020f, 18, 6).Moved(Rot(90f)), head);
        Vector2[] scythe =
        [
            V(-0.08f, 0.14f), V(-0.34f, 0.30f), V(-0.58f, 0.16f), V(-0.68f, -0.14f), V(-0.54f, -0.46f),
            V(-0.46f, -0.20f), V(-0.44f, 0.04f), V(-0.24f, 0.14f), V(-0.08f, -0.06f),
        ];
        Vector2[] scytheGlow =
        [
            V(-0.32f, 0.28f), V(-0.60f, 0.18f), V(-0.72f, -0.14f), V(-0.56f, -0.49f),
            V(-0.50f, -0.28f), V(-0.56f, -0.04f), V(-0.46f, 0.14f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.028f, 0.007f, scythe), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.036f, 0.004f, scytheGlow), head);
        Vector2[] sunArc = [V(0.10f, -0.16f), V(0.32f, -0.28f), V(0.38f, 0f), V(0.32f, 0.28f), V(0.10f, 0.16f), V(0.24f, 0f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.026f, 0.006f, sunArc), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Lava, 0.032f, 0.004f,
            [V(0.26f, -0.24f), V(0.35f, -0.28f), V(0.41f, 0f), V(0.35f, 0.28f), V(0.26f, 0.24f), V(0.31f, 0f)]), head);
        Vector2[] spire = [V(-0.075f, 0.13f), V(0.075f, 0.13f), V(0.042f, 0.30f), V(0f, 0.44f), V(-0.042f, 0.30f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.030f, 0.006f, spire), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Lava, 0.036f, 0.004f, [V(-0.030f, 0.16f), V(0.030f, 0.16f), V(0f, 0.40f)]), head);
    }
}
