using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Nether Behemoth (<c>nether_abyssal_hulker</c>): a massive corrupted Act 5 Void Dimension abyssal juggernaut on
/// <c>Ual</c>. Built with a broad V-tapered obsidian torso, towering armored void-flesh and obsidian shoulders, an
/// exposed pale cosmic-bone ribcage framing a blazing magenta rift-furnace core in its chest, a terrifying horned
/// eldritch skull-helm with fierce glowing magenta V-slit eyes, and a massive obsidian-crystal void maul gripped
/// firmly in an unmistakable bright pale-bone armored right gauntlet. Elite raises taller spiked obsidian shoulder
/// ramparts, heavy plated greaves with bone knee spikes, larger curved skull-helm horns, a spiked left crusher
/// gauntlet, and a banded obsidian-crystal great-maul; Champion erupts with twin back-mounted blazing obsidian
/// monolith spires, a multi-horned sovereign dread-crown, bone-armored hip tassets, and a colossal cataclysm
/// double-crystal void maul.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NetherAbyssalHulker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.14f : elite ? 1.07f : 1f;
        var magRamp = new RampStyle(4, 0.24f, 0.05f, 8f, 1.25f);
        var cyanRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.36f * girth, 1.02f, "spine.001", "spine.002", "spine.003", "hips")
            .Bones(1.16f, 1.44f, "shoulder.L", "shoulder.R")
            .Bones(1.26f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.28f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.26f, 1.26f, "hand.L", "hand.R")
            .Bones(1.54f, 1.26f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#161124", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#1c1430", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2e1e48", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a2c70", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7a58a8", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd4e8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07040d")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#ff2e93"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#4ef2ff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93")).Backdropped(Rgb.FromHex("#12081c")).Scaled(1.28f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        PoseBehemothArms(u);
        AttachBehemothTorsoAndRibcage(u, elite, champion);
        AttachBehemothSkullHelm(u, elite, champion);
        AttachBehemothMaulAndGauntlets(u, elite, champion);
        return u;
    }

    private static void PoseBehemothArms(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.72f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, 0.14f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.68f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.54f, -0.06f, 0.78f));
        Hands.Curl(u, "hand.L", 78f);
    }

    private static void AttachBehemothTorsoAndRibcage(UnitBuild u, bool elite, bool champion)
    {
        // Heroic V-tapered obsidian juggernaut torso with recessed Abyss chest cavity and blazing magenta rift core!
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.28f, 0.03f, "spine.002");
        float w = champion ? 0.35f : elite ? 0.32f : 0.29f;
        Vector2[] vTorso =
        [
            V(-w * 0.70f, -0.25f), V(w * 0.70f, -0.25f), V(w * 1.04f, 0.12f),
            V(w * 0.90f, 0.26f), V(-w * 0.90f, 0.26f), V(-w * 1.04f, 0.12f),
        ];
        u.Rigid("spine.002", Slab(MaterialSlot.Gunmetal, 0.36f, 0.038f, vTorso), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.25f, 0.34f, 0.12f, 0.016f), At(0f, 0.02f, 0.16f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Energy, elite ? 0.115f : 0.092f, 0.29f, 0.085f, 0.014f),
            At(0f, 0.02f, 0.200f) * chest);

        // Three curved pairs of pale cosmic-bone ribs arching across the blazing magenta rift-furnace core.
        foreach (float ry in new[] { 0.11f, 0.01f, -0.09f })
        {
            Vector3[] rib = [new(0.24f, ry + 0.03f, 0.08f), new(0.18f, ry + 0.01f, 0.215f), new(0.062f, ry - 0.02f, 0.250f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Bone, rib, [0.026f, 0.024f, 0.018f], 6), Id, chest);
        }

        AttachBehemothShouldersAndLegs(u, elite, champion);
    }

    private static void AttachBehemothShouldersAndLegs(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.54f, -0.02f);
        float s = champion ? 1.32f : elite ? 1.16f : 1f;
        Symmetry.Pair(u, "spine.003", [
            Box(MaterialSlot.Gunmetal, 0.24f * s, 0.20f * s, 0.28f, 0.034f)
                .Moved(Rot(0f, 0f, -16f) * At(0.38f, 0.02f, 0f)),
            Box(MaterialSlot.Armor, 0.22f * s, 0.10f * s, 0.29f, 0.020f)
                .Moved(Rot(0f, 0f, -16f) * At(0.40f, 0.08f, 0f)),
            Spike(MaterialSlot.Bone, 0.044f * s, 0.26f * s, 5)
                .Moved(Rot(0f, 0f, -28f) * At(0.44f, 0.12f, 0.02f)),
            Spike(MaterialSlot.Bone, 0.036f * s, 0.18f * s, 5)
                .Moved(Rot(0f, 0f, -56f) * At(0.48f, 0.04f, -0.02f)),
        ], Id, sh);

        u.With(
            new BoxTassets
            {
                Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Bone, Belt = MaterialSlot.Armor,
                Lames = champion ? 2 : 1,
            },
            new Greaves
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor, Knee = MaterialSlot.Bone,
                Pointed = true, Sabatons = elite ? 1.40f : 1.22f,
            });

        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Energy, 0.040f, 0.12f * s, 0.14f, 0.008f)
                .Moved(Rot(0f, 0f, -16f) * At(0.40f, 0.02f, 0.09f)), Id, sh);
        }
        if (champion) AttachBehemothChampionSpires(u);
    }

    private static void AttachBehemothChampionSpires(UnitBuild u)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.56f, -0.15f);
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Gunmetal, 0.075f, 0.014f,
                V(0.18f, -0.04f), V(0.36f, 0.04f), V(0.52f, 0.56f), V(0.32f, 0.62f), V(0.20f, 0.28f)),
            Slab(MaterialSlot.Energy, 0.082f, 0.008f,
                V(0.30f, 0.10f), V(0.38f, 0.10f), V(0.48f, 0.54f), V(0.38f, 0.50f)),
            Flame(MaterialSlot.Crystal, new Vector3(0.42f, 0.56f, 0f),
                new Vector3(0.22f, 1f, 0f), Vector3.UnitZ, 0.28f, 0.068f),
        ], Id, back);
    }

    private static void AttachBehemothSkullHelm(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.70f, 0.03f));
        // Menacing tapered obsidian-and-bone eldritch skull-helm with generous Abyss recess so all 6/6 eye px land!
        u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.24f, 0.25f, 0.23f, 0.036f), head);
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.064f, 0.012f,
            V(0f, -0.15f), V(0.088f, -0.09f), V(0.118f, 0.05f), V(0.085f, 0.135f),
            V(0f, 0.155f), V(-0.085f, 0.135f), V(-0.118f, 0.05f), V(-0.088f, -0.09f)),
            At(0f, 0f, 0.085f) * head);
        u.Rigid("head", Box(MaterialSlot.Armor, 0.23f, 0.048f, 0.11f, 0.010f), At(0f, 0.105f, 0.085f) * head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.185f, 0.108f, 0.068f, 0.010f), At(0f, 0.020f, 0.114f) * head);

        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.022f, 0.150f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.NetherSlitEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        float h = champion ? 1.56f : elite ? 1.24f : 0.92f;
        Vector3[] horn = new Curve(
            new(0.10f, 0.06f, 0f), new(0.24f * h, 0.12f * h, -0.02f),
            new(0.28f * h, 0.28f * h, -0.02f), new(0.18f * h, 0.42f * h, 0f)).Path(6);
        Symmetry.Pair(u, "head",
            Tube(MaterialSlot.Bone, horn, [0.044f, 0.038f, 0.032f, 0.024f, 0.018f, 0.010f], 7), Id, head);

        if (!champion) return;
        u.Rigid("head", Spike(MaterialSlot.Energy, 0.036f, 0.22f, 5), At(0f, 0.14f, 0.04f) * head);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.028f, 0.22f, 5)
            .Moved(Rot(0f, 0f, -18f) * At(0.09f, 0.12f, 0.01f)), Id, head);
    }

    private static void AttachBehemothMaulAndGauntlets(UnitBuild u, bool elite, bool champion)
    {
        // Contrasting indigo-violet armored gauntlets over bright pale-bone gripping fists!
        u.With(new Gauntlets
        {
            Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone,
            Size = champion ? 1.40f : elite ? 1.28f : 1.18f,
            Couter = MaterialSlot.Bone, ClosedCuff = true, HandPlate = false,
        });

        if (elite)
        {
            Vector3 palmL = Vector3.Lerp(u.Rig.Head[u.Rig["hand.L"]], u.Rig.Tail[u.Rig["hand.L"]], 0.50f);
            Matrix4x4 fistL = LimbFrame.Square(u, "hand.L", palmL, ScreenPlane.Toward(u), Vector3.UnitY);
            float gs = champion ? 1.32f : 1.08f;
            u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.16f * gs, 0.18f * gs, 0.16f * gs, 0.022f), fistL);
            u.Rigid("hand.L", Spike(MaterialSlot.Energy, 0.036f * gs, 0.20f * gs, 5)
                .Moved(Rot(0f, 0f, -72f)), At(0.08f * gs, 0f, 0.02f) * fistL);
        }

        Vector3 aim = Vector3.Normalize(new Vector3(-0.22f, 0.96f, 0.16f));
        Matrix4x4 fistR = Hands.Grip(u, "hand.R", aim);
        float haftTop = champion ? 0.88f : elite ? 0.78f : 0.68f;
        Vector3[] haft =
        [
            new(0f, -0.44f, 0f), new(0f, -0.075f, 0f), new(0f, -0.055f, 0f),
            new(0f, 0.055f, 0f), new(0f, 0.075f, 0f), new(0f, haftTop, 0f),
        ];
        u.Rigid("hand.R", Tube(MaterialSlot.Plate, haft, [0.028f, 0.028f, 0.015f, 0.015f, 0.028f, 0.034f], 8), fistR);
        u.Rigid("hand.R", Ball(MaterialSlot.Armor, 0.044f, 8), At(0f, -0.46f, 0f) * fistR);
        u.Rigid("hand.R", Cyl(MaterialSlot.Bone, 0.046f, 0.065f, 8), At(0f, haftTop - 0.18f, 0f) * fistR);

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, haftTop, 0f), fistR),
            ScreenPlane.Toward(u), aim);
        AttachVoidMaulHead(u, head, elite, champion);
    }

    private static void AttachVoidMaulHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.32f : elite ? 1.15f : 1f;
        float w = 0.42f * s, h = 0.25f * s, d = 0.23f * s;
        u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, w, h, d, 0.028f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Energy, w * 0.86f, 0.048f * s, d + 0.024f, 0.008f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, w * 0.24f, h * 1.14f, d * 1.12f, 0.018f),
            At(-w * 0.36f, 0f, 0f) * head);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, w * 0.24f, h * 1.14f, d * 1.12f, 0.018f),
            At(w * 0.36f, 0f, 0f) * head);
        u.Rigid("hand.R", Spike(MaterialSlot.Energy, 0.056f * s, 0.22f * s, 5), At(0f, h * 0.48f, 0f) * head);

        if (elite)
        {
            Symmetry.Pair(u, "hand.R", [
                Box(MaterialSlot.Bone, 0.048f, h * 1.24f, d * 1.20f, 0.010f).Moved(At(w * 0.44f, 0f, 0f)),
                Spike(MaterialSlot.Crystal, 0.052f * s, 0.16f * s, 5).Moved(Rot(0f, 0f, -90f) * At(w * 0.50f, 0f, 0f)),
            ], Id, head);
        }
        if (!champion) return;
        u.Rigid("hand.R", Slab(MaterialSlot.Crystal, 0.044f, 0.008f,
            V(-0.07f, 0f), V(0.07f, 0f), V(0f, 0.34f)), At(0f, h * 0.52f, 0.02f) * head);
        Symmetry.Pair(u, "hand.R", Spike(MaterialSlot.Energy, 0.046f, 0.22f, 5)
            .Moved(Rot(0f, 0f, -40f) * At(w * 0.34f, h * 0.48f, 0f)), Id, head);
    }
}
