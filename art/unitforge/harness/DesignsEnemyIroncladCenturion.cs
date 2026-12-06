using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Ironclad Centurion (<c>enemy_ironclad_centurion</c>, Ironclad Crucible Elite Bulwark): a towering war-centurion
/// in blackened forged iron and molten orange-gold trim with a blazing vertical furnace core recessed into its
/// chest plate, a dark iron helm topped by a spiked furnace crest over a burning amber visor slit, planting a
/// massive thorn-studded iron tower shield on its right arm while wielding a towering magma-edged great-halberd in
/// its left fist. Elite upgrades to double-tiered anvil pauldrons, heavy box tassets, pointed siege greaves, a
/// larger gilded-thorn molten tower shield, and a broader magma-edged halberd; Champion crowns the helm with a
/// grand blazing transverse furnace crest, adds twin blazing dorsal crucible stacks, drapes a scorched-crimson
/// war cape, and hangs a war banner beneath the blazing halberd blade.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyIroncladCenturion(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.16f : elite ? 1.09f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Bones(1.20f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(1.14f, 1.38f, "shoulder.L", "shoulder.R")
            .Bones(1.20f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#464a54", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#6a6e7a", 0.08f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2a2c34", 0.08f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#6e241a")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4c3024")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e49836", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f4b644", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c10")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Capped("#ffaa32"))
            .Glow(Rgb.FromHex("#ff8a22"))
            .Backdropped(Rgb.FromHex("#28140c"))
            .Scaled(1.14f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        IroncladCenturionPose(u);
        AttachIroncladCenturionKit(u, elite, champion);
        return u;
    }

    private static void IroncladCenturionPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.86f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, -0.14f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.72f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.74f, 0.10f, 0.64f));
    }

    private static void AttachIroncladCenturionKit(UnitBuild u, bool elite, bool champion)
    {
        AttachCenturionArmor(u, elite, champion);
        AttachCenturionHalberd(u, elite, champion);
        AttachCenturionCoreAndCrest(u, elite, champion);
        AttachThornTowerShield(u, elite, champion);
        if (champion)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Hem = 0.24f, Flare = 2.15f });
            Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.14f);
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.050f, 0.40f, 10).Moved(Rot(0f, 0f, -18f)),
                At(0.26f, 0.24f, -0.04f), back);
            Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Lava, 0.056f, 8), At(0.32f, 0.44f, -0.04f), back);
        }
    }

    private static void AttachCenturionArmor(UnitBuild u, bool elite, bool champion) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Gunmetal,
            Dome = 0.88f, Drop = 0.98f, Flare = 0.10f, Ridge = false, Brow = 0.016f,
            Tee = false, Visor = 0.032f, VisorSweep = 104f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
        },
        Faces.CrucibleVisor(),
        new Breastplate
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Width = 1.22f, Keel = null,
            Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = false,
        },
        new AnvilPauldrons
        {
            Plate = MaterialSlot.Plate, Horns = MaterialSlot.Gold,
            Double = elite, Size = champion ? 1.14f : elite ? 1.04f : 0.94f,
        },
        new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Gold, ClosedCuff = true, HandPlate = false },
        new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal, Lames = champion ? 3 : elite ? 2 : 1 },
        new Greaves
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
            Pointed = elite, Sabatons = elite ? 1.26f : 1.08f,
        });

    private static void AttachCenturionHalberd(UnitBuild u, bool elite, bool champion) => u.With(new AegisGlaive
    {
        Hand = "hand.L", Aim = new(0.20f, 0.98f, -0.06f),
        Length = champion ? 0.62f : elite ? 0.56f : 0.50f,
        Butt = 0.92f,
        Reach = champion ? 0.66f : elite ? 0.58f : 0.50f,
        Breadth = champion ? 0.095f : elite ? 0.078f : 0.062f,
        Guard = champion ? 0.092f : 0.074f,
        Blade = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal,
        Trim = MaterialSlot.Gold, Edge = MaterialSlot.Lava,
        Banner = champion ? new PoleBanner
        {
            Width = 0.26f, Height = 0.42f, Cloth = MaterialSlot.Cloth,
            Bar = MaterialSlot.Gold, Charge = MaterialSlot.Gold,
        } : null,
    });

    private static void AttachCenturionCoreAndCrest(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 core = Symmetry.ChestFrame(u, 1.33f, elite ? 0.23f : 0.21f);
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.115f, 0.21f, 0.048f, 0.010f), core);
        u.Rigid("spine.003", Box(MaterialSlot.Lava, 0.064f, 0.16f, 0.058f, 0.008f), At(0f, 0f, 0.008f) * core);
        u.With(new SpikeCrest
        {
            Crown = new(0f, 1.845f, 0.003f),
            Height = champion ? 0.30f : elite ? 0.24f : 0.19f,
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Gold,
        });
        if (champion)
        {
            u.With(new TransverseCrest
            {
                Reach = 0.32f, Rise = 0.28f, Brush = MaterialSlot.Lava,
                Ridge = MaterialSlot.Gold,
            });
        }
    }

    private static void AttachThornTowerShield(UnitBuild u, bool elite, bool champion)
    {
        Hands.Curl(u, "hand.R", 75f);
        float w = champion ? 0.68f : elite ? 0.60f : 0.50f;
        float h = champion ? 1.38f : elite ? 1.22f : 1.06f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.38f, 0f, 1f));
        Matrix4x4 board = At(-0.04f, -0.04f, 0.08f) * grip;
        float hw = w * 0.5f, hh = h * 0.5f;
        Vector2[] slab =
        [
            V(-hw * 0.78f, hh), V(hw * 0.78f, hh), V(hw, hh * 0.72f), V(hw * 0.90f, -hh * 0.62f),
            V(0f, -hh), V(-hw * 0.90f, -hh * 0.62f), V(-hw, hh * 0.72f),
        ];
        Vector2[] inner = [.. slab.Select(p => p * 0.84f)];
        u.Rigid("hand.R", Slab(champion ? MaterialSlot.Gold : MaterialSlot.Trim, 0.052f, 0.012f, slab), board);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.042f, 0.008f, inner), At(0f, 0f, 0.018f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Lava, w * 0.20f, h * 0.42f, 0.036f, 0.006f), At(0f, 0.04f, 0.032f) * board);
        MaterialSlot thorn = elite ? MaterialSlot.Gold : MaterialSlot.Plate;
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float y in new[] { -hh * 0.36f, 0.08f, hh * 0.54f })
            {
                u.Rigid("hand.R", Spike(thorn, 0.034f, elite ? 0.11f : 0.08f, 5).Moved(Rot(0f, 0f, -90f * s)),
                    At(s * (hw - 0.02f), y, 0.01f) * board);
            }
        }
        if (elite)
        {
            u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.044f, 0.14f, 6).Moved(Rot(90f)),
                At(0f, 0.04f, 0.036f) * board);
        }
    }
}
