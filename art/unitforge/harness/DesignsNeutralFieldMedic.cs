using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Field Medic (<c>neutral_field_medic</c>, Neutral): a crisp sci-fi tactical combat medic in fitted ceramic-white
/// and clinical-teal armored tunic/cuirass bearing a crimson medical cross emblem, layered teal box tassets over a
/// white tabard, tactical shoulder pauldrons and full armored greaves, a sculpted white-and-teal medic visor-helm
/// with glowing bio-emerald optics and forehead cross badge, a compact back med-pack with symmetric glowing emerald
/// serum canisters, a substantial Bio-Injector Staff in the right hand, and a pressurized bio-serum canister in the
/// left. Elite expands the lamed shoulder armor and teal field mantle, adds swept helm ear-fins, twin larger
/// cryo-serum pack tanks, and upgrades to a heavy three-pronged Bio-Emitter Staff; Champion crowns the helm with a
/// tactical medic crest, projects a screen-aligned bio-emerald triage halo behind the shoulders, and wields a
/// gilded Master Triage Emitter Staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralFieldMedic(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.12f : elite ? 1.06f : 1f;
        var u = FieldMedicPalette(new UnitBuild(Ual, UnitFaction.Neutral))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.08f, 1.08f)
            .Bones(1.12f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, 1.20f, "shoulder.L", "shoulder.R")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.16f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.00f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        FieldMedicPose(u);
        AttachFieldMedicHelm(u, elite, king);
        AttachFieldMedicArmourAndPack(u, girth, elite, king);
        AttachFieldMedicWeapons(u, tier, elite, king);
        return u;
    }

    private static UnitBuild FieldMedicPalette(UnitBuild u) => u
        .Style(MaterialSlot.Plate, TwoTone.Of("#e4eaee", 0.10f, 0.04f))
        .Style(MaterialSlot.Armor, TwoTone.Of("#1f7e82", 0.10f, 0.04f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#24303c")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#36404c")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#2c3642")))
        .Style(MaterialSlot.Crystal, TwoTone.Of("#d83838", 0.10f, 0.04f))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#deb254")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#ecc05e")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a1216")))
        .Style(MaterialSlot.Energy, Capped("#30f498"))
        .Glow(Rgb.FromHex("#30f498"))
        .Backdropped(Rgb.FromHex("#102224"));

    private static void FieldMedicPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.72f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.50f, 0.14f, 0.84f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.68f, -0.70f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.66f, -0.10f, 0.72f));
    }

    private static void AttachFieldMedicHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gunmetal,
            Flat = false, Dome = 0.88f, Drop = 0.88f, Flare = 0.14f, Ridge = true,
            Brow = elite ? 0.015f : 0.011f, Tee = false, Visor = 0.038f, VisorSweep = 116f,
            Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            Glare = ("#30f498", "#ecfff6"), Squared = true,
        });

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f), 0.005f);
        u.Rigid("head", Box(MaterialSlot.Crystal, 0.022f, 0.056f, 0.026f, 0.004f), At(0f, 0.088f, 0.098f) * head);
        u.Rigid("head", Box(MaterialSlot.Crystal, 0.056f, 0.022f, 0.026f, 0.004f), At(0f, 0.088f, 0.098f) * head);
        Symmetry.Pair(u, "head", [
            Box(MaterialSlot.Armor, 0.032f, 0.072f, 0.068f, 0.010f).Moved(At(0.118f, -0.006f, -0.006f)),
            Cyl(MaterialSlot.Gunmetal, 0.022f, 0.044f, 8).Moved(Rot(0f, 0f, 90f) * At(0.128f, -0.006f, -0.006f)),
        ], Id, head);

        if (elite)
        {
            Vector2[] fin = [V(0.112f, 0.02f), V(0.155f, 0.05f), V(0.148f, 0.14f), V(0.110f, 0.10f)];
            Symmetry.Pair(u, "head", Slab(MaterialSlot.Armor, 0.028f, 0.006f, fin), Id, head);
        }
        if (king)
        {
            u.With(new BladeCrest { Crown = new(0f, 1.85f, 0.003f), Metal = MaterialSlot.Armor, Height = 0.15f });
        }
    }

    private static void AttachFieldMedicArmourAndPack(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new Cuirass { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Width = 1.04f, Depth = 0.98f,
                Belt = MaterialSlot.Gunmetal },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Plate, Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 2 : 1, Width = 1.04f },
            new Tabard { Top = 1.04f, Hem = 0.40f, Sweep = 46f, Cloth = MaterialSlot.Plate,
                Trim = MaterialSlot.Armor, Belt = null },
            new PlatePauldrons { Plate = MaterialSlot.Plate, Trim = king ? MaterialSlot.Gold : MaterialSlot.Armor,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.18f : elite ? 1.06f : 0.92f,
                Offset = new Vector3(0.02f, 0.01f, 0.01f) },
            new Gauntlets { Sides = Sides.Both, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Armor,
                Size = elite ? 1.08f : 1.00f, ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Knee = MaterialSlot.Armor,
                Pointed = elite, Sabatons = elite ? 1.22f : 1.12f, Girth = 1.14f });

        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.228f + ((girth - 1f) * 0.16f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.16f, 0.15f, 0.026f, 0.010f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Crystal, 0.044f, 0.118f, 0.038f, 0.006f), At(0f, 0f, 0.008f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Crystal, 0.118f, 0.044f, 0.038f, 0.006f), At(0f, 0f, 0.008f) * chest);

        AttachFieldMedicPack(u, elite, king);
        if (elite)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Armor,
                Trim = king ? MaterialSlot.Gold : MaterialSlot.Plate,
                Collar = false,
                Hem = king ? 0.24f : 0.36f,
                Flare = king ? 1.88f : 1.50f,
            });
        }
    }

    private static void AttachFieldMedicPack(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.40f, -0.15f);
        u.Rigid("spine.003", Box(MaterialSlot.Plate, 0.30f, 0.32f, 0.14f, 0.020f), At(0f, -0.02f, -0.02f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.32f, 0.07f, 0.16f, 0.012f), At(0f, 0.12f, -0.02f) * back);

        float tankH = king ? 0.34f : elite ? 0.28f : 0.22f;
        float tankR = elite ? 0.048f : 0.040f;
        Symmetry.Pair(u, "spine.003", [
            Cyl(MaterialSlot.Plate, tankR, tankH, 10).Moved(At(0.20f, 0.08f, -0.02f)),
            Cyl(MaterialSlot.Energy, tankR + 0.004f, tankH * 0.54f, 10).Moved(At(0.20f, 0.08f, -0.02f)),
            Cyl(MaterialSlot.Armor, tankR + 0.006f, 0.028f, 10).Moved(At(0.20f, 0.08f + (tankH * 0.45f), -0.02f)),
        ], Id, back);

        if (!king) return;
        Matrix4x4 halo = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.66f, 0f), 0.16f);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Energy, 0.34f, 0.022f, 26, 7).Moved(Rot(90f)), halo);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Armor, 0.29f, 0.016f, 24, 6).Moved(Rot(90f)), At(0f, 0f, -0.01f) * halo);
    }

    private static void AttachFieldMedicWeapons(UnitBuild u, Tier tier, bool elite, bool king)
    {
        if (tier == Tier.Standard)
        {
            Matrix4x4 grip = Hands.Grip(u, "hand.R", new Vector3(-0.26f, 0.94f, 0.18f));
            u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -0.44f, 0f), new(0f, 0.38f, 0f)],
                [0.022f, 0.022f], 8), grip);
            u.Rigid("hand.R", Cyl(MaterialSlot.Plate, 0.048f, 0.10f, 10), At(0f, 0.34f, 0f) * grip);
            u.Rigid("hand.R", Cyl(MaterialSlot.Energy, 0.040f, 0.18f, 10), At(0f, 0.46f, 0f) * grip);
            u.Rigid("hand.R", Cyl(MaterialSlot.Armor, 0.052f, 0.044f, 10), At(0f, 0.56f, 0f) * grip);
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.054f, 10), At(0f, 0.62f, 0f) * grip);
        }
        else
        {
            u.With(new SiphonClaw
            {
                Hand = "hand.R",
                Aim = new(-0.26f, 0.94f, 0.18f),
                ShaftBelow = king ? 0.54f : 0.46f,
                ShaftAbove = king ? 0.42f : 0.34f,
                ProngLength = king ? 0.28f : 0.22f,
                Size = king ? 1.24f : 1.10f,
                Haft = MaterialSlot.Gunmetal,
                Collar = MaterialSlot.Plate,
                Prongs = king ? MaterialSlot.Gold : MaterialSlot.Armor,
                Core = MaterialSlot.Energy,
            });
        }

        Matrix4x4 pod = Hands.Grip(u, "hand.L", new Vector3(0.28f, 0.92f, 0.20f));
        float h = king ? 0.28f : elite ? 0.24f : 0.20f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Plate, 0.052f, h, 10), At(0f, 0.04f, 0f) * pod);
        u.Rigid("hand.L", Cyl(MaterialSlot.Energy, 0.056f, h * 0.50f, 10), At(0f, 0.04f, 0f) * pod);
        u.Rigid("hand.L", Cyl(MaterialSlot.Armor, 0.060f, 0.036f, 10), At(0f, (h * 0.5f) + 0.04f, 0f) * pod);
        u.Rigid("hand.L", Cyl(MaterialSlot.Armor, 0.060f, 0.036f, 10), At(0f, (-h * 0.5f) + 0.04f, 0f) * pod);
    }
}
