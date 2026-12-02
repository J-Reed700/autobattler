using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Arc Sentinel: a broad-chested watch-knight in plain cobalt plate with white, gold-edged pauldrons, under a plain
/// white box helm with a dark hem and a dark visor band in which two cyan eyes burn; a steel arc projector sleeved over
/// his bent right forearm like a cannon, cuffed in cobalt, is levelled at the enemy, a frozen bolt leaping from the
/// prongs at its muzzle, and a white hex targe standing on a point is strapped to his left forearm, carried across the
/// chest with the pauldron above it. A lightning-rod mast rises from a small clamp low behind his left shoulder,
/// through brass insulators to two steel prongs with a spark between them. Each tier heavies the projector and
/// lengthens its bolt, raises the mast and widens its fork, and steps up the targe: steel-rimmed, then bigger and
/// gold-rimmed, then a plate of hardlight. The elite sleeves the projector to the elbow and plates its top, adds a
/// white plackart, a third pauldron lame and an insulator; the champion's two-lame pauldrons grow larger instead, and
/// its projector is bound in burning coils behind a gold focusing ring, and a white war banner charged with the cobalt
/// hex flies from the top of its mast.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ArcSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.18f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.15f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Crystal, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#3ee8ff"), new RampStyle(6,
                0.4f, 0.06f, 10f, 1.1f)), 0f, 1f, true))
            .Style(MaterialSlot.Bone, SurfaceStyle.Metal(Rgb.FromHex("#8d97a8")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        SentinelAim(u);
        ArcMast mast = SentinelMast(tier);
        u.With(SentinelHelm,
            new Breastplate { Trim = MaterialSlot.Armor, Keel = null, Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Plate = MaterialSlot.Plate, Lames = tier == Tier.Elite ? 3 : 2,
                Size = tier == Tier.Champion ? 1.2f : elite ? 1.1f : 1f },
            new Rerebraces { Trim = MaterialSlot.Gunmetal },
            new Gauntlets { Sides = Sides.Left, Trim = MaterialSlot.Gunmetal },
            new Gauntlets { Sides = Sides.Right, Trim = MaterialSlot.Gunmetal,
                Couter = elite ? MaterialSlot.Armor : null },
            SentinelProjector(tier), mast,
            new Tassets { Size = 0.88f, Trim = MaterialSlot.Armor }, new Greaves { Trim = MaterialSlot.Gunmetal,
                Knee = MaterialSlot.Armor, Pointed = true },
            new HexTarge
            {
                Arm = "forearm.L", Mount = new Vector3(0.74f, 1.441f, -0.068f), Face = new Vector3(0.25f, 0f, 1f),
                    Radius = elite ? 0.22f : 0.19f, Standoff = 0.14f, Pointy = true,
                Board = tier == Tier.Champion ? MaterialSlot.Stone : MaterialSlot.Plate,
                    Rim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal, RimWidth = elite ? 0.04f : 0.03f,
                    Depth = elite ? 0.04f : 0.026f,
            });
        if (tier == Tier.Champion) u.With(new PoleBanner { Bone = mast.Bone, Hang = Vector3.Lerp(mast.Mount,
            mast.Top(u), 0.93f), Lean = mast.Lean, Clear = 0.09f, Width = 0.22f, Height = 0.34f,
            Cloth = MaterialSlot.Plate, Charge = MaterialSlot.Armor });
        return u;
    }

    /// <summary>
    /// The stance: the collarbones squared and both upper arms hanging out at the same angle, the right forearm
    /// levelled at the enemy with the projector, the left forearm brought forward at the waist with the targe at its
    /// wrist.
    /// </summary>
    private static void SentinelAim(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.45f, -0.85f, 0.3f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.7f, 0.12f, 0.7f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.45f, -0.85f, 0.3f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.3f, 0.2f, 0.93f));
    }

    /// <summary>
    /// The projector, heavier each tier: a slim barrel; a fat one sleeved to the elbow, plated along its top, throwing
    /// a longer bolt; then one wrapped in burning coils behind a gold focusing ring.
    /// </summary>
    private static ArcProjector SentinelProjector(Tier tier) => tier switch
    {
        Tier.Standard => new ArcProjector { Radius = 0.085f, Rear = 0.1f, Reach = 0.26f, Housing = MaterialSlot.Bone,
            Face = MaterialSlot.Abyss, Cuff = MaterialSlot.Armor, Glow = MaterialSlot.Crystal },
        Tier.Elite => new ArcProjector { Radius = 0.105f, Rear = 0.01f, Reach = 0.34f, Housing = MaterialSlot.Bone,
            Face = MaterialSlot.Abyss, Cuff = MaterialSlot.Armor, Spine = MaterialSlot.Armor,
            Glow = MaterialSlot.Crystal },
        _ => new ArcProjector { Radius = 0.115f, Rear = 0.01f, Reach = 0.42f, Housing = MaterialSlot.Bone,
            Face = MaterialSlot.Abyss, Cuff = MaterialSlot.Armor, Spine = MaterialSlot.Armor,
            Bands = MaterialSlot.Crystal, Focus = MaterialSlot.Trim, Glow = MaterialSlot.Crystal },
    };

    /// <summary>
    /// The mast, leaning out from its pack: taller each tier with a wider fork, the elite's with a third insulator.
    /// </summary>
    private static ArcMast SentinelMast(Tier tier) => new()
    {
        Mount = new Vector3(0.12f, 1.3f, -0.2f), Lean = new Vector3(0.22f, 1f, 0f), Pack = new Vector3(0.09f, 0.12f,
            0.06f), Clamp = MaterialSlot.Bone, Length = 0.5f + (0.1f * (int)tier), Rings = 2 + Math.Min((int)tier, 1),
            Collar = 0.08f, Radius = 0.033f,
        Pole = MaterialSlot.Bone, Insulators = MaterialSlot.Trim, Prongs = MaterialSlot.Gunmetal,
            Tines = 0.16f + (0.03f * (int)tier), Spread = 55f, Glow = MaterialSlot.Crystal,
    };

    /// <summary>
    /// The Sentinel's helm: a plain shallow white box, flaring a little at the rim, its tall dark visor band in a
    /// recess at mid-height, swept no wider than the helm's face so neither end pokes past its outline, a single white
    /// line burning in it, the helm turned straight out. Its rim is hemmed dark: a white rim runs into the white
    /// pauldrons and sinks the helm between the shoulders.
    /// </summary>
    private static Greathelm SentinelHelm => new()
    {
        Metal = MaterialSlot.Plate, Trim = MaterialSlot.Plate, Flat = true, Dome = 0.7f, Drop = 0.6f, Ridge = false,
            Brow = 0.012f, Tee = false, Flare = 0.12f,
        Visor = 0.036f, VisorSweep = 84f, Slit = MaterialSlot.Energy, Recess = MaterialSlot.Gunmetal,
            Hem = MaterialSlot.Gunmetal,
    };
}
