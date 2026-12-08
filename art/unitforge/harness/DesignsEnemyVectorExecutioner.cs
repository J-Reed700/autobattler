using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chrono-Vector Executioner (<c>enemy_vector_executioner</c>): a heavy syndicate juggernaut-slayer clad in dark-steel
/// and gold plate with an imposing horned electric-cyan dread-helm, high armored gorget collar, dead-centered chest
/// core emblem, broad layered pauldrons, heavy dark battle-cape at Champion tier, and a colossal energized executioner
/// greatsword. Standard fields clean heavy plate, curved steel horns, a centered gold chest crest, and a heavy steel
/// executioner blade; Elite broadens with 2-lame pauldrons, rerebraces, box tassets, dead-centered cyan chest core,
/// larger swept horns, and a banded energized greatsword; Champion ascends to an Apex Dread-Executioner with towering
/// steel great-horns and blade crest, massive 3-lame pauldrons, sweeping dark-and-gold battle-cape, and a winged
/// hyper-charged executioner greatsword — completely uncluttered by dorsal pipes or engines.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorExecutioner(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float torsoW = champion ? 1.24f : elite ? 1.14f : 1.04f;
        float limbW = champion ? 1.20f : elite ? 1.12f : 1.04f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, "neck")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(torsoW, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(champion ? 1.16f : elite ? 1.10f : 1.04f, champion ? 1.28f : elite ? 1.18f : 1.06f,
                "shoulder.L", "shoulder.R")
            .Bones(limbW, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(limbW, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.18f, 1.18f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled((champion ? 1.12f : elite ? 1.10f : 1.08f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        VectorExecutionerPose(u, elite, champion);
        AttachVectorExecutionerKit(u, tier, elite, champion);
        return u;
    }

    private static FaceSet ExecutionerVisorEyes()
    {
        var ink = Stamp.Palette(('k', "#080e14"), ('G', "#e4ffff"), ('g', "#38f2ff"));
        Stamp visor = Stamp.Mirrored(ink, 0, "gGk");
        return new FaceSet([new FaceMark(new Vector3(0f, 1.695f, 0.12f), Vector3.UnitZ, visor, Small: visor,
            Skin: MaterialSlot.Armor, Reach: 0.14f)]);
    }

    private static void VectorExecutionerPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float spread = champion ? 0.64f : elite ? 0.60f : 0.56f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-spread, -0.76f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, -0.04f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(spread + 0.04f, -0.76f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.62f, -0.14f, 0.76f));
        Hands.Curl(u, "hand.L", 76f);
    }

    private static void AttachVectorExecutionerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new CyberHelm { Armor = MaterialSlot.Armor, Plate = MaterialSlot.Gunmetal, Crest = true, Accent = MaterialSlot.Trim },
            ExecutionerVisorEyes(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = champion ? 1.24f : elite ? 1.14f : 1.06f,
                Keel = null, BoldCollar = elite, Plackart = MaterialSlot.Gunmetal, PlackartTrim = true,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1,
                Size = champion ? 1.26f : elite ? 1.12f : 0.94f, Tip = 34f,
                Offset = champion ? new(0.052f, 0.016f, -0.006f) : elite ? new(0.032f, 0.010f, -0.004f) : new(0.010f, 0.004f, 0f),
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Size = champion ? 1.18f : elite ? 1.10f : 1.00f, Banded = false, ClosedCuff = true },
            new Tassets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Size = champion ? 1.02f : elite ? 0.96f : 0.92f, Tabard = MaterialSlot.Cloth },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = champion ? MaterialSlot.Trim : MaterialSlot.Plate, Pointed = true, Sabatons = champion ? 1.28f : elite ? 1.18f : 1f });

        AttachExecutionerHorns(u, elite, champion);
        AttachExecutionerCoreAndArmor(u, elite, champion);
        AttachExecutionerGreatsword(u, tier);
    }

    private static void AttachExecutionerHorns(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0f));
        float h = champion ? 1.38f : elite ? 1.14f : 0.86f;
        float r = champion ? 1.26f : elite ? 1.08f : 0.92f;
        Vector3[] horn = new Curve(
            new(0.085f, 0.02f, 0.01f), new(0.19f * h, 0.10f * h, 0f),
            new(0.27f * h, 0.25f * h, -0.02f), new(0.18f * h, 0.37f * h, -0.02f)).Path(6);
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Plate, horn,
                [0.032f * r, 0.028f * r, 0.024f * r, 0.018f * r, 0.013f * r, 0.008f * r], 6),
            Ball(MaterialSlot.Trim, 0.030f * r, 6).Moved(At(horn[0])),
        ], Id, head);
    }

    private static void AttachExecutionerCoreAndArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(new HighCollar
        {
            Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim,
            Height = champion ? 1.64f : elite ? 1.57f : 1.51f,
            Flare = champion ? 1.24f : elite ? 1.14f : 1.06f,
            Width = champion ? 1.20f : elite ? 1.10f : 1.04f,
        });

        Matrix4x4 chest = VectorChestFrame(u, 1.34f, champion ? 0.222f : elite ? 0.202f : 0.188f);
        float cw = champion ? 0.118f : elite ? 0.094f : 0.068f;
        u.Rigid("spine.002", Slab(MaterialSlot.Trim, 0.034f, 0.005f,
            [V(0f, cw * 1.10f), V(cw, cw * 0.35f), V(cw * 0.65f, -cw * 1.05f), V(-cw * 0.65f, -cw * 1.05f), V(-cw, cw * 0.35f)]), chest);
        u.Rigid("spine.002", Slab(elite ? MaterialSlot.Abyss : MaterialSlot.Gunmetal, 0.040f, 0.004f,
            [V(0f, cw * 0.80f), V(cw * 0.72f, cw * 0.24f), V(cw * 0.46f, -cw * 0.74f), V(-cw * 0.46f, -cw * 0.74f), V(-cw * 0.72f, cw * 0.24f)]), chest);
        if (!elite) return;

        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.046f, 0.004f,
            [V(0f, cw * 0.56f), V(cw * 0.48f, cw * 0.16f), V(cw * 0.30f, -cw * 0.50f), V(-cw * 0.30f, -cw * 0.50f), V(-cw * 0.48f, cw * 0.16f)]), chest);
        u.With(
            new Rerebraces { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Gunmetal, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1, Width = champion ? 1.06f : 0.98f });
        if (!champion) return;
        u.With(
            new VectorCrest { Metal = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Height = 0.22f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.20f, Torn = true, Flare = 2.02f, Panels = 2, BackOffset = 0.04f });
    }

    private static void AttachExecutionerGreatsword(UnitBuild u, Tier tier)
    {
        Vector3 aim = tier == Tier.Champion ? new(-0.52f, 0.84f, 0.20f) : new(-0.48f, 0.86f, 0.20f);
        u.With(ExecutionerWedgeBlade(tier, aim));
        if (tier != Tier.Champion) return;

        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.Normalize(aim)),
            new Vector3(0.25f, 0.2f, 0.95f));
        Vector2[] fang = [V(0.11f, 0.08f), V(0.24f, 0.16f), V(0.19f, 0.26f), V(0.10f, 0.14f)];
        Vector2[] edgeGlow = [V(-0.146f, 0.24f), V(-0.166f, 0.98f), V(-0.110f, 1.16f), V(-0.106f, 0.96f), V(-0.100f, 0.24f)];
        foreach (float s in new[] { 1f, -1f })
        {
            Vector2[] f = s < 0f ? [.. fang.Select(p => V(-p.X, p.Y)).Reverse()] : fang;
            u.Rigid("hand.R", Slab(MaterialSlot.Trim, 0.036f, 0.005f, f), grip);
        }
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.022f, 0.004f, edgeGlow), grip);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.044f, 8), At(0f, 0.11f, 0.018f) * grip);
    }

    private static WedgeGreatsword ExecutionerWedgeBlade(Tier tier, Vector3 aim) => tier switch
    {
        Tier.Standard => new WedgeGreatsword { Hand = "hand.R", Aim = aim, Length = 0.84f, TipWidth = 0.105f, Banded = false, Energised = false, Blade = MaterialSlot.Plate, Stripe = MaterialSlot.Gunmetal, Guard = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal },
        Tier.Elite => new WedgeGreatsword { Hand = "hand.R", Aim = aim, Length = 0.94f, TipWidth = 0.126f, Banded = true, Energised = true, Blade = MaterialSlot.Plate, Stripe = MaterialSlot.Lava, Guard = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal },
        _ => new WedgeGreatsword { Hand = "hand.R", Aim = aim, Length = 1.02f, TipWidth = 0.146f, Banded = true, Energised = true, Blade = MaterialSlot.Armor, Stripe = MaterialSlot.Lava, Guard = MaterialSlot.Trim, Edge = MaterialSlot.Energy, Haft = MaterialSlot.Gunmetal },
    };
}
