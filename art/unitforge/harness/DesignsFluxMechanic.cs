using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Flux Mechanic (<c>neutral_flux_mechanic</c>, Neutral): a colorful, charismatic battlefield field engineer in
/// weathered navy-teal work coveralls under a dark steel-and-leather utility cuirass with hazard-ochre pauldrons,
/// brass trim, rugged tool belt, heavy steel-toed greaves, an ochre engineer visor-helm with glowing cyan optics,
/// a twin-coil glowing flux backpack with telemetry mast, a massive powered Flux Wrench planted on the left, and
/// an arc-welder torch in the right fist. Elite reinforces the helm with brass ear-comm pods and an armored brow,
/// upgrades the lamed ochre-and-brass pauldrons, adds gunmetal box tassets and a hammer-poll on the Flux Wrench;
/// Champion crowns the helm with a master mechanist crest, flies a navy-and-ochre pennant from the telemetry mast,
/// drapes a work mantle, and supercharges the Arc-Spanner and welder with twin glowing flux rings.
/// </summary>
public static partial class Designs
{
    private static UnitBuild FluxMechanic(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.14f : elite ? 1.07f : 1f;
        var u = FluxMechanicPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.08f, 1.08f)
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.20f, "shoulder.L", "shoulder.R")
            .Bones(1.14f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.16f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.00f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        MechanicPose(u);
        AttachMechanicHelm(u, elite, king);
        AttachMechanicArmourAndPack(u, girth, elite, king);
        AttachMechanicTools(u, tier, elite, king);
        return u;
    }

    private static UnitBuild FluxMechanicPalette(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2a4658")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#884a24")))
        .Style(MaterialSlot.Armor, TwoTone.Of("#ca8428", 0.10f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#bcc2c8", 0.09f, 0.04f))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#323842")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#eab848")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#f5ca5c")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e141c")))
        .Style(MaterialSlot.Energy, Capped("#38dcff"))
        .Glow(Rgb.FromHex("#38dcff"))
        .Backdropped(Rgb.FromHex("#18202a"));

    private static void MechanicPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.72f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.50f, -0.72f, 0.44f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.68f, -0.68f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.56f, 0.12f, 0.80f));
        Hands.Curl(u, "hand.R", 65f);
    }

    private static void AttachMechanicHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Armor,
            Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
            Hem = MaterialSlot.Gunmetal,
            Flat = false,
            Dome = 0.88f,
            Drop = elite ? 0.90f : 0.82f,
            Flare = 0.08f,
            Ridge = elite,
            Brow = elite ? 0.015f : 0.012f,
            Tee = false,
            Visor = 0.038f,
            VisorSweep = 112f,
            Slit = MaterialSlot.Abyss,
            Recess = MaterialSlot.Abyss,
            Glare = ("#38dcff", "#ecffff"),
            Squared = true,
        });

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f), 0.005f);
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Gunmetal, 0.034f, 0.056f, 10).Moved(Rot(0f, 0f, 90f) * At(0.118f, -0.004f, 0f)),
            Cyl(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.024f, 0.066f, 10)
                .Moved(Rot(0f, 0f, 90f) * At(0.122f, -0.004f, 0f)),
        ], Id, head);

        if (king)
        {
            u.With(new BladeCrest { Crown = new(0f, 1.85f, 0.003f), Metal = MaterialSlot.Gold, Height = 0.15f });
        }
    }

    private static void AttachMechanicArmourAndPack(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new Cuirass { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Width = 1.06f, Depth = 1.00f,
                Belt = null },
            new ToolBelt { Belt = MaterialSlot.Hide, Buckle = MaterialSlot.Trim, Iron = MaterialSlot.Plate },
            new BoxTassets { Plate = elite ? MaterialSlot.Gunmetal : MaterialSlot.Hide, Edge = MaterialSlot.Trim,
                Belt = MaterialSlot.Hide, Lames = king ? 3 : elite ? 2 : 1, Width = 1.06f },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.18f : elite ? 1.06f : 0.90f,
                Offset = new Vector3(0.02f, 0.01f, 0.01f) },
            new Gauntlets { Sides = Sides.Both, Plate = elite ? MaterialSlot.Armor : MaterialSlot.Hide,
                Trim = MaterialSlot.Trim, Size = elite ? 1.10f : 1.02f, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = elite, Sabatons = elite ? 1.20f : 1.12f, Girth = 1.14f });

        // High-contrast ochre & brass diagnostic flux-gauge badge mounted proudly on the dark steel cuirass.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.235f + ((girth - 1f) * 0.16f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.19f, 0.15f, 0.036f, 0.012f), chest);
        u.Rigid("spine.002", Cyl(MaterialSlot.Trim, 0.054f, 0.042f, 12).Moved(Rot(90f)), chest);
        u.Rigid("spine.002", Ball(MaterialSlot.Energy, 0.042f, 10), At(0f, 0f, 0.018f) * chest);

        AttachMechanicFluxPack(u, elite, king);
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.32f, Flare = 1.72f });
        }
    }

    private static void AttachMechanicFluxPack(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.40f, -0.15f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.32f, 0.32f, 0.14f, 0.020f), At(0f, -0.02f, -0.02f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.34f, 0.07f, 0.16f, 0.012f), At(0f, 0.12f, -0.02f) * back);

        float coilH = king ? 0.34f : elite ? 0.30f : 0.26f;
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Plate, 0.046f, coilH, 10).Moved(At(0.21f, 0.08f, -0.02f)),
            Cyl(MaterialSlot.Energy, 0.050f, coilH * 0.48f, 10).Moved(At(0.21f, 0.08f, -0.02f)),
            Cyl(MaterialSlot.Trim, 0.052f, 0.026f, 10).Moved(At(0.21f, 0.08f + (coilH * 0.45f), -0.02f)),
        ], Id, back);

        float mastH = king ? 0.56f : elite ? 0.50f : 0.44f;
        Matrix4x4 mast = At(0.24f, 0.14f, -0.02f) * back;
        u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.018f, mastH, 8), At(0f, mastH * 0.5f, 0f) * mast);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, 0.036f, 8), At(0f, mastH + 0.02f, 0f) * mast);
        if (!king) return;

        u.Rigid("spine.003", Cyl(MaterialSlot.Gold, 0.018f, 0.28f, 8).Moved(Rot(0f, 0f, 90f)),
            At(0.14f, mastH - 0.06f, 0f) * mast);
        Vector2[] flag = [V(0f, 0f), V(0.26f, 0f), V(0.26f, -0.26f), V(0.13f, -0.20f), V(0f, -0.26f)];
        u.Rigid("spine.003", Slab(MaterialSlot.Cloth, 0.016f, 0.004f, flag), At(0.01f, mastH - 0.08f, 0f) * mast);
        u.Rigid("spine.003", Ball(MaterialSlot.Armor, 0.044f, 8), At(0.13f, mastH - 0.18f, 0.012f) * mast);
    }

    private static void AttachMechanicTools(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new Wrench
        {
            Hand = "hand.L",
            Aim = new Vector3(0.24f, 0.96f, 0.08f),
            Facing = ScreenPlane.Toward(u),
            Jaw = king ? 0.165f : elite ? 0.145f : 0.125f,
            Mouth = 26f,
            Metal = MaterialSlot.Plate,
            Band = MaterialSlot.Trim,
            Poll = elite ? (king ? MaterialSlot.Gold : MaterialSlot.Armor) : null,
        });

        Matrix4x4 wrenchGrip = Hands.Grip(u, "hand.L", new Vector3(0.24f, 0.96f, 0.08f));
        float jawR = king ? 0.165f : elite ? 0.145f : 0.125f;
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.044f + (0.010f * (int)tier), 10),
            At(0f, 0.065f + (jawR * 1.15f), 0.016f) * wrenchGrip);

        Matrix4x4 torch = Hands.Grip(u, "hand.R", new Vector3(-0.46f, 0.84f, 0.24f));
        float len = king ? 0.44f : elite ? 0.36f : 0.28f;
        u.Rigid("hand.R", Cyl(MaterialSlot.Gunmetal, 0.026f, len, 10), At(0f, len * 0.40f, 0f) * torch);
        u.Rigid("hand.R", Cyl(MaterialSlot.Armor, 0.050f, 0.11f, 10), At(0f, len * 0.56f, 0f) * torch);
        u.Rigid("hand.R", Torus.Of(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.056f, 0.014f, 14, 6),
            At(0f, len * 0.78f, 0f) * torch);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, king ? 0.064f : elite ? 0.052f : 0.042f, 10),
            At(0f, len * 0.94f, 0f) * torch);
        if (king)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Energy, 0.084f, 0.014f, 14, 6), At(0f, len * 0.92f, 0f) * torch);
        }
    }
}
