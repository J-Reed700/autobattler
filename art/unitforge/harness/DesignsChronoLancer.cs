using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono Lancer: a slim sprinter in a light teal harness, both fists on a needle-thin lance thrust up and out across
/// the picture on a diagonal, floating gilt rings turned round the shaft and its point burning mint. Helmet progression
/// steps clearly across tiers: the standard wears a humble low-profile steel scout sallet over a deep-teal face-wrap;
/// the elite upgrades to a visored teal armored lancer helm with gilded brow band and ridge crest; the champion wears
/// a grand champagne-and-gold Chrono Lancer greathelm with swept brow-wings, temporal crest and a gilt clock-face halo.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronoLancer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono).Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#26606a")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#d2c49a")))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#76878e")))
            .Style(MaterialSlot.Energy, Capped("#4fe8b8"))
            .Bones(0.94f, 1.18f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f, 1.16f, "hand.L", "hand.R")
            .Bones(1.52f, 1.18f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(tier.Size());
        AlignChest(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        var (aim, span) = LanceGrip(u);
        u.Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Armor, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        ChronoLancerKit(u, tier, elite, king, aim, span);
        return u;
    }

    private static void ChronoLancerKit(UnitBuild u, Tier tier, bool elite, bool king, Vector3 aim, float span)
    {
        u.With(ChronoLancerHelm(tier),
            new Cuirass { Plate = elite ? MaterialSlot.Armor : MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Belt = MaterialSlot.Trim, Width = 0.85f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.1f,
                Hem = 0.6f, Sweep = 50f },
            new ShinGuards { Knees = elite ? MaterialSlot.Armor : null, Sweep = 200f },
            Lance(tier, aim, span));
        ChronoLancerHelmDetails(u, tier);
        if (elite) u.With(new DomePauldrons { Screen = true, Size = 1.20f }, new Cape { Cloth = MaterialSlot.Cloth, Hem = 0.75f,
            Flare = king ? 2f : 1.5f });
        if (king) u.With(new ClockHalo { Centre = new Vector3(0f, 1.74f, -0.22f), Radius = 0.30f, Hands = null,
            Quarters = false });
    }

    private static Greathelm ChronoLancerHelm(Tier tier) => tier switch
    {
        Tier.Standard => new Greathelm
        {
            Metal = MaterialSlot.Cloth, Trim = MaterialSlot.Gunmetal, Hem = MaterialSlot.Cloth,
            Dome = 0.74f, Drop = 0.90f, Ridge = false, Brow = 0.002f, Tee = false,
            Slit = MaterialSlot.Abyss, Glare = ("#5fffd0", "#e6fff6"),
        },
        Tier.Elite => new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
            Dome = 0.96f, Drop = 0.96f, Flare = 0.08f, Ridge = true, Brow = 0.010f, Tee = false,
            Slit = MaterialSlot.Abyss, Glare = ("#5fffd0", "#e6fff6"),
        },
        _ => new Greathelm
        {
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
            Dome = 1.04f, Drop = 1.0f, Flare = 0.14f, Ridge = true, Brow = 0.014f, Tee = false,
            Nasal = MaterialSlot.Trim, Slit = MaterialSlot.Abyss, Glare = ("#5fffd0", "#e6fff6"),
        },
    };

    /// <summary>
    /// Tier-specific helmet geometry layered onto the squared head: T1 steel scout sallet bowl and short brim;
    /// T2 armored brow peak and modest lancer crest; T3 grand gilded chevron brow, swept lancer wings and crest.
    /// </summary>
    private static void ChronoLancerHelmDetails(UnitBuild u, Tier tier)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0f));
        if (tier == Tier.Standard)
        {
            // Lower-level steel scout sallet cap sitting above the dark-teal cloth face wrap, with solid rim band.
            u.Rigid("head", Dome(MaterialSlot.Gunmetal, 0.118f, 0.088f, seg: 18, ellipse: new(1f, 1.12f)),
                At(0f, 0.042f, -0.004f) * frame);
            u.Rigid("head", Shell(MaterialSlot.Gunmetal, [V(0.122f, 0.026f), V(0.124f, 0.056f)], 0.018f, 360f,
                new(1f, 1.12f), 90f, 20), At(0f, 0f, -0.004f) * frame);
            return;
        }
        if (tier == Tier.Elite)
        {
            // Mid-tier gilded lancer brow-peak and modest swept crown ridge.
            Vector2[] brow = [V(-0.112f, 0.036f), V(0f, 0.022f), V(0.112f, 0.036f), V(0.102f, 0.064f), V(-0.102f, 0.064f)];
            Vector2[] fin = [V(-0.026f, 0.125f), V(0.026f, 0.125f), V(0.018f, 0.215f), V(0f, 0.245f), V(-0.018f, 0.215f)];
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.046f, 0.006f, brow), At(0f, 0f, 0.095f) * frame);
            u.Rigid("head", Slab(MaterialSlot.Plate, 0.145f, 0.006f, fin), At(0f, 0f, -0.01f) * frame);
            return;
        }
        ChronoLancerChampionHelm(u, frame);
    }

    private static void ChronoLancerChampionHelm(UnitBuild u, Matrix4x4 frame)
    {
        // Grand Champion Chrono Lancer greathelm: sculpted gilded V-brow, glowing mint spear-crest, and swept brow-wings.
        Vector2[] brow =
        [
            V(-0.128f, 0.038f), V(0f, 0.018f), V(0.128f, 0.038f),
            V(0.118f, 0.076f), V(0f, 0.092f), V(-0.118f, 0.076f),
        ];
        Vector2[] crest = [V(-0.040f, 0.135f), V(0.040f, 0.135f), V(0.026f, 0.245f), V(0f, 0.305f), V(-0.026f, 0.245f)];
        Vector2[] core = [V(-0.015f, 0.160f), V(0.015f, 0.160f), V(0.010f, 0.235f), V(0f, 0.268f), V(-0.010f, 0.235f)];
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.056f, 0.006f, brow), At(0f, 0f, 0.098f) * frame);
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.165f, 0.006f, crest), At(0f, 0f, -0.01f) * frame);
        u.Rigid("head", Slab(MaterialSlot.Energy, 0.175f, 0.004f, core), At(0f, 0f, -0.006f) * frame);
        Vector2[] wing =
        [
            V(0.105f, 0.034f), V(0.188f, 0.058f), V(0.232f, 0.112f),
            V(0.168f, 0.102f), V(0.102f, 0.078f),
        ];
        Vector2[] cheek = [V(0.096f, 0.014f), V(0.142f, -0.008f), V(0.132f, -0.108f), V(0.090f, -0.142f)];
        Symmetry.Pair(u, "head", [
            Slab(MaterialSlot.Armor, 0.092f, 0.006f, cheek).Moved(At(0f, 0f, 0.016f)),
            Slab(MaterialSlot.Trim, 0.024f, 0.004f, wing).Moved(At(0f, 0f, -0.008f)),
        ], Id, frame);
    }

    /// <summary>
    /// Martial two-handed spear guard (middle/ready guard): the lead hand (right) sits forward at chest height as the
    /// steering fulcrum, while the rear hand (left) anchors naturally back at the left hip for thrust leverage—wide
    /// shoulder-plus separation along a ready diagonal with both elbows bent naturally down and clear of the torso.
    /// </summary>
    private static (Vector3 Aim, float Span) LanceGrip(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.34f, -0.08f) + (toward * 0.22f);
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.34f, -0.35f) + (toward * 0.10f);
        Vector3 aim = Vector3.Normalize(front - rear);
        float span = Vector3.Distance(front, rear);
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.35f, -0.65f));
        Vector3 held = FistCentre(u, "hand.R", aim);
        for (int pass = 0; pass < 4; pass++)
        {
            Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.40f, -0.60f));
            rear += held - (aim * span) - FistCentre(u, "hand.L", aim);
        }
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.40f, -0.60f));
        Vector3 pFront = FistCentre(u, "hand.R", aim);
        Vector3 pRear = FistCentre(u, "hand.L", aim);
        return (Vector3.Normalize(pFront - pRear), Vector3.Distance(pFront, pRear));
    }

    /// <summary>Where the fist closed on a haft along <paramref name="aim"/> holds it, in the stance.</summary>
    private static Vector3 FistCentre(UnitBuild u, string hand, Vector3 aim) =>
        StanceSpace.Posed(u, hand, Vector3.Transform(Vector3.Zero, Hands.Grip(u, hand, aim)));

    /// <summary>
    /// The tier's lance with authentic counterbalanced spear proportions (rear butt behind the driving hand, wide grip
    /// span, vamplate and rings ahead of the lead hand): a plain needle with two rings; the leaf-pointed elite with a
    /// third; the longest, ringed heavier.
    /// </summary>
    private static NeedleLance Lance(Tier tier, Vector3 aim, float span)
    {
        return tier switch
        {
            Tier.Standard => new NeedleLance { Aim = aim, Span = span, Above = 0.84f, Below = 0.34f, Rings = [0.32f,
                0.58f] },
            Tier.Elite => new NeedleLance { Aim = aim, Span = span, Above = 0.96f, Below = 0.38f, Rings = [0.28f, 0.52f,
                0.76f],
                Blade = 0.075f },
            _ => new NeedleLance { Aim = aim, Span = span, Above = 1.08f, Below = 0.40f, Rings = [0.32f, 0.58f, 0.86f],
                RingSize = 0.08f, Blade = 0.1f },
        };
    }
}
