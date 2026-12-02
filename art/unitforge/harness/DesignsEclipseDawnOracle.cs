using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Eclipse Dawn Oracle (<c>enemy_eclipse_dawn_oracle</c>): a tall dual-polarity solar-and-umbral robed prophet
/// wearing an ivory eclipse mask, a radiant crescent-and-corona crown, asymmetric gold and violet shoulder domes, a
/// split sun-and-crescent staff in the right hand, and an umbral violet palm orb in the left.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseDawnOracle(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Armor), ("M_Joints", MaterialSlot.Cloth))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(0.92f, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.96f, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5e4a8e")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#f0c050"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#2b2440")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Crystal, Kit.Ember("#d47aff"))
            .Glow(Rgb.FromHex("#ff7a1a"))
            .Scaled(tier.Size());
        DawnOraclePose(u);
        AttachDawnOracleKit(u, tier, elite);
        return u;
    }

    /// <summary>Squares the upright oracle stance with staff hand grounded right and orb hand raised left.</summary>
    private static void DawnOraclePose(UnitBuild u)
    {
        u.Tilt("spine.001", -6f).Tilt("spine.002", -6f).Tilt("spine.003", -4f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.42f, -0.84f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, 0.12f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.46f, -0.78f, 0.24f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.28f, 0.34f, 0.90f));
    }

    /// <summary>Equips mask, dual-polarity pauldrons, robes, sun staff, umbral orb, and solar crown.</summary>
    private static void AttachDawnOracleKit(UnitBuild u, Tier tier, bool elite)
    {
        u.Paint(MaterialSlot.Cloth, "neck");
        u.With(
            new LunarMask { Mask = MaterialSlot.Plate, Veil = MaterialSlot.Cloth, Brow = MaterialSlot.Trim },
            Faces.MaskVisor(LunarMask.EyeLine, glow: "#ff9a3a", core: "#fff0c0", skin: MaterialSlot.Plate),
            new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = elite ? 0.13f : 0.10f },
            new Robe
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor,
                Buckle = MaterialSlot.Trim, Top = 1.44f,
            },
            new DomePauldrons
            {
                Screen = true, Plate = MaterialSlot.Trim, RightPlate = MaterialSlot.Armor,
                Size = tier switch { Tier.Standard => 0.94f, Tier.Elite => 1.10f, _ => 1.24f },
            },
            new CrescentTiara
            {
                Metal = MaterialSlot.Trim, Band = MaterialSlot.Trim, Bead = true,
                Radius = tier == Tier.Champion ? 0.21f : 0.17f,
            },
            DawnOracleStaff(tier, elite),
            new PalmOrb
            {
                Hand = "hand.L", Material = MaterialSlot.Crystal,
                Radius = tier switch { Tier.Standard => 0.044f, Tier.Elite => 0.056f, _ => 0.068f },
            });
        AttachDawnCrown(u, tier, elite);
    }

    /// <summary>Split solar/umbral staff progressing from Crescent to Sun-Ring to Tri-Prong Claw.</summary>
    private static SunStaff DawnOracleStaff(Tier tier, bool elite) => new()
    {
        Hand = "hand.R",
        Aim = new Vector3(-0.08f, 1f, 0.08f),
        Face = Vector3.UnitZ,
        Shaft = MaterialSlot.Gunmetal,
        Gilt = MaterialSlot.Trim,
        Sun = MaterialSlot.Energy,
        Banded = elite,
        Head = tier switch { Tier.Standard => StaffHead.Crescent, Tier.Elite => StaffHead.Ring, _ => StaffHead.Claw },
        SunRadius = elite ? 0.078f : 0.064f,
        RingSunRadius = 0.095f,
        ArcRadius = tier == Tier.Champion ? 0.16f : 0.14f,
        Rays = 8,
        RingRays = 12,
    };

    /// <summary>Adds the high collar, blazing solar corona, and dual-polarity mantle on higher tiers.</summary>
    private static void AttachDawnCrown(UnitBuild u, Tier tier, bool elite)
    {
        if (elite)
        {
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = tier == Tier.Champion ? 1.62f : 1.56f, Flare = 1.1f,
                },
                new Corona
                {
                    Centre = new Vector3(0f, 1.78f, -0.22f),
                    Radius = tier == Tier.Champion ? 0.22f : 0.16f,
                    Disc = MaterialSlot.Abyss, Rim = MaterialSlot.Energy, Rays = MaterialSlot.Trim,
                    RayCount = tier == Tier.Champion ? 14 : 10,
                    Long = tier == Tier.Champion ? 0.18f : 0.13f,
                    Short = tier == Tier.Champion ? 0.11f : 0.07f,
                });
        }
        if (tier == Tier.Champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Panels = 2, Sweep = 150f,
                PanelCloths = [MaterialSlot.Cloth, MaterialSlot.Armor], Hem = 0.34f,
            });
        }
    }
}
