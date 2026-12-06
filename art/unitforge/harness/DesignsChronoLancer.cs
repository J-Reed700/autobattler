using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Chrono Lancer: a slim sprinter in a light teal harness, both fists on a needle-thin lance thrust up and out across
/// the picture on a diagonal, floating gilt rings turned round the shaft and its point burning mint. A champagne close
/// helm with a burning visor slit hides the face; teal shin guards cap the legs under a deep-teal tabard. The elite
/// swells the point into a glowing leaf, adds a ring, plates the harness and shoulders and hangs a flared cape; the
/// champion lengthens the lance and hangs a gilt clock-face halo behind the helm.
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
        u.With(new Greathelm { Metal = MaterialSlot.Plate, Tee = false, Slit = MaterialSlot.Abyss, Glare = ("#5fffd0",
            "#e6fff6") },
            new Cuirass { Plate = elite ? MaterialSlot.Armor : MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Belt = MaterialSlot.Trim, Width = 0.85f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.1f,
                Hem = 0.6f, Sweep = 50f },
            new ShinGuards { Knees = elite ? MaterialSlot.Armor : null, Sweep = 200f },
            Lance(tier, aim, span));
        if (elite) u.With(new DomePauldrons { Screen = true, Size = 1.20f }, new Cape { Cloth = MaterialSlot.Cloth, Hem = 0.75f,
            Flare = king ? 2f : 1.5f });
        if (king) u.With(new ClockHalo { Centre = new Vector3(0f, 1.72f, -0.2f), Radius = 0.28f, Hands = null,
            Quarters = false });
        return u;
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
