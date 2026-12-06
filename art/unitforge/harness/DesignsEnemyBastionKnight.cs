using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Aegis Bastion Knight (<c>enemy_aegis_bastion_knight</c>): a tall cobalt-and-silver hardlight paladin planted
/// behind a luminous cyan hardlight tower shield and wielding a flanged mace on Standard, upgrading to a paladin
/// mag-lance with crest and broader barrier plate on Elite, and a blazing hardlight-tipped lance with hex halo and
/// full gilded barrier tower shield on Champion.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AegisBastionKnight(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = tier switch { Tier.Standard => 1.04f, Tier.Elite => 1.10f, _ => 1.14f };
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.04f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.26f, "shoulder.L", "shoulder.R")
            .Bones(1.16f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.14f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.14f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#4f7ab0")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#d2dce8")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#e0b24e"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#244278")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#424b5e")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a101c")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        BastionKnightPose(u);
        AttachBastionKit(u, tier, elite);
        return u;
    }

    /// <summary>Squares the torso upright so the knight stands proud behind the hardlight shield.</summary>
    private static void BastionKnightPose(UnitBuild u)
    {
        u.Tilt("spine.001", -6f).Tilt("spine.002", -6f).Tilt("spine.003", -4f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.84f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.18f, -0.08f, 1f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.62f, -0.76f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.76f, 0.08f, 0.64f));
    }

    /// <summary>Equips armor, hardlight tower shield, weapon, and tier upgrades.</summary>
    private static void AttachBastionKit(UnitBuild u, Tier tier, bool elite)
    {
        AttachBastionArmor(u, tier, elite);
        u.With(BastionShield(tier, elite), BastionWeapon(tier, elite));
        if (elite) u.With(new BladeCrest { Metal = MaterialSlot.Trim, Height = tier == Tier.Champion ? 0.28f : 0.20f });
        if (tier == Tier.Champion)
        {
            u.With(new HexHalo
            {
                Bone = "spine.003", Centre = new Vector3(0f, 1.88f, -0.14f),
                Face = new Vector3(0.32f, 0f, 0.94f), Radius = 0.42f, Span = 120f,
                Shard = 0.075f, Stretch = 1.25f, Plate = MaterialSlot.Stone, Inlay = null,
                Edge = MaterialSlot.Trim, Band = MaterialSlot.Trim, Lean = 20f, Upright = true,
            });
        }
    }

    /// <summary>Equips greathelm, chestplate, shoulder pauldrons, vambrace, tassets, and greaves.</summary>
    private static void AttachBastionArmor(UnitBuild u, Tier tier, bool elite) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Brow = 0.004f, Flare = 0.04f, Tee = false, Visor = 0.032f, VisorSweep = 104f,
            Slit = MaterialSlot.Abyss, Glare = ("#5ff2ff", "#e8ffff"), Squared = true,
        },
        new Breastplate
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Keel = null,
            Width = elite ? 1.14f : 1.08f,
            Plackart = elite ? MaterialSlot.Armor : null,
        },
        new PlatePauldrons
        {
            Seat = Seat.On("upper_arm.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Lames = elite ? 3 : 2, Size = tier switch { Tier.Standard => 1.02f, Tier.Elite => 1.10f, _ => 1.16f },
            Tip = 34f,
        },
        new LimbPlate
        {
            Bone = "forearm.L", Span = new(0.14f, 0.78f), Radii = new(0.068f, 0.056f),
            Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
        },
        new Gauntlets
        {
            Sides = Sides.Left, Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, ClosedCuff = true,
        },
        new Tassets
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth,
            Size = elite ? 1.12f : 1f,
        },
        new Greaves
        {
            Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
            Pointed = true, Sabatons = elite ? 1.20f : 1f,
        });

    /// <summary>Luminous cyan hardlight tower shield growing in width and height across tiers.</summary>
    private static TowerShield BastionShield(Tier tier, bool elite) => new()
    {
        Hand = "hand.R",
        Face = new Vector3(-0.36f, 0f, 1f),
        Shift = -0.04f,
        Width = tier switch { Tier.Standard => 0.54f, Tier.Elite => 0.62f, _ => 0.70f },
        Height = tier switch { Tier.Standard => 1.46f, Tier.Elite => 1.58f, _ => 1.70f },
        Board = MaterialSlot.Crystal,
        Lattice = MaterialSlot.Stone,
        Cell = 0.14f,
        Rim = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
        RimWidth = elite ? 0.062f : 0.045f,
        Boss = elite ? MaterialSlot.Plate : null,
        BossSize = 0.14f,
    };

    /// <summary>Flanged mace on Standard upgrading to a paladin mag-lance and blazing hardlight lance.</summary>
    private static IPart BastionWeapon(Tier tier, bool elite)
    {
        Vector3 aim = new(0.14f, 1f, 0.14f);
        if (tier == Tier.Standard)
        {
            return new FlangedMace
            {
                Hand = "hand.L", Aim = new Vector3(0.20f, 1f, 0.16f), Size = 1.08f, Reach = 1.08f,
                Heft = 1.25f, Head = MaterialSlot.Plate, Grip = MaterialSlot.Gunmetal,
            };
        }
        return new MagLance
        {
            Hand = "hand.L", Aim = aim, Above = elite && tier == Tier.Champion ? 0.98f : 0.84f,
            Below = 0.40f, HeadRadius = tier == Tier.Champion ? 0.092f : 0.076f,
            HeadLength = tier == Tier.Champion ? 0.30f : 0.25f,
            Head = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal,
            Coils = tier == Tier.Champion ? 3 : 2, Fins = MaterialSlot.Trim,
            TipGlow = tier == Tier.Champion ? MaterialSlot.Stone : null,
        };
    }
}
