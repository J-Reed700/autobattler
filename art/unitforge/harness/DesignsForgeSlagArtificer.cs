using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Slag Artificer (<c>forge_slag_artificer</c>): a Forge Rare Medium heavy brass-and-charcoal smith-engineer with a
/// horned charcoal furnace mask, glowing molten eyes, gold-trimmed forged iron breastplate, a heavy leather smith apron,
/// forged pauldrons, a furnace backpack canister, and an escalating forge weapon in the right hand. Standard swings a
/// heavy iron slag-wrench maul; Elite adds twin symmetric smoking furnace exhaust stacks, doubled anvil-plate
/// shoulders, armored apron plates, box tassets, glowing molten gauntlets, and a twin-headed molten forge-crusher;
/// Champion erupts into a Master Forge-Lord with towering blazing volcanic chimneys, magma-cracked massive anvil
/// pauldrons, a horned molten crown-visor, a crimson-iron forge cloak, and a colossal molten crucible greathammer.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ForgeSlagArtificer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = SlagArtificerPalette(new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.32f : elite ? 1.26f : 1.20f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.001")
            .Bones(king ? 1.48f : elite ? 1.40f : 1.30f, king ? 1.14f : elite ? 1.10f : 1.06f, "spine.002", "spine.003")
            .Bones(king ? 1.18f : elite ? 1.14f : 1.10f, king ? 1.30f : elite ? 1.22f : 1.15f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.38f : elite ? 1.30f : 1.22f, king ? 1.22f : elite ? 1.18f : 1.14f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.38f : elite ? 1.30f : 1.22f, king ? 1.18f : elite ? 1.14f : 1.08f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.20f, "hand.L", "hand.R")
            .Bones(1.40f, 1.18f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.30f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        SlagArtificerPose(u);
        SlagArtificerHeadAndBody(u, elite, king);
        SlagArtificerPackAndWeapon(u, tier, elite, king);
        return u;
    }

    private static UnitBuild SlagArtificerPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#c48036", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#3c3a42", 0.12f))
        .Style(MaterialSlot.Trim, Dulled("#f4b83c", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e8a832", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#742418")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#542e22")))
        .Style(MaterialSlot.Gunmetal, Dulled("#2c2a32", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0a0e")))
        .Style(MaterialSlot.Energy, Capped("#ff7a18"))
        .Style(MaterialSlot.Lava, Ember("#ffc83a"))
        .Glow(Rgb.FromHex("#ff7a18"))
        .Backdropped(Rgb.FromHex("#28140c"));

    private static void SlagArtificerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.73f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.68f, -0.10f, 0.72f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.60f, -0.78f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.44f, -0.82f, 0.36f));
        Hands.Grip(u, "hand.L", new Vector3(-0.22f, -0.20f, 0.95f), roll: 20f);
    }

    private static void SlagArtificerHeadAndBody(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gunmetal,
                Flat = true, Dome = king ? 0.56f : 1f, Tee = false, Ridge = false, Slit = MaterialSlot.Abyss,
                Visor = 0.030f, VisorSweep = 98f, Recess = MaterialSlot.Abyss,
            },
            Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.134f), "#ff8a2a", "#fff2a8"),
            new Breastplate
            {
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Keel = null,
                Width = king ? 1.28f : elite ? 1.22f : 1.14f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = elite,
            },
            new Greaves
            {
                Plate = MaterialSlot.Plate, Trim = king ? MaterialSlot.Trim : MaterialSlot.Armor, Knee = MaterialSlot.Trim,
                Pointed = elite,
                Girth = king ? 1.24f : elite ? 1.20f : 1.14f,
                Sabatons = king ? 1.32f : elite ? 1.24f : 1.14f,
            });
        if (!elite)
        {
            u.With(
                new SmithApron { Leather = MaterialSlot.Hide, Bib = false, Width = 1.04f },
                new SmithGauntlets { Iron = MaterialSlot.Plate, Rim = MaterialSlot.Trim });
        }
        else
        {
            u.With(
                new Tabard
                {
                    Cloth = king ? MaterialSlot.Cloth : MaterialSlot.Hide, Trim = MaterialSlot.Trim,
                    Top = 1.06f, Hem = 0.56f, Sweep = 48f, Belt = null, Star = king,
                },
                new Gauntlets
                {
                    Plate = MaterialSlot.Plate, Trim = king ? MaterialSlot.Lava : MaterialSlot.Trim,
                    Size = king ? 1.28f : 1.22f, Banded = true,
                    Couter = king ? MaterialSlot.Trim : MaterialSlot.Armor, ClosedCuff = true,
                });
            // Armored brass knuckle ridge on the free left gauntlet so the fist reads boldly on Elite & Champion.
            float fs = king ? 1.12f : 1.04f;
            Matrix4x4 lhand = Matrix4x4.CreateScale(fs) * At(0.812f, 1.446f, -0.066f);
            u.Rigid("hand.L", Box(MaterialSlot.Trim, 0.032f, 0.042f, 0.090f, 0.008f), At(0.040f, 0.010f, 0f) * lhand);
        }
        SlagArtificerChestAndHorns(u, elite, king);
    }

    private static void SlagArtificerChestAndHorns(UnitBuild u, bool elite, bool king)
    {
        // Broad, lower-swept forged bull-horns framing the helm without stealing vertical headroom.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0f));
        float hw = king ? 1.38f : elite ? 1.18f : 0.98f;
        float hh = king ? 1.06f : elite ? 0.96f : 0.84f;
        Vector3[] horn = new Curve(
            new(0.098f, 0.015f, 0f), new(0.21f * hw, 0.05f * hh, 0.01f),
            new(0.28f * hw, 0.16f * hh, 0.02f), new(0.24f * hw, 0.28f * hh, 0.02f)).Path(5);
        float ht = king ? 1.30f : elite ? 1.18f : 1.06f;
        Symmetry.Pair(u, "head", Tube(king ? MaterialSlot.Trim : MaterialSlot.Armor, horn,
            [0.038f * ht, 0.034f * ht, 0.027f * ht, 0.019f * ht, 0.010f * ht], 8), Id, head);
        if (king)
        {
            u.With(new StarCrown
            {
                Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.48f, new(0, 0.024f, 0)),
                Tall = 0.145f, Gold = MaterialSlot.Trim,
            });
        }
        SlagArtificerPauldronsAndGear(u, elite, king);
    }

    private static void SlagArtificerPauldronsAndGear(UnitBuild u, bool elite, bool king)
    {
        Vector3 pOff = king ? new Vector3(0.072f, 0.024f, -0.01f)
            : elite ? new Vector3(0.058f, 0.018f, -0.01f)
            : new Vector3(0.042f, 0.012f, -0.01f);
        float pSize = king ? 1.16f : elite ? 1.06f : 0.96f;
        u.With(new AnvilPauldrons
        {
            Plate = elite ? MaterialSlot.Plate : MaterialSlot.Armor,
            Horns = MaterialSlot.Trim,
            Size = pSize,
            Double = elite,
            Offset = pOff,
        });
        Vector3 pJoint = new Vector3(0.245f, 1.515f, -0.055f) + pOff;
        Matrix4x4 pSeat = Rot(0, 0, -20f) * At(pJoint) * Matrix4x4.CreateScale(pSize, pJoint);
        if (elite)
        {
            u.Pair("shoulder.L", Box(MaterialSlot.Lava, 0.145f, 0.038f, 0.195f, 0.008f), At(0.02f, 0.132f, 0f) * pSeat);
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                    Height = king ? 1.57f : 1.54f, Flare = king ? 1.14f : 1.08f, Sweep = 142f,
                },
                new Rerebraces { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim },
                new BoxTassets
                {
                    Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim,
                    Lames = king ? 3 : 2,
                    Width = king ? 1.10f : 1.04f,
                    Offset = 0.016f,
                });
        }
        if (king)
        {
            u.Pair("shoulder.L", Spike(MaterialSlot.Trim, 0.040f, 0.15f, 5).Moved(Rot(0, 0, -24f)), At(0.06f, 0.195f, 0f) * pSeat);
            u.Pair("shoulder.L", Spike(MaterialSlot.Armor, 0.034f, 0.12f, 5).Moved(Rot(0, 0, -52f)), At(0.14f, 0.145f, 0f) * pSeat);
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.18f, Flare = 1.72f, BackOffset = 0.055f,
            });
        }
    }

    private static void SlagArtificerPackAndWeapon(UnitBuild u, Tier tier, bool elite, bool king)
    {
        if (!elite)
        {
            u.With(new FurnacePack
            {
                Back = new(0, 1.4f, -0.21f), Size = 1.00f, Stack = 0.26f,
                Body = MaterialSlot.Plate, Hoops = MaterialSlot.Trim, Embers = MaterialSlot.Lava,
                Pipe = MaterialSlot.Gunmetal, Straps = MaterialSlot.Plate, Lid = MaterialSlot.Armor,
            });
        }
        else
        {
            // Stout volcanic furnace manifold: roaring twin stacks at Elite -> quad angled stacks at Champion,
            // hugging the athletic torso cleanly.
            Matrix4x4 back = Symmetry.ChestFrame(u, 1.46f, -0.22f, "spine.003");
            u.Rigid("spine.003", Box(MaterialSlot.Plate, 0.42f, 0.36f, 0.20f, 0.022f), back);
            u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.44f, 0.060f, 0.22f, 0.012f), At(0f, 0.18f, 0f) * back);
            u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.44f, 0.036f, 0.22f, 0.008f), At(0f, -0.02f, 0f) * back);
            SlagChimney(u, back, new(0.26f, 0.38f, king ? 0.38f : 0.36f), king ? 0.056f : 0.052f,
                king ? 0.19f : 0.17f, king ? MaterialSlot.Lava : MaterialSlot.Energy);
            if (king)
            {
                SlagChimney(u, back, new(0.35f, 0.52f, 0.32f), 0.048f, 0.16f, MaterialSlot.Energy);
            }
        }
        SlagArtificerWeapon(u, tier);
    }

    private static void SlagChimney(
        UnitBuild u, Matrix4x4 back, Vector3 span, float r, float flameH, MaterialSlot flameMat)
    {
        float x0 = span.X, x1 = span.Y, h = span.Z;
        Vector3[] flue = [new(x0, 0.02f, 0f), new((x0 + x1) * 0.5f, 0.02f + (h * 0.52f), 0f), new(x1, 0.02f + h, 0f)];
        Vector3 dir = Vector3.Normalize(new Vector3(x1 - x0, h, 0f));
        Symmetry.Pair(u, "spine.003", [
            Tube(MaterialSlot.Gunmetal, flue, [r * 1.18f, r, r * 0.94f], 10),
            Cyl(MaterialSlot.Trim, r * 1.28f, 0.050f, 10).Moved(At(x1, h - 0.01f, 0f)),
            Cyl(MaterialSlot.Lava, r * 0.88f, 0.028f, 10).Moved(At(x1, h + 0.02f, 0f)),
            Flame(flameMat, new(x1, h + 0.02f, 0f), dir, Vector3.UnitZ, flameH, r * 1.32f),
            Flame(MaterialSlot.Lava, new(x1, h + 0.03f, 0.01f), dir, Vector3.UnitZ, flameH * 0.62f, r * 0.72f),
        ], Id, back);
    }

    private static void SlagArtificerWeapon(UnitBuild u, Tier tier)
    {
        if (tier == Tier.Standard)
        {
            u.With(new Wrench
            {
                Hand = "hand.R", Aim = new Vector3(-0.24f, 0.95f, 0.12f), Jaw = 0.160f, Mouth = -26f,
                Facing = ScreenPlane.Toward(u), Metal = MaterialSlot.Plate,
                Band = MaterialSlot.Trim, Poll = MaterialSlot.Lava,
            });
            return;
        }
        if (tier == Tier.Elite)
        {
            u.With(new FoundryMaul
            {
                Hand = "hand.R", Aim = new Vector3(-0.30f, 0.94f, 0.16f), Strike = new Vector3(-1f, 0f, 0.16f),
                Haft = 0.74f, Head = 0.44f, Metal = MaterialSlot.Plate,
                Seams = MaterialSlot.Lava, Bands = MaterialSlot.Trim, Banded = true, Molten = true,
            });
            return;
        }
        SlagCrucibleGreathammer(u);
    }

    private static void SlagCrucibleGreathammer(UnitBuild u)
    {
        // T3: COLOSSAL Molten Crucible Greathammer with massive glowing magma-core head and iron forge-spikes
        // (compact haft so the juggernaut body stays huge in frame).
        const float Haft = 0.56f;
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", new(-0.32f, 0.93f, 0.16f)),
            ScreenPlane.Toward(u));
        Vector3[] shaft = [new(0, -0.28f, 0), new(0, -0.08f, 0), new(0, -0.055f, 0), new(0, 0.055f, 0), new(0, 0.09f, 0), new(0, Haft, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, shaft, [0.028f, 0.028f, 0.016f, 0.016f, 0.028f, 0.032f], 8), fist);
        u.Rigid("hand.R", Ball(MaterialSlot.Trim, 0.044f, 8), At(0f, -0.29f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.046f, 0.048f, 10), At(0f, 0.12f, 0f) * fist);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.56f, 0.34f, 0.28f, 0.026f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Lava, 0.30f, 0.20f, 0.305f, 0.014f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Energy, 0.18f, 0.12f, 0.32f, 0.010f), head);
        foreach (float x in new[] { -0.22f, 0.22f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Trim, 0.068f, 0.38f, 0.32f, 0.014f), At(x, 0f, 0f) * head);
            u.Rigid("hand.R", Spike(MaterialSlot.Armor, 0.065f, 0.15f, 6).Moved(Rot(0, 0, x < 0f ? 90f : -90f)),
                At(x + (x < 0f ? -0.06f : 0.06f), 0f, 0f) * head);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.058f, 0.19f, 6), At(0f, 0.17f, 0f) * head);
    }
}
