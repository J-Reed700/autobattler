using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Vector Interceptor (Kinetic skirmisher): a lean jet-pack trooper in a slate flight suit plated with crimson armour
/// and orange trim stripes, under a sleek crimson pilot helm whose twin visor slits burn orange-white. A swept
/// delta-wing jet pack with twin splayed afterburners centres behind his shoulders, and twin steel wing-blades are
/// gripped reverse-style out and down from both gauntleted fists, clear of his arms and legs. The elite armours the
/// wing roots and afterburner cowls, adds shoulder pauldrons, thigh plates and knee guards, and steps up to longer
/// swept falchion blades; the champion raises a centred vertical vector tail fin between the wings, fires twin
/// afterburner plumes, and carries signature gun-steel aero-blades with glowing energy fullers.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VectorInterceptor(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(0.95f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1f, "upper_arm.L", "upper_arm.R")
            .Bones(1.04f * girth, 1f, "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, Dulled("#ee9a3a"))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        InterceptorGuard(u);
        u.Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R");
        AttachInterceptorGear(u, tier, elite);
        return u;
    }

    private static void AttachInterceptorGear(UnitBuild u, Tier tier, bool elite)
    {
        u.With(new GearCrestHelm { CrestSize = 0f, Metal = MaterialSlot.Armor, Crest = MaterialSlot.Armor,
                Visor = MaterialSlot.Abyss },
            Faces.PilotVisor(),
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 0.9f,
                Belt = MaterialSlot.Gunmetal },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gunmetal,
                Top = 1.04f, Hem = 0.76f, Sweep = 60f, Depth = 0.85f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new ShinGuards { Plate = MaterialSlot.Armor, Knees = elite ? MaterialSlot.Armor : null,
                Sweep = 220f, Girth = 1.15f },
            InterceptorPack(tier));
        u.With(InterceptorBlades(u, tier));
        if (elite) u.With(new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = 1, Size = 0.9f },
            new Tassets { Size = 0.88f, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = null });
    }

    /// <summary>
    /// Mirrored skirmisher guard: upper arms angled out, forearms brought forward so both fists stand clear of the
    /// torso and jet pack, ready to sweep the twin blades out and down.
    /// </summary>
    private static void InterceptorGuard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.34f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.24f, rise) + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.35f, -0.55f));
        }
    }

    private static DeltaWingPack InterceptorPack(Tier tier) => new()
    {
        Span = tier == Tier.Champion ? 0.84f : tier >= Tier.Elite ? 0.72f : 0.66f,
        NozzleLength = tier == Tier.Champion ? 0.25f : 0.2f,
        RootPlate = tier >= Tier.Elite ? MaterialSlot.Armor : null,
        Cowl = tier >= Tier.Elite ? MaterialSlot.Plate : null,
        TipLight = MaterialSlot.Energy,
        TailFin = tier == Tier.Champion ? 0.52f : 0f,
        Flare = tier == Tier.Champion ? 0.20f : 0f,
    };

    private static LongKnife[] InterceptorBlades(UnitBuild u, Tier tier)
    {
        Vector2[] falchion = [new(0.55f, 0f), new(1.05f, 0.68f), new(0.85f, 0.9f), new(-0.2f, 1f), new(-0.75f, 0.78f),
            new(-0.55f, 0f)];
        Vector2[] vector = [new(0.45f, 0f), new(1.15f, 0.52f), new(1.05f, 0.85f), new(0f, 1f), new(-0.85f, 0.82f),
            new(-0.5f, 0f)];
        return [.. new[] { 1f, -1f }.Select(side => new LongKnife
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.78f, -0.7f),
            Face = ScreenPlane.Toward(u),
            Steel = tier == Tier.Champion ? MaterialSlot.Gunmetal : MaterialSlot.Plate,
            Fittings = MaterialSlot.Trim,
            Fuller = tier == Tier.Champion ? MaterialSlot.Energy : null,
            Blade = tier switch
            {
                Tier.Standard => new Vector2(0.32f, 0.075f),
                Tier.Elite => new Vector2(0.42f, 0.11f),
                _ => new Vector2(0.54f, 0.135f),
            },
            Outline = tier switch
            {
                Tier.Standard => LongKnife.Knife,
                Tier.Elite => falchion,
                _ => vector,
            },
            Thickness = tier == Tier.Standard ? 0.016f : 0.02f,
        })];
    }
}
