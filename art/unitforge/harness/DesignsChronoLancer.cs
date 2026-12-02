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
            .Bones(0.92f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        var (aim, span) = LanceGrip(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Armor, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.With(new Greathelm { Metal = MaterialSlot.Plate, Tee = false, Slit = MaterialSlot.Abyss, Glare = ("#5fffd0",
            "#e6fff6") },
            new Cuirass { Plate = elite ? MaterialSlot.Armor : MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Belt = MaterialSlot.Trim, Width = 0.85f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim, Top = 1.1f,
                Hem = 0.6f, Sweep = 50f },
            new ShinGuards { Knees = elite ? MaterialSlot.Armor : null, Sweep = 200f },
            Lance(tier, aim, span));
        if (elite) u.With(new DomePauldrons { Size = 1.25f }, new Cape { Cloth = MaterialSlot.Cloth, Hem = 0.75f,
            Flare = king ? 2f : 1.5f });
        if (king) u.With(new ClockHalo { Centre = new Vector3(0f, 1.72f, -0.2f), Radius = 0.28f, Hands = null,
            Quarters = false });
        return u;
    }

    /// <summary>
    /// Both fists on one diagonal: the rear fist at the belly's middle, the front fist out toward the picture's left
    /// and up the same line, the elbows hung close to the body. The wrists are reached to the diagonal, then the rear
    /// wrist is nudged until the rear fist's own centre, where the shaft passes, sits on the line through the front
    /// fist along the aim.
    /// </summary>
    private static (Vector3 Aim, float Span) LanceGrip(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Vector3 front = Limbs.Head(u, "upper_arm.R") + ScreenPlane.Mirrored(u, -1f, 0.28f,
            0.05f) + (ScreenPlane.Toward(u) * 0.3f);
        Vector3 rear = chest + ScreenPlane.Mirrored(u, -1f, 0.02f, -0.3f) + (ScreenPlane.Toward(u) * 0.3f);
        Vector3 aim = Vector3.Normalize(front - rear);
        float span = Vector3.Distance(front, rear);
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.3f, -0.6f));
        Vector3 held = FistCentre(u, "hand.R", aim);
        for (int pass = 0; pass < 4; pass++)
        {
            Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.3f, -0.6f));
            rear += held - (aim * span) - FistCentre(u, "hand.L", aim);
        }
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.3f, -0.6f));
        return (aim, span);
    }

    /// <summary>Where the fist closed on a haft along <paramref name="aim"/> holds it, in the stance.</summary>
    private static Vector3 FistCentre(UnitBuild u, string hand, Vector3 aim) =>
        StanceSpace.Posed(u, hand, Vector3.Transform(Vector3.Zero, Hands.Grip(u, hand, aim)));

    /// <summary>
    /// The tier's lance: a plain needle with two rings; the leaf-pointed elite with a third; the longest, ringed
    /// heavier.
    /// </summary>
    private static NeedleLance Lance(Tier tier, Vector3 aim, float span)
    {
        return tier switch
        {
            Tier.Standard => new NeedleLance { Aim = aim, Span = span, Above = 1.1f, Below = 0.2f, Rings = [0.4f,
                0.75f] },
            Tier.Elite => new NeedleLance { Aim = aim, Span = span, Above = 1.2f, Below = 0.2f, Rings = [0.35f, 0.65f,
                0.95f],
                Blade = 0.075f },
            _ => new NeedleLance { Aim = aim, Span = span, Above = 1.35f, Below = 0.2f, Rings = [0.4f, 0.75f, 1.1f],
                RingSize = 0.08f, Blade = 0.1f },
        };
    }
}
