using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Starforged Praetorian (Forge enemy, drawn as its Elite still only, kept at all three tiers): a legionary with a tall
/// curved scutum grounded at his near side, its cross seams molten under a gilt four-point star; an iron galea with
/// cheek guards over a clean-shaven face and an oxblood scarf at the neck, and an oxblood transverse crest standing
/// square across the helm. His blade hangs low and bright at his other side, clear of the arm. Bronze lorica hoops,
/// gilded only at the waist and collar, under iron segmentata guards lapped down each shoulder: stacked plates read as
/// Roman from either side, where a round cap read as a ball. Each tier changes blade and scutum: the short gladius;
/// then the long spatha with a gilded guard, a fourth shoulder plate edged in gold, an extra hoop, and a taller, wider,
/// thicker scutum behind a gilded rim, a molten boss burning in its star; then his star-forged blade, broad with a
/// molten fuller and a gold star for a guard, a gold star in each quarter of the scutum, a taller crest and a crimson
/// cape flared wide enough to show past his legs.
/// </summary>
public static partial class Designs
{
    /// <summary>The praetorian's hair, which the face's brows are drawn a shade darker than.</summary>
    private const string PraetorianHair = "#2a1a12";

    private static UnitBuild StarforgedPraetorian(Tier tier)
    {
        var head = new HumanHead { Cut = HairCut.Crop };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Hide, "foot.L", "foot.R", "toe.L", "toe.R")
            // The head is hidden under the HumanHead, but the ring where the neck meets it is not: paint both bones.
            .Paint(MaterialSlot.Skin, "neck", "head")
            .Bones(1.25f, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.2f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R", "thigh.L", "thigh.R", "shin.L",
                "shin.R")
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#b8805a"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex(PraetorianHair)))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#4a2a1a")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c4c0b8")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Matte(Rgb.FromHex("#a03020")))
            .Style(MaterialSlot.Lava, Kit.Ember("#e85a0a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        Shieldwall(u, head, tier);
        return u;
    }

    /// <summary>
    /// The mask closing the galea's open face: a plate bucket from the chin up under the brow band, a dark eye slit
    /// with white eyes burning in it, no skin showing.
    /// </summary>
    private static Greathelm PraetorianMask => new()
    {
        Metal = MaterialSlot.Plate, Dome = 0.2f, Ridge = false, Tee = false, Slit = MaterialSlot.Abyss,
            Glare = ("#dfe4ee", "#ffffff"), Squared = true,
    };

    /// <summary>
    /// The praetorian's kit and stance: scutum grounded on the left, blade low on the right. The collarbones are
    /// squared first, the right the mirror image of the left: the clip shrugs one, which carries its shoulder guard up
    /// into the helm's cheek guard.
    /// </summary>
    private static void Shieldwall(UnitBuild u, HumanHead head, Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.35f, -1f, -0.1f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.5f, -0.1f, 1f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -1f, -0.2f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.35f, -0.6f, 0.85f));
        u.With(head, new GaleaHelm { Metal = MaterialSlot.Plate }, PraetorianMask,
            new TransverseCrest
            {
                Reach = champion ? 0.31f : veteran ? 0.295f : 0.27f,
                Rise = champion ? 0.27f : veteran ? 0.23f : 0.19f,
                Brush = MaterialSlot.Crystal,
            },
            new Lorica { Hoops = veteran ? 4 : 3, Waist = veteran ? 0.96f : 1f, Scarf = MaterialSlot.Cloth },
            new SegmentataShoulders { Lames = veteran ? 4 : 3,
                Trim = veteran ? MaterialSlot.Gold : MaterialSlot.Plate },
            new LimbPlate { Bone = "forearm.L", Span = new(0.1f, 0.85f), Radii = new(0.062f, 0.054f),
                Rim = MaterialSlot.Trim },
            new LimbPlate { Span = new(0.08f, 0.85f), Radii = new(0.07f, 0.056f), Rim = MaterialSlot.Trim },
            PraetorianBlade(tier), PraetorianScutum(tier));
        if (champion) u.With(new Cape { Hem = 0.3f, Flare = 1.8f, Cloth = MaterialSlot.Crystal,
            Trim = MaterialSlot.Gold });
    }

    /// <summary>
    /// The praetorian's blade, a new one a tier, all held low at his side: the short gladius; the long spatha with a
    /// gilded guard; and his star-forged blade, broad, with a molten fuller and a gold four-point star for a guard.
    /// </summary>
    private static IPart PraetorianBlade(Tier tier)
    {
        Vector3 aim = new(-0.75f, -0.45f, 0.75f), facing = new(0.2f, 0.75f, 0.6f);
        return tier switch
        {
            Tier.Champion => new GildedLongsword { Aim = aim, Facing = facing, Length = 0.8f, Width = 0.046f,
                Quillons = 0.12f, Blade = MaterialSlot.Bone, Star = MaterialSlot.Lava, Fuller = MaterialSlot.Lava },
            Tier.Elite => new Gladius { Aim = aim, Facing = facing, Length = 0.82f, Blade = MaterialSlot.Bone,
                Guard = MaterialSlot.Gold },
            _ => new Gladius { Aim = aim, Length = 0.56f, Blade = MaterialSlot.Bone, Facing = facing },
        };
    }

    /// <summary>
    /// The praetorian's scutum, a step a tier: iron with a gilt star over its molten seams; taller, wider and thicker
    /// behind a gilded rim, a molten boss burning in its star; then a gold star set in each quarter of its face.
    /// </summary>
    private static Scutum PraetorianScutum(Tier tier)
    {
        bool veteran = tier >= Tier.Elite;
        return new Scutum
        {
            Facing = new(-0.2f, 0, 1f),
            Height = veteran ? 1.32f : 1.2f,
            Width = veteran ? 0.80f : 0.7f,
            Thickness = veteran ? 0.045f : 0.03f,
            Rim = veteran ? MaterialSlot.Gold : MaterialSlot.Trim,
            Boss = veteran ? MaterialSlot.Lava : null,
            Emblem = MaterialSlot.Gold,
            Corners = tier == Tier.Champion ? MaterialSlot.Gold : null,
        };
    }
}
