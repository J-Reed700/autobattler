using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Hardlight Arc Sentinel (<c>enemy_hardlight_arc_sentinel</c>): a sleek cobalt-and-gold Flux emitter guardian with
/// floating concentric glowing hardlight dome rings behind the shoulders, a tall grounded barrier conduit staff in the
/// right hand, and an arcing cyan palm orb + hex targe on higher tiers in the left.
/// </summary>
public static partial class Designs
{
    private static UnitBuild HardlightArcSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.04f, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.02f, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#4e78ad")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#cfd9e5")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#deb04c"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#244278")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3d4658")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a101c")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        ArcSentinelPose(u);
        AttachArcSentinelKit(u, tier, elite);
        return u;
    }

    /// <summary>Sets an upright open Flux stance with staff hand right and orb hand raised left.</summary>
    private static void ArcSentinelPose(UnitBuild u)
    {
        u.Tilt("spine.001", -6f).Tilt("spine.002", -6f).Tilt("spine.003", -4f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.42f, -0.86f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.24f, 0.10f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.45f, -0.82f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.28f, 0.28f, 0.92f));
    }

    /// <summary>Equips armor, conduit staff, palm orb, emitter rings, and Champion high collar.</summary>
    private static void AttachArcSentinelKit(UnitBuild u, Tier tier, bool elite)
    {
        AttachArcSentinelArmor(u, tier, elite);
        u.With(
            new ConduitStaff
            {
                Hand = "hand.R", Aim = new Vector3(-0.08f, 1f, 0.08f),
                Length = tier switch { Tier.Standard => 2.08f, Tier.Elite => 2.24f, _ => 2.40f },
                Core = tier switch { Tier.Standard => 0.12f, Tier.Elite => 0.16f, _ => 0.20f },
                Shaft = MaterialSlot.Gunmetal, Prongs = MaterialSlot.Trim, Glow = MaterialSlot.Energy,
                Sleeve = elite ? MaterialSlot.Plate : null,
                Ring = tier == Tier.Champion ? MaterialSlot.Stone : null,
            },
            new PalmOrb
            {
                Hand = "hand.L", Material = MaterialSlot.Stone,
                Radius = tier switch { Tier.Standard => 0.044f, Tier.Elite => 0.052f, _ => 0.060f },
            },
            new ArcEmitterRings
            {
                Rings = tier switch { Tier.Standard => 1, Tier.Elite => 2, _ => 3 },
                Radius = tier switch { Tier.Standard => 0.40f, Tier.Elite => 0.50f, _ => 0.58f },
            });
        if (tier == Tier.Champion)
        {
            u.With(new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Height = 1.60f,
            });
        }
    }

    /// <summary>Equips sleek cobalt greathelm, chestplate, dome pauldrons, vambrace, tabard, and greaves.</summary>
    private static void AttachArcSentinelArmor(UnitBuild u, Tier tier, bool elite) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
            Dome = 0.94f, Drop = 0.90f, Brow = 0.008f, Ridge = false, Tee = false,
            Visor = 0.036f, VisorSweep = 128f, Slit = MaterialSlot.Abyss,
            Glare = ("#5ff2ff", "#eaffff"), Squared = true,
        },
        new Breastplate
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Keel = tier == Tier.Champion ? MaterialSlot.Stone : MaterialSlot.Trim,
            Plackart = elite ? MaterialSlot.Plate : null,
        },
        new DomePauldrons
        {
            Screen = true, Plate = MaterialSlot.Plate, RightPlate = MaterialSlot.Plate,
            Size = tier switch { Tier.Standard => 0.96f, Tier.Elite => 1.12f, _ => 1.24f },
        },
        new LimbPlate
        {
            Bone = "forearm.L", Span = new(0.16f, 0.78f), Radii = new(0.060f, 0.048f),
            Plate = MaterialSlot.Plate, Rim = MaterialSlot.Trim,
        },
        new Tabard
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
            Top = 1.03f, Hem = 0.44f, Star = true, Plated = elite ? MaterialSlot.Plate : null,
        },
        new Greaves
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
            Pointed = true,
        });
}
