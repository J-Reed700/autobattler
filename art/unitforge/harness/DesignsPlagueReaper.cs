using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Plague Reaper (<c>enemy_plague_reaper</c>): a towering hooded Ossuary grim-reaper executioner on <c>Ual</c> built
/// to the <c>ossuary_plague_tyrant</c> bar. Wears tattered dark obsidian-plum vestments over corroded verdigris-iron
/// armor, an exposed pale bone ribcage cuirass over a glowing emerald blight cavity, a deep shadowed executioner cowl
/// framing a sculpted bone skull-respirator mask with blazing toxic eyes, dark iron greaves with bone knee-skulls,
/// and a massive curved barbed plague scythe gripped cleanly in the right hand. Elite armors the cowl, sweeps curved
/// bone reaper horns, widens into layered spiked verdigris-and-bone pauldrons, adds box tassets, barbs the scythe,
/// and swings a glowing plague censer in the left hand; Champion billows a tattered necrotic mantle, erupts curved
/// skeletal shoulder-spines behind the pauldrons, ignites emerald-tipped reaper horns, and blazes both the oversized
/// great-scythe and ringed censer with toxic emerald venom.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PlagueReaper(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = ReaperPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.38f, "shoulder.L", "shoulder.R")
            .Bones(1.10f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.003", 6f)
            .Scaled(1.18f * tier.Size());

        TokenStance.Square(u, knees: 18f, headOn: true);
        ReaperStancePose(u);
        AttachReaperHead(u, elite, champion);
        AttachReaperArmorAndRibs(u, elite, champion);
        AttachReaperWeapons(u, elite, champion);
        return u;
    }

    private static UnitBuild ReaperPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#22182a")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#36263a")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2e3638", 0.12f))
        .Style(MaterialSlot.Armor, Dulled("#3d5950", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#5c7468", 0.14f))
        .Style(MaterialSlot.Bone, TwoTone.Of("#e2d7bc", 0.11f, 0.05f))
        .Style(MaterialSlot.Trim, Dulled("#a48a50", 0.14f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#080a0a")))
        .Style(MaterialSlot.Energy, Capped("#4eff64"))
        .Style(MaterialSlot.Lava, Ember("#c4ff76"))
        .Glow(Rgb.FromHex("#4eff64"))
        .Backdropped(Rgb.FromHex("#0f201b"));

    private static void ReaperStancePose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.54f, -0.78f, 0.20f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.36f, -0.08f, 0.92f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.78f, 0.20f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, -0.14f, 0.86f));
        Hands.Curl(u, "hand.L", 60f);
    }

    private static void AttachReaperHead(UnitBuild u, bool elite, bool champion)
    {
        const float EyeY = 1.696f;
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Armor, Hem = MaterialSlot.Trim,
                Band = elite ? MaterialSlot.Trim : null,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleSweep = 230f, Tail = 1.25f,
            },
            Faces.ExpCowlEyes(new Vector3(0f, EyeY, DeepCowl.EyeDepth(0f, EyeY)), "#4eff64", "#dcffd8"));

        // Chiseled bone skull-respirator mask tucked cleanly in the lower cowl opening below the glowing eyes.
        Matrix4x4 mask = ViewerFrame.On(u, "head", new Vector3(0f, 1.622f, 0f));
        Vector2[] jaw = [V(-0.056f, 0.030f), V(0.056f, 0.030f), V(0.042f, -0.026f), V(0f, -0.054f), V(-0.042f, -0.026f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.056f, 0.010f, jaw), At(0f, 0f, 0.068f) * mask);
        u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.046f, 0.032f, 0.040f, 0.008f), At(0f, -0.024f, 0.086f) * mask);
        Symmetry.Pair(u, "head", Cyl(MaterialSlot.Trim, 0.018f, 0.026f, 8)
            .Moved(Rot(0f, 0f, 90f) * At(0.038f, -0.022f, 0.088f)), Id, mask);

        if (!elite) return;
        u.With(new HornCrown
        {
            BrowY = 1.778f,
            Height = champion ? 0.36f : 0.24f,
            Span = champion ? 0.27f : 0.22f,
            Horn = MaterialSlot.Bone,
            Glow = champion ? MaterialSlot.Energy : null,
        });
        if (champion)
        {
            u.Rigid("head", Spike(MaterialSlot.Trim, 0.026f, 0.16f, 5),
                ViewerFrame.On(u, "head", new Vector3(0f, 1.81f, 0.03f)));
        }
    }

    private static void AttachReaperArmorAndRibs(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Top = 1.04f, Hem = 0.24f, Sweep = 68f,
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Size = elite ? 1.16f : 1.06f,
                ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Bone,
                Pointed = true, Sabatons = elite ? 1.24f : 1.12f,
            });

        // External skeletal bone ribcage cuirass over an Abyss cavity with a glowing emerald blight core.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.26f, 0.155f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.23f, 0.28f, 0.07f, 0.016f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Energy, elite ? 0.048f : 0.034f, 0.18f, 0.045f, 0.012f),
            At(0f, 0f, 0.026f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Bone, 0.038f, 0.29f, 0.038f, 0.008f), At(0f, 0f, 0.044f) * chest);
        foreach (float dy in new[] { 0.088f, 0f, -0.088f })
        {
            Vector3[] rib = [new(0.018f, dy, 0.048f), new(0.105f, dy + 0.014f, 0.040f), new(0.175f, dy - 0.012f, -0.022f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Bone, rib, [0.017f, 0.019f, 0.015f], 7), Id, chest);
        }

        AttachReaperShouldersAndMantle(u, elite, champion);
    }

    private static void AttachReaperShouldersAndMantle(UnitBuild u, bool elite, bool champion)
    {
        // Layered dark verdigris-iron pauldrons with bone trim, escalating with spiked flanges & torn cloak.
        u.With(new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = champion ? 1.24f : elite ? 1.14f : 0.98f });
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.46f, 0.01f);

        if (elite)
        {
            u.With(
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Bone, Lames = champion ? 3 : 2 },
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = champion ? 1.62f : 1.56f, Flare = 1.16f, Sweep = 160f,
                });
            Symmetry.Pair(u, "spine.003", [
                Spike(MaterialSlot.Bone, 0.034f, champion ? 0.28f : 0.20f, 5)
                    .Moved(Rot(-10f, 0f, -38f) * At(0.31f, 0.10f, 0f)),
                Spike(MaterialSlot.Trim, 0.024f, 0.15f, 5)
                    .Moved(Rot(-8f, 0f, -58f) * At(0.32f, 0.01f, 0.01f)),
            ], Id, sh);
        }
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.18f, Torn = true, Flare = 2.02f, Panels = 2,
        });
        // Sweeping skeletal scythe-rib mantle behind the Champion shoulders.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.50f, -0.14f);
        foreach (var (y0, spread, height) in new[] { (0.04f, 0.50f, 0.40f), (-0.08f, 0.56f, 0.22f) })
        {
            Vector3[] arch = new Curve(
                new(0.16f, y0, 0f), new(spread * 0.78f, y0 + (height * 0.44f), -0.04f),
                new(spread, y0 + (height * 0.88f), -0.02f), new(spread * 0.72f, y0 + height, 0.02f)).Path(6);
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, arch,
                [0.034f, 0.030f, 0.026f, 0.022f, 0.016f, 0.009f], 6), Id, back);
        }
    }

    private static void AttachReaperWeapons(UnitBuild u, bool elite, bool champion)
    {
        u.With(new PlagueScythe
        {
            Hand = "hand.R",
            Aim = new Vector3(-0.18f, 0.96f, 0.16f),
            Swing = new Vector3(-0.96f, 0.05f, 0.25f),
            Below = 0.56f,
            Above = champion ? 0.88f : elite ? 0.82f : 0.76f,
            Blade = champion ? new(0.68f, 0.50f) : elite ? new(0.60f, 0.44f) : new(0.52f, 0.38f),
            Shaft = MaterialSlot.Bone,
            Metal = MaterialSlot.Plate,
            Fittings = MaterialSlot.Gunmetal,
            Venom = MaterialSlot.Energy,
            Barbed = elite,
            Blazing = champion,
        });
        if (!elite) return;
        u.With(new SunCenser
        {
            Hand = "hand.L",
            Aim = new Vector3(0.42f, 0.72f, 0.42f),
            Hang = new Vector3(0.14f, -1f, 0.06f),
            Haft = 0.22f,
            Links = champion ? 3 : 2,
            Link = 0.068f,
            Bowl = champion ? 0.130f : 0.105f,
            Metal = MaterialSlot.Trim,
            Chain = MaterialSlot.Gunmetal,
            Glow = MaterialSlot.Energy,
            Ring = champion,
            Flame = champion,
        });
    }
}
