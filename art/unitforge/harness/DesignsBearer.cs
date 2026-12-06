using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Shield-Bearer Initiate: a young squire in a white plumed open helm and a navy tabard, a hex buckler of hardlight in
/// a white frame strapped to his right forearm, brought across the front of his body so it overlaps the torso's edge
/// under the pauldron, a short gladius raised upright in his other fist. The elite adds a breastplate and pauldrons
/// over the tabard and a heavier gauntlet, frames a wider buckler in gold and arms him with a long arming sword; the
/// champion rings his helm with four gold-edged hardlight hexes, the plume rising between the top two, and draws a
/// broad hardlight blade on a gilded hilt.
/// </summary>
public static partial class Designs
{
    /// <summary>The Initiate's hair, which the face's brows are drawn a shade darker than.</summary>
    private const string BearerHair = "#7a4e2c";

    private static UnitBuild ShieldBearerInitiate(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f * girth, 1.28f, "upper_arm.L", "forearm.L")
            .Bones(1.10f * girth, 1.14f, "upper_arm.R", "forearm.R")
            .Bones(1.15f, 1.08f, "hand.L", "hand.R")
            .Bones(1.48f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bones(1.08f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#e3ab86"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex(BearerHair)))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#6b7891")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#dfe4ea")))
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        BearerGuard(u);
        Seat seat = Seat.On("head").Resized(new Vector3(0, 1.6f, 0.02f), 1.22f);
        var head = new HumanHead { Seat = seat, Age = Age.Young, Cut = HairCut.Crop };
        var tabard = new Tabard { Hem = 0.7f, Sweep = 124f, Depth = 0.84f, Belt = MaterialSlot.Gunmetal };
        u.With(head, new PlumedHelm { Seat = seat }, BearerVisor(seat), elite ? tabard with { Top = 1f } : tabard,
            new Greaves { Knee = MaterialSlot.Armor },
            new Gauntlets { Sides = Sides.Left, Trim = elite ? MaterialSlot.Trim : MaterialSlot.Armor, ClosedCuff = true, HandPlate = false },
            new Gauntlets { Sides = Sides.Right, Size = elite ? 1.4f : 1.2f, Trim = MaterialSlot.Armor },
            BearerBuckler(elite), BearerBlade(tier));
        if (elite) u.With(new Breastplate { Keel = null }, new PlatePauldrons { Size = 0.8f });
        if (tier == Tier.Champion) u.With(new HexHalo { Centre = new Vector3(0f, 1.68f, -0.15f),
            Face = new Vector3(0.45f, 0f, 0.9f), Count = 4, Radius = 0.37f, Span = 164f, Plate = MaterialSlot.Stone,
            Inlay = null, Shard = 0.075f, EdgeWidth = 0.02f, Lean = 25f, Upright = true, Edge = MaterialSlot.Trim });
        return u;
    }

    /// <summary>
    /// The faceplate closing the helm's open front: a low plate bucket down to the jaw under the brow band, a dark
    /// visor slit with cyan eyes burning in it, the same pixels on every tier.
    /// </summary>
    private static Greathelm BearerVisor(Seat seat) => new()
    {
        Seat = seat, Metal = MaterialSlot.Plate, Dome = 0.3f, Ridge = false, Tee = false, Slit = MaterialSlot.Abyss,
            Glare = ("#3ee8ff", "#a8f8ff"), Squared = true,
    };

    /// <summary>
    /// The guard: the collarbones squared, the right upper arm hanging at his side with its forearm brought across the
    /// body, so the buckler overlaps the torso below the shoulder, the pauldron or arm showing above it, the left fist
    /// raised beside the hip with the blade up.
    /// </summary>
    private static void BearerGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.2f, -0.95f, 0.2f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(0.3f, 0.3f, 0.9f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.6f, -0.8f, 0f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.5f, 0.35f, 0.8f));
    }

    /// <summary>
    /// The buckler: a plain hex of hardlight in a solid frame, strapped to the outside of the right forearm; the
    /// elite's is wider and framed in gold.
    /// </summary>
    private static HexTarge BearerBuckler(bool elite) => new()
    {
        Arm = "forearm.R", Mount = new Vector3(-0.74f, 1.441f, -0.068f), Face = new Vector3(0.1f, 0f, 1f),
            Radius = elite ? 0.27f : 0.24f, Standoff = elite ? 0.16f : 0.13f,
        Board = MaterialSlot.Stone, Rim = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
            RimWidth = elite ? 0.045f : 0.04f, Depth = 0.024f, Pointy = true,
    };

    /// <summary>
    /// The blade, a new one each tier: a short gladius, a long arming sword, then a broad hardlight blade on a gilded
    /// hilt.
    /// </summary>
    private static IPart BearerBlade(Tier tier)
    {
        Vector3 aim = new(0.34f, 1f, -0.05f), facing = new(0.43f, 0.1f, 0.9f);
        return tier switch
        {
            Tier.Standard => new Gladius { Hand = "hand.L", Aim = aim, Facing = facing, Length = 0.46f,
                Blade = MaterialSlot.Bone, Guard = MaterialSlot.Trim, Pommel = MaterialSlot.Trim },
            Tier.Elite => new GildedLongsword { Hand = "hand.L", Aim = aim, Facing = facing, Length = 0.7f,
                Width = 0.042f, Quillons = 0.17f, Blade = MaterialSlot.Bone, Fittings = MaterialSlot.Trim },
            _ => new GildedLongsword { Hand = "hand.L", Aim = aim, Facing = facing, Length = 0.8f, Width = 0.055f,
                Quillons = 0.19f, Blade = MaterialSlot.Stone, Fittings = MaterialSlot.Trim },
        };
    }
}
