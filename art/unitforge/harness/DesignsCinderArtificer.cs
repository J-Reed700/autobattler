using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

using static Kit;

/// <summary>
/// Cinder Artificer (Forge): a masked grenadier winding up to throw. His near arm is cocked, elbow high and fist up
/// beside his head, the bomb cupped in his fingers with its lit fuse trailing back; his far arm hangs down,
/// bent at the elbow, and levels a pepperbox hand cannon from the hip, pointed out ahead of him with its muzzles
/// glowing. The cannon is gripped in a gloved fist at the end of a bracered forearm, the same bracer as the throwing
/// arm's: a housing closed over the forearm made the arm itself the gun, and held straight out at shoulder height it
/// read as stiff. An iron welder's mask with two glowing lenses hides the face, squared to the viewer and the same on
/// every tier; a red long coat, belted, burnt ragged at the hem and kicked back into two tails, hangs over a leather
/// jerkin crossed by a bandolier of two plain grenades, and the boots are heavy. He stands on near-straight legs: a
/// knee bent the stance's usual 30° slides toward the viewer's left in the three-quarter view and reads as knock-kneed.
/// Each tier changes the cannon, armour and bomb: three barrels and a plain black bomb; then six barrels under an iron
/// shroud, a bigger bomb bound in crossed bronze straps, armoured gauntlet cuffs, greaves, a bronze harness plate in
/// the coat's open front and a wider flared coat; then a gold bell flared round the muzzles and a gold star on the
/// receiver, a flared cape, a bigger bomb set in a gold four-point star, and a bold gold star crest standing on the
/// mask.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CinderArtificer(Tier tier)
    {
        var head = new HumanHead { Cut = HairCut.Crop };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Cloth, "upper_arm.L", "upper_arm.R")
            .Paint(MaterialSlot.Wood, "hips", "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Paint(MaterialSlot.Bone, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.1f, 1.1f)
            .Bones(1.14f, 0.9f, "thigh.L", "thigh.R").Bones(1.12f, 0.9f, "shin.L", "shin.R")
            .Bones(1.12f, 1f, "upper_arm.L", "upper_arm.R")
            .Bones(1.1f, 1f, "spine.001", "spine.002", "spine.003")
            .Tilt("spine.002", -8f).Tilt("spine.003", 0f, 20f)
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c08060"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#2a1a14")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5e3420")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Matte(Rgb.FromHex("#2e2420")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f0b440"), RampStyle.Metal with { HighlightLift = 0.12f }),
                0f, 8f, false))
            .Style(MaterialSlot.Gold, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e0b040"), RampStyle.Metal with { HighlightLift = 0.14f }),
                0f, 8f, false))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#4a3228")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#1e1612")))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff9a3a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u, knees: 5f);
        Grenadier(u, head, tier);
        return u;
    }

    /// <summary>
    /// The cinder's kit: mask, coat, bandolier, boots, bracers, hand cannon and lit bomb, with each tier's adds.
    /// </summary>
    private static void Grenadier(UnitBuild u, HumanHead head, Tier tier)
    {
        Windup(u);
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.24f : veteran ? 1.18f : 0.96f;
        u.With(
            head,
            new WelderMask(), Faces.Welder(),
            new LongCoat
            {
                Girth = girth, Belt = MaterialSlot.Hide, Opening = 56f,
                Kick = champion ? 8f : veteran ? 6f : 4f,
            },
            new GrenadeBandolier { Girth = girth, Count = 2 },
            new LimbPlate
            {
                Span = new(0.5f, 1.02f),
                Radii = veteran ? new(0.084f, 0.072f) : new(0.066f, 0.06f),
                Plate = veteran ? MaterialSlot.Plate : MaterialSlot.Bone,
                Rim = veteran ? MaterialSlot.Trim : MaterialSlot.Bone,
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.3f, 0.86f), Radii = new(0.066f, 0.06f),
                Rim = MaterialSlot.Trim,
            },
            new SalvoCannon
            {
                Aim = new(-0.25f, -0.2f, 0.95f), Shroud = veteran ? MaterialSlot.Gunmetal : null,
                Count = veteran ? 6 : 3, Badge = champion ? MaterialSlot.Gold : null,
            },
            new LitGrenade
            {
                Aim = new(0.3f, 0.7f, -0.65f),
                Radius = champion ? 0.128f : veteran ? 0.115f : 0.082f,
                Straps = veteran ? MaterialSlot.Armor : null,
                Star = champion ? MaterialSlot.Gold : null,
            });
        if (veteran) CinderVeteranGear(u, girth);
        if (champion) u.With(new StarCrest { Centre = new(0, 1.885f, 0.075f), Radius = 0.155f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Hem = 0.34f, Flare = 1.38f });
    }

    /// <summary>Adds elite/champion chest armour inside the coat opening and heavy forge gauntlets.</summary>
    private static void CinderVeteranGear(UnitBuild u, float girth)
    {
        Vector2[] chest = [V(0.17f, 1.06f), V(0.194f, 1.26f), V(0.184f, 1.44f)];
        u.Soft(Shell(MaterialSlot.Armor, chest, 0.014f, 66f, new(1f, 0.88f), 90f, 12),
            Matrix4x4.CreateScale(girth, 1f, girth), "spine.001", "spine.002", "spine.003");
        u.With(new SmithGauntlets { Iron = MaterialSlot.Armor, Rim = MaterialSlot.Trim });
    }

    /// <summary>
    /// Winds up the throw: the near arm cocked, elbow high and fist beside the head with the bomb in it; the gun arm
    /// hanging from the shoulder and bent at the elbow, the cannon levelled ahead from the hip.
    /// </summary>
    private static void Windup(UnitBuild u)
    {
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.6f, 0.45f, -0.66f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.35f, 0.75f, -0.56f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.25f, -0.9f, 0.35f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(0.05f, -0.05f, 1f));
    }
}
