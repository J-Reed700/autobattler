using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Aegis Arc Dragoon (<c>aegis_arc_dragoon</c>): a tall, broad-shouldered heroic Aegis jump-lancer clad in cobalt
/// plate, crisp white armor, and burnished gold trim, wielding an escalating arc polearm in his right fist and a
/// reinforced hex shield on his left arm. Standard is an athletic armored arc lancer with crested flat-top visor helm,
/// twin dorsal jump-jets, hex arc buckler, and energy arc spear; Elite steps up heavily with gilded helm wings, tall
/// blade crest, high armored collar, plackart, broad 3-lame pauldrons with shoulder fins, box tassets, war-cape,
/// flaring armored jump-jets, reinforced hex kite shield, and a broad twin-arc storm halberd; Champion ascends into a
/// towering Storm Dragoon Champion with winged crested greathelm, sweeping multi-vane hardlight &amp; gold storm wings
/// built in <see cref="ViewerFrame"/>, full pleated war-cape, radiant hardlight greatshield, and a grand twin-arc
/// storm lance.
/// </summary>
public static partial class Designs
{
    private static float[] DragoonUpperAngles => [34f, 52f, 70f, 88f];

    private static float[] DragoonUpperLengths => [0.76f, 0.68f, 0.56f, 0.44f];

    private static float[] DragoonLowerAngles => [104f, 122f];

    private static float[] DragoonLowerLengths => [0.48f, 0.36f];

