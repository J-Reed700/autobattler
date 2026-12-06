using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Bastion Sentinel (<c>neutral_bastion_sentinel</c>, Neutral Common Bulwark): a sturdy mercenary heavy
/// shield-guard in riveted slate steel and weathered bronze trim, standing square behind a broad kite shield
/// braced on the right forearm while raising a heavy steel baton-mace in the left fist. Elite adds bronze chest
/// plackart, three-lame bronze-edged pauldrons, box tassets, reinforced sabatons, a larger bossed kite shield with
/// a teal tactical inlay, and upgrades the mace to a heavy warhammer; Champion crowns the helm with a swept bronze
/// blade crest, drapes a wide slate mercenary cloak, widens the kite shield with bronze shoulder wings, and swings
/// a glowing teal-cored siege maul.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralBastionSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.16f : elite ? 1.09f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "thigh.L", "thigh.R")
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.32f, "shoulder.L", "shoulder.R")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.16f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#64707e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#8c96a2")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#c2924e")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#dba858")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#36404e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c424c")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#544032")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#10141a")))
            .Style(MaterialSlot.Energy, Capped("#38d8c8"))
            .Glow(Rgb.FromHex("#38d8c8"))
            .Backdropped(Rgb.FromHex("#161d24"))
            .Scaled(1.04f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        BastionSentinelPose(u);
        AttachBastionSentinelKit(u, tier, elite, champion);
        return u;
    }

    private static void BastionSentinelPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.86f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, -0.14f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.74f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.86f, 0.28f, 0.24f));
    }

    private static void AttachBastionSentinelKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Dome = 0.86f, Drop = 0.96f, Flare = 0.08f, Ridge = elite, Brow = 0.012f,
                Tee = false, Visor = 0.032f, VisorSweep = 108f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.MercenaryVisor(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.12f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = false,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = champion ? 1.14f : elite ? 1.04f : 0.92f,
            },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Sabatons = elite ? 1.24f : 1.04f,
            },
            BastionSentinelWeapon(tier));

        AttachMercenaryKiteShield(u, elite, champion);
        if (elite) u.With(new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Lames = champion ? 2 : 1 });
        if (champion)
        {
            u.With(
                new BladeCrest { Metal = MaterialSlot.Gold, Height = 0.22f },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Hem = 0.28f, Flare = 2.05f });
        }
    }

    private static IPart BastionSentinelWeapon(Tier tier)
    {
        Vector3 aim = new(0.38f, 1f, -0.08f);
        return tier switch
        {
            Tier.Standard => new FlangedMace
            {
                Hand = "hand.L", Aim = aim, Heft = 1.25f, Shaft = 1.35f,
                Head = MaterialSlot.Plate, Haft = MaterialSlot.Gunmetal, Grip = MaterialSlot.Hide,
            },
            Tier.Elite => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.60f, Head = 0.28f, Beak = 0.11f,
                Metal = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal, Bands = MaterialSlot.Trim,
                Mitt = MaterialSlot.Armor,
            },
            _ => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.64f, Head = 0.35f,
                Metal = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal, Bands = MaterialSlot.Gold,
                CoreBand = MaterialSlot.Energy, Mitt = MaterialSlot.Armor,
            },
        };
    }

    private static void AttachMercenaryKiteShield(UnitBuild u, bool elite, bool champion)
    {
        Hands.Curl(u, "hand.R", 75f);
        float w = champion ? 0.62f : elite ? 0.54f : 0.44f;
        float h = champion ? 1.18f : elite ? 1.04f : 0.90f;
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", Vector3.UnitY),
            new Vector3(-0.36f, 0f, 1f));
        Matrix4x4 board = At(-0.04f, -0.04f, 0.08f) * grip;
        float hw = w * 0.5f, top = h * 0.42f, sh = h * 0.22f, bot = -h * 0.58f;
        Vector2[] kite =
        [
            V(-hw * 0.68f, top), V(hw * 0.68f, top), V(hw, sh), V(hw * 0.66f, -h * 0.16f),
            V(0f, bot), V(-hw * 0.66f, -h * 0.16f), V(-hw, sh),
        ];
        Vector2[] inner = [.. kite.Select(p => p * 0.84f)];
        u.Rigid("hand.R", Slab(champion ? MaterialSlot.Gold : MaterialSlot.Trim, 0.044f, 0.01f, kite), board);
        u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.036f, 0.008f, inner), At(0f, 0f, 0.016f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Plate, w * 0.16f, h * 0.72f, 0.022f, 0.006f),
            At(0f, -h * 0.04f, 0.030f) * board);
        u.Rigid("hand.R", Box(MaterialSlot.Trim, w * 0.72f, 0.068f, 0.026f, 0.006f),
            At(0f, h * 0.16f, 0.032f) * board);
        if (elite)
        {
            u.Rigid("hand.R", Ball(MaterialSlot.Energy, w * 0.14f, h * 0.10f, 0.032f, 12, 6),
                At(0f, h * 0.16f, 0.038f) * board);
        }
    }
}
