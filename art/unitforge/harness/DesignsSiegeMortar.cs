using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Solar Mortar: a bulked siege trooper in cobalt plate with broad white pauldrons, set on a wide stance, under a wide
/// white siege helm whose brow juts over a burning cyan visor, looking straight out. He holds a fat mortar tube across
/// his chest, shouldered and canted up toward the enemy, one fist on a grip under its baseplate and the other on a
/// fore-grip, its muzzle ringed in cyan light; two stabilizer spikes from a plate on his back are planted in the ground
/// behind him, a rack of three solar shells with burning orange noses hangs at his left hip, and a fire-control lens
/// glows on his raised left forearm. The elite jackets the tube in plate, and adds a plackart and a third pauldron
/// lame, and thickens the greaves; the champion lengthens the tube and flies a white war banner charged with the cobalt
/// hex from a short pole at his left shoulder, opposite it.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SiegeMortar(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.1f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.10f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.52f, "shoulder.L", "shoulder.R")
            .Bones(1.26f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, 32f, headOn: true);
        MortarStance(u);
        u.With(MortarHelm, new Breastplate { Width = 1.24f, Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Offset = new(0.032f, -0.015f, 0f), Plate = MaterialSlot.Plate, Lames = elite ? 3 : 2, Size = elite ? 0.96f : 0.90f },
            new Gauntlets { Trim = MaterialSlot.Gunmetal, Couter = elite ? MaterialSlot.Armor : null, ClosedCuff = true, HandPlate = false },
                new Tassets { Trim = MaterialSlot.Armor },
            new Greaves { Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Armor, Sabatons = elite ? 1.25f : 1f },
            new ShellRack { Count = elite ? 4 : 3 }, new SightLens(), MortarGun(tier));
        if (tier == Tier.Champion) u.With(MortarBanner);
        return u;
    }

    /// <summary>
    /// The stance: the collarbones squared, the left fist forward on the rear grip, the right arm raised to the
    /// fore-grip.
    /// </summary>
    private static void MortarStance(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.55f, -0.8f, 0.2f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.35f, 0.15f, 0.92f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.6f, -0.6f, 0.45f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.35f, 0.6f, 0.7f));
    }

    /// <summary>The siege helm: a wide flat white helm, its brow jutting over a burning visor.</summary>
    private static Greathelm MortarHelm => new()
    {
        Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Flat = true, Dome = 0.75f, Drop = 0.85f, Ridge = false,
            Brow = 0.02f, Tee = false,
        Flare = 0.1f, Visor = 0.05f, VisorSweep = 110f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Gunmetal,
        Hem = MaterialSlot.Gunmetal, Glare = ("#3ee8ff", "#a8f8ff"),
    };

    /// <summary>
    /// The mortar, a longer one each tier: a bare tube; one jacketed in plate; then a longer jacketed tube.
    /// </summary>
    private static MortarTube MortarGun(Tier tier) => new()
    {
        Spikes = null, Jacket = tier >= Tier.Elite ? MaterialSlot.Plate : null,
            Length = 0.85f + (0.1f * (int)tier),
        Radius = 0.07f + (0.008f * (int)tier),
    };

    /// <summary>
    /// The champion's banner: a white field charged with the cobalt hex on a short pole rising from the left shoulder.
    /// </summary>
    private static BackPole MortarBanner => new()
    {
        Mount = new Vector3(0.2f, 1.28f, -0.17f), Lean = new Vector3(0.1f, 1f, 0f), Length = 0.8f,
        Banner = new PoleBanner { Width = 0.22f, Height = 0.36f, Cloth = MaterialSlot.Plate,
            Charge = MaterialSlot.Armor },
    };
}