    private static UnitBuild ArcDragoon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.18f : elite ? 1.13f : 1.08f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, king ? 1.18f : elite ? 1.15f : 1.12f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, king ? 1.38f : elite ? 1.30f : 1.24f, "shoulder.L", "shoulder.R")
            .Bones(1.10f * girth, king ? 1.16f : elite ? 1.13f : 1.10f,
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, king ? 1.28f : elite ? 1.24f : 1.20f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Trim, Dulled("#e6b84c", 0.14f))
            .Style(MaterialSlot.Gold, Dulled("#eab844", 0.14f))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#384256")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#0a7e94")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Style(MaterialSlot.Energy, Capped("#52f2ff"))
            .Glow(Rgb.FromHex("#4ceeff"))
            .Scaled(1.26f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        DragoonStance(u);
        DragoonHelmAndCrest(u, tier, elite, king);
        DragoonArmorAndBack(u, tier, elite, king);
        DragoonPolearm(u, tier);
        DragoonShield(u, elite, king);
        return u;
    }

    private static void DragoonStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.74f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.56f, 0.08f, 0.80f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.74f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.58f, -0.02f, 0.80f));
        Hands.Curl(u, "hand.L", 75f);
    }

    private static void DragoonHelmAndCrest(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Plate,
            Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
            Flat = !king,
            Dome = king ? 0.88f : 0.82f,
            Drop = 0.86f,
            Ridge = true,
            Brow = king ? 0.016f : elite ? 0.012f : 0.008f,
            Tee = false,
            Nasal = elite ? MaterialSlot.Gold : null,
            Flare = king ? 0.14f : elite ? 0.10f : 0.05f,
            Visor = 0.044f,
            VisorSweep = 108f,
            Slit = MaterialSlot.Abyss,
            Recess = MaterialSlot.Gunmetal,
            Hem = MaterialSlot.Gunmetal,
            Glare = ("#3ee8ff", "#c2fbff"),
            Squared = true,
        });
        if (tier == Tier.Standard)
        {
            u.With(new BladeCrest { Metal = MaterialSlot.Plate, Height = 0.14f, Crown = new(0f, 1.83f, 0f) });
            return;
        }
        u.With(
            new BladeCrest
            {
                Metal = MaterialSlot.Gold, Height = king ? 0.30f : 0.22f, Crown = new(0f, 1.84f, 0f),
            },
            new HelmWings
            {
                Plate = king ? MaterialSlot.Gold : MaterialSlot.Plate,
                Trim = king ? MaterialSlot.Stone : MaterialSlot.Gold,
                Length = king ? 0.28f : 0.17f,
            });
    }

    private static void DragoonArmorAndBack(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
                Width = king ? 1.24f : elite ? 1.18f : 1.12f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = elite,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Plate,
                Trim = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                Lames = king ? 4 : elite ? 3 : 2,
                Size = king ? 1.22f : elite ? 1.10f : 0.98f,
                Tip = 34f,
                Offset = king ? new Vector3(0.044f, 0.016f, -0.008f) : elite ? new Vector3(0.034f, 0.010f, -0.006f) : new Vector3(0.024f, 0.004f, 0f),
            },
            new Rerebraces { Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal },
            new Gauntlets
            {
                Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                Size = king ? 1.16f : elite ? 1.08f : 1.02f, Banded = elite,
                Couter = elite ? MaterialSlot.Plate : null, ClosedCuff = true,
            },
            new Tassets
            {
                Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Armor,
                Tabard = elite ? MaterialSlot.Cloth : null,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
                Knee = elite ? MaterialSlot.Gold : MaterialSlot.Plate, Pointed = true,
                Sabatons = king ? 1.30f : elite ? 1.20f : 1.10f,
                Girth = king ? 1.14f : elite ? 1.08f : 1.04f,
            });
        DragoonCoreAndUpgrades(u, tier, elite, king);
    }

    private static void DragoonCoreAndUpgrades(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Glowing cyan arc reactor core centered cleanly under the visor centerline.
        Matrix4x4 chest = CenteredDragoonChest(u, 1.35f, king ? 0.222f : elite ? 0.212f : 0.204f);
        float cr = king ? 0.108f : elite ? 0.094f : 0.088f;
        u.Rigid("spine.002", Slab(elite ? MaterialSlot.Gold : MaterialSlot.Plate, 0.042f, 0.006f, Polygons.Regular(6, cr)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.050f, 0.004f, Polygons.Regular(6, cr * 0.76f)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.056f, 0.004f, Polygons.Regular(6, cr * 0.56f)), chest);

        if (elite)
        {
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold,
                    Height = king ? 1.58f : 1.54f, Flare = king ? 1.16f : 1.10f, Sweep = 144f,
                },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                    Lames = king ? 3 : 2, Width = king ? 1.00f : 0.92f, Offset = 0.015f,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Collar = false,
                    Hem = king ? 0.14f : 0.28f, Flare = king ? 2.15f : 1.65f, BackOffset = 0.045f,
                });
            // Swept armored shoulder storm-fins flanking the high pauldrons.
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.54f, -0.02f, "spine.003");
            float fw = king ? 0.44f : 0.36f, fh = king ? 0.22f : 0.15f;
            Vector2[] fin = [V(0.22f, 0f), V(fw, fh * 0.62f), V(fw - 0.05f, fh), V(0.20f, 0.10f)];
            Symmetry.Pair(u, "spine.003", [
                Slab(MaterialSlot.Plate, 0.038f, 0.007f, fin),
                Slab(MaterialSlot.Gold, 0.044f, 0.004f, V(0.26f, 0.04f), V(fw - 0.04f, fh * 0.68f), V(fw - 0.08f, fh * 0.94f), V(0.24f, 0.10f)),
            ], Id, sh);
        }

        if (king) DragoonStormWings(u);
        else DragoonJumpJets(u, tier);
    }

    private static Matrix4x4 CenteredDragoonChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.71f, 0.13f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void DragoonJumpJets(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        u.With(new JumpJetPack
        {
            Casing = MaterialSlot.Armor, Housing = elite ? MaterialSlot.Plate : null,
            SquareToViewer = true,
            Flare = elite ? 0.14f : 0f,
            Mount = new Vector3(0f, 1.32f, -0.22f),
            Splay = -10f,
            Rise = elite ? 0.34f : 0.22f,
            Length = elite ? 0.24f : 0.18f,
            Size = elite ? new Vector3(0.66f, 0.24f, 0.12f) : new Vector3(0.50f, 0.18f, 0.10f),
        });
    }

    private static void DragoonStormWings(UnitBuild u)
    {
        // Champion sweeping multi-vane hardlight & gold Storm Dragoon wings built cleanly in ViewerFrame (zero thin rib noise).
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, 0f), behind: 0.22f);
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.30f, 0.22f, 0.08f, 0.014f), frame);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.22f, 0.16f, 0.095f, 0.010f), frame);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector2[] yoke = [V(0f, -0.05f), V(side * 0.32f, 0.04f), V(side * 0.26f, 0.22f), V(0f, 0.11f)];
            if (side < 0f) Array.Reverse(yoke);
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.048f, 0.008f, yoke), At(0f, 0f, -0.01f) * frame);
            DragoonWingFan(u, frame, side, lower: false);
            DragoonWingFan(u, frame, side, lower: true);
        }
    }

    private static void DragoonWingFan(UnitBuild u, Matrix4x4 frame, float side, bool lower)
    {
        float[] angles = lower ? DragoonLowerAngles : DragoonUpperAngles;
        float[] lengths = lower ? DragoonLowerLengths : DragoonUpperLengths;
        float y0 = lower ? -0.06f : 0.06f, w0 = lower ? 0.054f : 0.068f, z0 = lower ? -0.046f : -0.024f;
        for (int k = 0; k < angles.Length; k++)
        {
            float len = lengths[k], w = w0 - (k * 0.005f);
            Matrix4x4 at = Rot(0f, 0f, -side * angles[k]) * At(side * 0.18f, y0 - (k * 0.016f), z0 - (k * 0.010f)) * frame;
            Vector2[] blade = [V(-w * 0.48f, 0f), V(w * 0.48f, 0f), V(w * 0.72f, len * 0.74f), V(0f, len), V(-w * 0.72f, len * 0.74f)];
            u.Rigid("spine.003", Slab(MaterialSlot.Stone, 0.044f, 0.008f, blade), at);
        }
    }

    private static void DragoonPolearm(UnitBuild u, Tier tier)
    {
        // Heroically proportioned arc lance/halberd (compact reach so the dragoon body stands tall & commanding in frame).
        Vector3 aim = tier == Tier.Champion ? new(-0.23f, 0.97f, 0.08f) : new(-0.14f, 0.99f, 0.08f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float above = tier == Tier.Champion ? 0.50f : tier == Tier.Elite ? 0.48f : 0.44f;
        float below = tier == Tier.Champion ? 0.96f : tier == Tier.Elite ? 0.92f : 0.88f;
        Vector3[] pts = [new(0, -below, 0), new(0, -0.08f, 0), new(0, -0.05f, 0), new(0, 0.05f, 0), new(0, 0.08f, 0), new(0, above, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, [0.022f, 0.022f, 0.016f, 0.016f, 0.024f, 0.026f], 8), fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.030f, 0.14f, 6).Moved(Rot(0, 0, 180)), At(0f, -below, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.038f, 0.040f, 10), At(0f, 0.12f, 0f) * fist);
        Matrix4x4 head = At(0f, above, 0f) * fist;
        if (tier == Tier.Standard) DragoonSpearT1(u, head);
        else if (tier == Tier.Elite) DragoonHalberdT2(u, head);
        else DragoonStormLanceT3(u, head);
    }

    private static void DragoonSpearT1(UnitBuild u, Matrix4x4 head)
    {
        // T1: Sleek armored Energy Arc Spear with hex guard and hardlight cutting edge.
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.044f, 0.008f, Polygons.Regular(6, 0.082f)), head);
        Vector2[] blade = [V(-0.068f, 0.04f), V(0.068f, 0.04f), V(0.090f, 0.24f), V(0f, 0.54f), V(-0.090f, 0.24f)];
        Vector2[] edge = [V(-0.028f, 0.08f), V(0.028f, 0.08f), V(0.034f, 0.26f), V(0f, 0.50f), V(-0.034f, 0.26f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.026f, 0.006f, blade), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.032f, 0.004f, edge), head);
    }

    private static void DragoonHalberdT2(UnitBuild u, Matrix4x4 head)
    {
        // T2: Heavy Twin-Arc Storm Halberd with wide hardlight axe crescent, rear fluke & cobalt pennant.
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.056f, 0.008f, Polygons.Regular(6, 0.11f)), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.064f, 0.004f, Polygons.Regular(6, 0.062f)), head);
        Vector2[] axe = [V(-0.04f, -0.08f), V(-0.26f, -0.18f), V(-0.30f, 0.08f), V(-0.22f, 0.34f), V(-0.04f, 0.18f)];
        Vector2[] glow = [V(-0.20f, -0.15f), V(-0.28f, -0.19f), V(-0.33f, 0.08f), V(-0.24f, 0.36f), V(-0.17f, 0.28f), V(-0.23f, 0.08f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.028f, 0.006f, axe), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.034f, 0.004f, glow), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.042f, 0.18f, 5).Moved(Rot(0, 0, -90)), At(0.08f, 0.04f, 0f) * head);
        Vector2[] spear = [V(-0.065f, 0.08f), V(0.065f, 0.08f), V(0.045f, 0.32f), V(0f, 0.54f), V(-0.045f, 0.32f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.028f, 0.006f, spear), head);
        u.Rigid("hand.R", Tube(MaterialSlot.Gold, [new(0f, -0.20f, 0f), new(0f, -0.14f, 0f), new(0f, -0.07f, 0f)],
            [0.028f, 0.034f, 0.046f], 10), head);
    }

    private static void DragoonStormLanceT3(UnitBuild u, Matrix4x4 head)
    {
        // T3: Grand Twin-Arc Storm Lance with twin sweeping hardlight halberd wings, blazing core & sleek gold ferrule.
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.072f, 0.010f, Polygons.Regular(6, 0.14f)), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.084f, 0.006f, Polygons.Regular(6, 0.088f)), head);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] wing = [V(s * 0.07f, -0.10f), V(s * 0.28f, -0.22f), V(s * 0.34f, 0.08f), V(s * 0.24f, 0.34f), V(s * 0.07f, 0.18f)];
            Vector2[] trim = [V(s * 0.06f, -0.05f), V(s * 0.17f, -0.10f), V(s * 0.16f, 0.11f), V(s * 0.06f, 0.13f)];
            if (s < 0f)
            {
                Array.Reverse(wing);
                Array.Reverse(trim);
            }
            u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.030f, 0.006f, wing), head);
            u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.038f, 0.005f, trim), head);
        }
        Vector2[] spire = [V(-0.086f, 0.10f), V(0.086f, 0.10f), V(0.054f, 0.36f), V(0f, 0.58f), V(-0.054f, 0.36f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.032f, 0.006f, spire), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.040f, 0.004f, [V(-0.034f, 0.14f), V(0.034f, 0.14f), V(0f, 0.50f)]), head);
        u.Rigid("hand.R", Tube(MaterialSlot.Gold, [new(0f, -0.22f, 0f), new(0f, -0.15f, 0f), new(0f, -0.08f, 0f)],
            [0.028f, 0.036f, 0.052f], 10), head);
    }

    private static void DragoonShield(UnitBuild u, bool elite, bool king)
    {
        // Escalating shield on left arm: Hex Buckler (T1) -> Reinforced Kite Shield (T2) -> Full-Plate Greatshield (T3).
        Matrix4x4 arm = ViewerFrame.On(u, "forearm.L", new Vector3(0.70f, 1.44f, -0.06f), behind: -0.20f);
        float w = king ? 0.30f : elite ? 0.24f : 0.19f;
        float top = king ? 0.34f : elite ? 0.26f : 0.20f;
        float bot = king ? -0.46f : elite ? -0.34f : -0.22f;
        Vector2[] body = [V(-w, top * 0.64f), V(0f, top), V(w, top * 0.64f), V(w * 0.88f, bot * 0.42f), V(0f, bot), V(-w * 0.88f, bot * 0.42f)];
        Vector2[] face = [.. body.Select(p => p * 0.82f)];
        u.Rigid("forearm.L", Slab(elite ? MaterialSlot.Gold : MaterialSlot.Gunmetal, 0.036f, 0.008f, body), arm);
        u.Rigid("forearm.L", Slab(king ? MaterialSlot.Stone : MaterialSlot.Plate, 0.044f, 0.006f, face), arm);
        if (elite)
        {
            float coreR = king ? 0.115f : 0.084f;
            u.Rigid("forearm.L", Slab(MaterialSlot.Armor, 0.052f, 0.005f, Polygons.Regular(6, coreR)), arm);
            u.Rigid("forearm.L", Slab(MaterialSlot.Energy, 0.058f, 0.004f, Polygons.Regular(6, coreR * 0.62f)), arm);
        }
    }
}
