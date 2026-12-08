using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Aegis Corruptor (enemy): a fallen Aegis knight in broad dulled cobalt plate, its pauldrons and collar edged in plum
/// where the corruption has eaten the gilt, over the rags of a navy tabard, hunched low behind the broken half (whole
/// on the champion) of an iron-rimmed white tower shield, held up across its body in the far fist, whose painted cobalt
/// hex survives under the break, lime corruption burning down from the break in a zigzag crack and grime streaking its
/// foot; its iron bucket helm sunk low but level, both eyes burning lime in its dark slit, and four bone spore chimneys
/// with plum lips and lime vents rising like organ pipes from a mound of plum flesh on its left shoulder. Each tier
/// swings a new weapon: a steel flanged mace, a spiked flail on an iron haft, then an upright double-bitted greataxe
/// with lime-burning edges. The elite adds a plackart, a wider shield backed by dark crust showing past the break, a
/// second crack and a crust of plum spore bulbs along the break, and swells the chimneys; the champion's corruption
/// bursts a mirrored stack of chimneys from its right shoulder too, framing the helm like a crown, while its shield is
/// whole, uncracked, rimmed in plum. The shoulder mounds are dark crust, not pink flesh.
/// </summary>
public static partial class Designs
{
    /// <summary>
    /// The shield's break, for a board 0.56 wide (it widens with the board): one big ragged diagonal from the top edge
    /// by the inner corner down to the outer side, taking away most of the outer half of the top, with two sharp teeth
    /// standing between deep notches.
    /// </summary>
    private static Vector2[] CorruptorBreak =>
    [
        new(0.2f, 0.6f), new(0.14f, 0.38f), new(0.1f, 0.3f), new(0.06f, 0.4f), new(0.02f, 0.22f), new(-0.04f, 0.2f),
        new(-0.08f, 0.1f), new(-0.12f, 0.22f), new(-0.17f, 0.02f), new(-0.24f, -0.02f), new(-0.36f, -0.08f),
    ];

    /// <summary>
    /// The cracks burning down from the break's notches in zigzags, more each tier: one through the painted hex, then
    /// one down the board's left side from the lowest notch, then one down its right side from the highest.
    /// </summary>
    private static Vector2[][] CorruptorCracks(Tier tier) =>
    [
        .. new Vector2[][]
        {
            [new(-0.08f, 0.1f), new(-0.05f, 0.04f), new(-0.06f, -0.01f), new(-0.01f, -0.07f), new(0.01f, -0.15f),
                new(0.05f, -0.2f), new(0.05f, -0.27f)],
            [new(-0.17f, 0.02f), new(-0.15f, -0.04f), new(-0.19f, -0.1f), new(-0.17f, -0.16f), new(-0.19f, -0.22f)],
            [new(0.1f, 0.3f), new(0.12f, 0.22f), new(0.1f, 0.16f), new(0.15f, 0.08f), new(0.15f, 0f)],
        }.Take((int)tier + 1),
    ];

