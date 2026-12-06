using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Field Medic (<c>neutral_field_medic</c>, Neutral Common Skirmisher): a tactical combat medic in white-and-teal
/// field armour over dark slate fatigues, wearing a visor-goggle medical helmet with glowing teal lenses, a boxy
/// white-and-teal med-pack on the back with glowing triage vials, a restorative emitter staff/injector held in the
/// right fist, and a compact glowing triage canister in the left fist. Elite adds a reinforced flak vest, teal-rimmed
/// dome pauldrons, armoured shin guards, dual cryo-med pack tanks, and upgrades the emitter into a three-pronged
/// restorative staff; Champion adds a bright teal triage halo over the pack, twin shoulder emitter pylons, a wide
/// white-and-teal field mantle cloak, and a gilded heavy restorative emitter staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralFieldMedic(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.12f : elite ? 1.06f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.02f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1.24f, "shoulder.L", "shoulder.R")
            .Bones(1.04f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.10f, 1.10f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Plate, TwoTone.Of("#dce2e6", 0.08f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#2c8e8a", 0.09f, 0.05f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#36404c")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#444c58")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4c5664")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#d4a44c")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e161a")))
            .Style(MaterialSlot.Energy, Capped("#3ef0dc"))
            .Glow(Rgb.FromHex("#3ef0dc"))
            .Backdropped(Rgb.FromHex("#122226"))
            .Scaled(0.96f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        FieldMedicPose(u);
        AttachFieldMedicKit(u, tier, elite, champion);
        return u;
    }

    private static void FieldMedicPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.44f, 0.12f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.42f, -0.18f, 0.88f));
    }

    private static void AttachFieldMedicKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new RespiratorHelm
            {
                Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Opening = MaterialSlot.Abyss, Filters = false, Ridge = elite,
            },
            Faces.MedicGoggles(),
            new ToolBelt { Belt = MaterialSlot.Hide, Buckle = MaterialSlot.Armor, Iron = MaterialSlot.Plate },
            new FlakVest
            {
                Girth = elite ? 1.08f : 1.0f, Pouches = true, Belt = false,
                Vest = MaterialSlot.Plate, Gear = MaterialSlot.Armor, Armor = MaterialSlot.Armor,
            },
            new LimbPlate { Span = new(0.45f, 1.02f), Radii = new(0.068f, 0.060f), Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor });

        AttachMedicPack(u, elite, champion);
        AttachMedicEmitter(u, tier, elite, champion);
        AttachMedicCanister(u, elite);
        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Plate, Size = champion ? 1.12f : 1.0f },
                new ShinGuards { Plate = MaterialSlot.Plate, Works = MaterialSlot.Gunmetal, Knees = MaterialSlot.Armor, Girth = 1.14f });
        }
        if (champion)
        {
            u.With(
                new BladeCrest { Crown = new(0f, 1.85f, 0.004f), Metal = MaterialSlot.Armor, Height = 0.16f },
                new Cape { Cloth = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Hem = 0.34f, Flare = 1.95f });
        }
    }

    private static void AttachMedicPack(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.38f, -0.14f);
        u.Rigid("spine.003", Box(MaterialSlot.Plate, 0.28f, 0.34f, 0.16f, 0.022f), At(0f, 0f, -0.05f) * back);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.30f, 0.06f, 0.18f, 0.010f), At(0f, 0.14f, -0.05f) * back);
        u.Rigid("spine.003", Cyl(MaterialSlot.Energy, 0.042f, 0.22f, 10), At(0.16f, 0.04f, -0.04f) * back);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Plate, 0.058f, 0.34f, 10), At(0.18f, 0.08f, -0.04f), back);
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Energy, 0.048f, 0.14f, 10), At(0.18f, 0.26f, -0.04f), back);
        }
        if (champion)
        {
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Armor, 0.08f, 0.28f, 0.10f, 0.014f),
                Rot(0f, 0f, -18f) * At(0.24f, 0.24f, -0.04f), back);
            u.Rigid("spine.003", Torus.Of(MaterialSlot.Energy, 0.28f, 0.024f, 20, 8).Moved(Rot(90f)),
                At(0f, 0.32f, -0.06f) * back);
        }
    }

    private static void AttachMedicEmitter(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        if (tier == Tier.Standard)
        {
            Matrix4x4 grip = Hands.Grip(u, "hand.R", new Vector3(-0.34f, 0.92f, 0.20f));
            u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -0.22f, 0f), new(0f, 0.32f, 0f)],
                [0.022f, 0.016f], 8), grip);
            u.Rigid("hand.R", Cyl(MaterialSlot.Plate, 0.046f, 0.10f, 10), At(0f, 0.36f, 0f) * grip);
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.052f, 10), At(0f, 0.44f, 0f) * grip);
            return;
        }
        u.With(new SiphonClaw
        {
            Hand = "hand.R", Aim = new(-0.30f, 0.94f, 0.18f),
            ShaftBelow = champion ? 0.56f : 0.44f, ShaftAbove = champion ? 0.34f : 0.26f,
            ProngLength = champion ? 0.26f : 0.20f, Size = champion ? 1.18f : 1.04f,
            Haft = MaterialSlot.Gunmetal, Collar = MaterialSlot.Plate,
            Prongs = champion ? MaterialSlot.Trim : MaterialSlot.Armor, Core = MaterialSlot.Energy,
        });
    }

    private static void AttachMedicCanister(UnitBuild u, bool elite)
    {
        Matrix4x4 grip = Hands.Grip(u, "hand.L", new Vector3(0.24f, 0.94f, 0.22f));
        float h = elite ? 0.24f : 0.18f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Plate, 0.052f, h, 10), At(0f, 0.04f, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Energy, 0.056f, h * 0.48f, 10), At(0f, 0.04f, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Armor, 0.058f, 0.036f, 10), At(0f, (h * 0.5f) + 0.04f, 0f) * grip);
        u.Rigid("hand.L", Cyl(MaterialSlot.Armor, 0.058f, 0.036f, 10), At(0f, (-h * 0.5f) + 0.04f, 0f) * grip);
    }
}
