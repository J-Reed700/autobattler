using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Ironclad Bulwark (<c>enemy_ironclad_bulwark</c>, Ironclad Crucible Bulwark): a squat furnace-forged iron
/// tower-shield construct in blackened iron and molten orange-gold trim under a flat-topped furnace bucket helm
/// with a glowing amber visor slit, planted behind a heavy riveted iron slab shield on the right arm while raising
/// a chunky forged-iron flanged mace in the left fist. Elite adds anvil pauldrons, a reinforced furnace plackart,
/// box tassets, a taller molten-vented tower slab shield with gold rim, and upgrades the mace to a heavy iron
/// warhammer; Champion mounts twin blazing furnace exhaust stacks behind the shoulders, crowns the helm with a
/// spiked furnace ridge, widens the siege shield with molten trim, and swings a magma-headed great maul.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyIroncladBulwark(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.18f : elite ? 1.10f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "thigh.L", "thigh.R")
            .Bones(1.26f * girth, 0.94f, "spine.001", "spine.002", "spine.003")
            .Bones(1.16f, 1.38f, "shoulder.L", "shoulder.R")
            .Bones(1.24f * girth, 0.96f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.26f * girth, 0.90f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#4a4e58", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#626670", 0.08f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2c2e36", 0.08f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#222024")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4e3426")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e29834", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f0b044", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c10")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Capped("#ff9c2e"))
            .Glow(Rgb.FromHex("#ff8822"))
            .Backdropped(Rgb.FromHex("#28140c"))
            .Scaled(1.04f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 20f, headOn: true);
        IroncladBulwarkPose(u);
        AttachIroncladBulwarkKit(u, tier, elite, champion);
        return u;
    }

    private static void IroncladBulwarkPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.86f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, -0.14f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.72f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.88f, 0.26f, 0.24f));
    }

    private static void AttachIroncladBulwarkKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Flat = true, Dome = 0.68f, Drop = 0.96f, Flare = 0.12f, Ridge = false, Brow = 0.016f,
                Tee = false, Visor = 0.034f, VisorSweep = 104f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.CrucibleVisor(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.24f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = false,
            },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal, Lames = champion ? 3 : elite ? 2 : 1 },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Sabatons = elite ? 1.26f : 1.08f,
            },
            IroncladBulwarkWeapon(tier));

        if (elite)
        {
            u.With(new AnvilPauldrons { Plate = MaterialSlot.Plate, Horns = MaterialSlot.Trim, Double = champion, Size = champion ? 1.06f : 0.96f });
        }
        else
        {
            u.With(new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Lames = 2, Size = 0.96f });
        }
        AttachIroncladSlabShield(u, elite, champion);
        if (champion) AttachIroncladStacksAndCrest(u);
    }

    private static IPart IroncladBulwarkWeapon(Tier tier)
    {
        Vector3 aim = new(0.38f, 1f, -0.08f);
        return tier switch
        {
            Tier.Standard => new FlangedMace
            {
                Hand = "hand.L", Aim = aim, Heft = 1.32f, Shaft = 1.40f,
                Head = MaterialSlot.Plate, Haft = MaterialSlot.Gunmetal, Grip = MaterialSlot.Hide,
                Core = MaterialSlot.Lava,
            },
            Tier.Elite => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.58f, Head = 0.30f, Beak = 0.12f,
                Metal = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal, Bands = MaterialSlot.Trim,
                Mitt = MaterialSlot.Armor,
            },
            _ => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.64f, Head = 0.38f,
                Metal = MaterialSlot.Armor, Shaft = MaterialSlot.Gunmetal, Bands = MaterialSlot.Gold,
                CoreBand = MaterialSlot.Lava, Mitt = MaterialSlot.Plate,
            },
        };
    }

    private static void AttachIroncladSlabShield(UnitBuild u, bool elite, bool champion)
    {
        Hands.Curl(u, "hand.R", 75f);
        float w = champion ? 0.66f : elite ? 0.58f : 0.48f;
        float h = champion ? 1.26f : elite ? 1.12f : 0.96f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.38f, 0f, 1f));
        Matrix4x4 board = At(-0.04f, -0.04f, 0.08f) * grip;
        float hw = w * 0.5f, hh = h * 0.5f;
        Vector2[] slab =
        [
            V(-hw * 0.86f, hh), V(hw * 0.86f, hh), V(hw, hh * 0.80f), V(hw, -hh * 0.78f),
            V(hw * 0.76f, -hh), V(-hw * 0.76f, -hh), V(-hw, -hh * 0.78f), V(-hw, hh * 0.80f),
        ];
        Vector2[] inner = [.. slab.Select(p => p * 0.84f)];
        u.Rigid("hand.R", Slab(champion ? MaterialSlot.Gold : MaterialSlot.Trim, 0.052f, 0.012f, slab), board);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.042f, 0.008f, inner), At(0f, 0f, 0.018f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.78f, 0.10f, 0.032f, 0.008f), At(0f, hh * 0.44f, 0.032f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.78f, 0.10f, 0.032f, 0.008f), At(0f, -hh * 0.44f, 0.032f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Lava, w * 0.24f, h * 0.30f, 0.036f, 0.006f), At(0f, 0f, 0.032f) * board);
        if (elite)
        {
            u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, w * 0.30f, 0.036f, 0.044f, 0.006f), At(0f, 0.04f, 0.034f) * board);
            u.Rigid("hand.R", Box(MaterialSlot.Gunmetal, w * 0.30f, 0.036f, 0.044f, 0.006f), At(0f, -0.04f, 0.034f) * board);
        }
    }

    private static void AttachIroncladStacksAndCrest(UnitBuild u)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.14f);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.052f, 0.42f, 10).Moved(Rot(0f, 0f, -14f)),
            At(0.22f, 0.24f, -0.04f), back);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gold, 0.062f, 0.045f, 10).Moved(Rot(0f, 0f, -14f)),
            At(0.26f, 0.40f, -0.04f), back);
        Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Lava, 0.056f, 8), At(0.28f, 0.46f, -0.04f), back);
        u.With(new BladeCrest { Crown = new(0f, 1.81f, 0.003f), Metal = MaterialSlot.Gold, Height = 0.22f });
    }
}