    private static UnitBuild AegisCorruptor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = CorruptorPalette(new UnitBuild(Ual, UnitFaction.Aegis))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.26f * girth, 1f, "spine.001")
            .Bones(1.34f * girth, 1f, "spine.002", "spine.003")
            .Bones(1.16f * girth, 1.36f, "shoulder.L", "shoulder.R")
            .Bones(1.32f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.12f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.002", 12f).Tilt("spine.003", 16f).Bone("neck", 1.2f, 0.35f)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 36f, headOn: true);
        CorruptorStoop(u);
        CorruptorKit(u, tier, elite, king);
        return u;
    }

    private static void CorruptorKit(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new Greathelm { Flat = true, Tee = false, Ridge = false, Visor = 0.04f, Metal = MaterialSlot.Gunmetal,
            Trim = MaterialSlot.Armor, Slit = MaterialSlot.Abyss, Glare = ("#9cff4a", "#eaffc8"), Squared = true },
            new Breastplate
            {
                Keel = null, Trim = MaterialSlot.Trim,
                Plackart = elite ? MaterialSlot.Armor : null,
                Width = king ? 1.36f : elite ? 1.30f : 1.24f,
            },
            new PlatePauldrons
            {
                Lames = elite ? 3 : 2,
                Size = king ? 1.18f : elite ? 1.14f : 1.06f,
                Tip = 34f,
                Offset = new Vector3(0.080f, 0.010f, 0f),
            },
            new Gauntlets { Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new Tassets { Trim = MaterialSlot.Trim },
            new Greaves { Trim = MaterialSlot.Armor, Knee = MaterialSlot.Armor, Pointed = true },
            new SporeChimneys
            {
                Girth = 1f + (0.25f * (int)tier), Scale = elite ? 1.18f : 1f, Both = king,
                Stalk = MaterialSlot.Skin, Vent = MaterialSlot.Crystal, Flesh = MaterialSlot.Hair,
            },
            CorruptorWeapon(tier), CorruptorShield(tier));
    }

    /// <summary>
    /// The stoop: the collarbones squared, the shield arm hanging with its forearm brought forward, and the weapon arm
    /// held cleanly outward beside the body so the curled fist and raised weapon read clear of the torso.
    /// </summary>
    private static void CorruptorStoop(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.25f, -1f, 0.15f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(0.2f, 0.05f, 0.95f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.76f, -0.64f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.90f, 0.18f, 0.36f));
        Hands.Curl(u, "hand.L", 75f);
    }

    /// <summary>
    /// The weapon, a new one each tier, aimed upward and outward so the fist unmistakably grips the haft: a steel
    /// flanged mace, a spiked flail, then a straightened upright double-bitted greataxe burning lime along its edges.
    /// </summary>
    private static IPart CorruptorWeapon(Tier tier)
    {
        Vector3 aim = new(0.58f, 0.80f, 0.18f);
        return tier switch
        {
            Tier.Standard => new FlangedMace
            {
                Hand = "hand.L", Aim = aim, Reach = 0.95f, Shaft = 1.6f, Heft = 1.7f, Flanges = 8,
                Head = MaterialSlot.Stone, Core = MaterialSlot.Gunmetal, Haft = MaterialSlot.Gunmetal,
                Grip = MaterialSlot.Wood,
            },
            Tier.Elite => new Flail
            {
                Hand = "hand.L", Aim = aim, Haft = 0.44f, Ball = 0.13f,
                Shaft = MaterialSlot.Gunmetal, Iron = MaterialSlot.Stone, Grip = MaterialSlot.Wood,
            },
            _ => new WarAxe
            {
                Hand = "hand.L", Aim = new Vector3(0.22f, 0.97f, 0.08f), Size = 1.32f, Roll = -12f, Double = true,
                Haft = MaterialSlot.Wood, Bands = MaterialSlot.Trim, Head = MaterialSlot.Stone,
                Edge = MaterialSlot.Crystal,
            },
        };
    }

    /// <summary>
    /// The fallen knight's colours: dulled cobalt plate under an iron helm, a dulled white shield, bone stalks, plum
    /// flesh and crust, and lime corruption burning in its vents, cracks and eyes.
    /// </summary>
    private static UnitBuild CorruptorPalette(UnitBuild u) => u
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#9b6b8e"))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#41618f")))
            .Style(MaterialSlot.Stone, MutedStyles.Dulled("#868b96"))
            .Style(MaterialSlot.Skin, SurfaceStyle.Matte(Rgb.FromHex("#bfb49c")))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#523660")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#b7bfc4")))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#8c7b63")))
            .Glow(Rgb.FromHex("#9cff4a"))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#9cff4a"), new RampStyle(6,
                0.4f, 0.02f, 10f, 1f)), 0f, 1f, true));

    /// <summary>
    /// The broken tower shield, held low with its bottom edge off the floor: a dulled white board in an iron rim, the
    /// Aegis hex painted in cobalt below the break. The elite's is wider and backed by a slab of dark crust showing
    /// past the break. The champion's is mended whole in a plum rim, its hex repainted large in the middle.
    /// </summary>
    private static TowerShield CorruptorShield(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        bool whole = tier == Tier.Champion;
        Vector2 wide = new(elite ? 1.2f : 1f, elite ? 1.08f : 1f);
        return new TowerShield
        {
            Hand = "hand.R", Face = new Vector3(0.05f, 0f, 1f), Width = 0.56f * wide.X, Height = 0.85f * wide.Y,
            Ground = null, Shift = -0.12f, Standoff = 0.15f, Lattice = null,
            Rim = whole ? MaterialSlot.Trim : MaterialSlot.Gunmetal, RimWidth = 0.05f,
                Break = whole ? null : [.. CorruptorBreak.Select(p => p * wide)], Stain = null,
            Backing = elite ? MaterialSlot.Hair : null, Overhang = 0.04f,
                Crust = elite && !whole ? MaterialSlot.Trim : null,
            Cracks = [.. CorruptorCracks(tier).Select(c => c.Select(p => p * wide).ToArray())],
                Burn = MaterialSlot.Crystal,
            Emblem = MaterialSlot.Armor, EmblemAt = whole ? new Vector2(0.01f, 0.04f) : new Vector2(0.03f,
                -0.13f) * wide,
            EmblemLean = 0.19f, EmblemSize = (whole ? 0.17f : 0.1f) * wide.X,
        };
    }
}
