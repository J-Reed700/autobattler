using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// CHRONOS-4, Time Architect: a tall brass-and-teal clockwork automaton whose open torso is a three-ring
/// armillary cage spinning around a tall glowing mint chronal core. A smooth champagne automaton dome head
/// with a symmetric glowing mint visor slit sits over a shoulder yoke, flanked by two mechanical dorsal
/// sub-arms gripping brass astrolabe calipers and two lower primary arms gripping a brass drafting compass
/// and set square over a six-panel teal plate skirt and brass-plated legs. Elite adds shoulder pauldrons,
/// gauntlets, pointed greaves, heavier armillary rings with cardinal gear lugs, and braced drafting tools;
/// champion crowns the dome with a ten-to-two clock-hand halo, glowing calibration tips, and a flared
/// deep-teal split tailcoat.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Chronos4(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = Chronos4Palette(new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Idle_Loop", 0.3f)
            .Bones(1f, 0.94f, "shoulder.L", "shoulder.R")
            .Bones(0.95f * girth, 1.05f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(0.94f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f, 1.08f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.15f * tier.Size()));
        Chronos4Pose(u);
        Chronos4Body(u, elite, king);
        Chronos4Limbs(u, elite);
        Chronos4ArmsAndTools(u, elite, king);
        return u;
    }

    private static UnitBuild Chronos4Palette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#3f8a86", 0.06f))
        .Style(MaterialSlot.Plate, Dulled("#d2c49a", 0.06f))
        .Style(MaterialSlot.Trim, Dulled("#e0b452", 0.05f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
        .Style(MaterialSlot.Gunmetal, Dulled("#3c4a50", 0.06f))
        .Style(MaterialSlot.Energy, Capped("#5fffd0"))
        .Backdropped(Rgb.FromHex("#0f262b"));

    /// <summary>
    /// Squares hips, legs, and head straight-on, levels shoulders, and lowers both primary arms
    /// symmetrically to hold the compass and set square clear of the open armillary torso.
    /// </summary>
    private static void Chronos4Pose(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 20f, headOn: true);
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, sh - chest) - 0.34f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.25f, rise) + (toward * 0.22f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.38f, -0.65f));
        }
    }

    private static void Chronos4Body(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new GearCrestHelm
            {
                Metal = MaterialSlot.Plate, Crest = MaterialSlot.Trim, Visor = MaterialSlot.Abyss,
                CrestSize = 0f, Brow = false, Dome = 0.94f, VisorReach = 0.64f,
            },
            Faces.StraightVisor(y: 1.703f, z: 0.123f),
            new ArmillaryTorso
            {
                Radius = elite ? 0.194f : 0.184f, RingTube = elite ? 0.024f : 0.022f, Lugs = elite,
                CoreSize = new Vector2(0.050f, 0.074f),
            });
        u.Rigid("head", Cyl(MaterialSlot.Gunmetal, 0.088f, 0.045f, 12), At(0f, 1.52f, 0.02f));
        if (elite)
        {
            u.With(new DomePauldrons { Seat = Seat.On("shoulder.L"), Screen = true, Plate = MaterialSlot.Armor,
                Size = 1.18f });
        }
        if (king)
        {
            u.With(
                new ClockHalo { Centre = new Vector3(0f, 1.91f, -0.22f), Radius = 0.25f, Hour = 300f, Minute = 60f,
                    Quarters = true },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.2f,
                    Flare = 1.65f, Panels = 2 });
        }
    }

    private static void Chronos4Limbs(UnitBuild u, bool elite)
    {
        Vector3 uaH = u.Rig.Head[u.Rig["upper_arm.L"]], uaT = u.Rig.Tail[u.Rig["upper_arm.L"]];
        u.Pair("upper_arm.L", Tube(MaterialSlot.Armor, [uaH, uaT], [0.056f, 0.048f], 10), Id);
        u.Pair("upper_arm.L", Ball(MaterialSlot.Gunmetal, 0.046f, 8), At(uaT));
        Vector3 faH = u.Rig.Head[u.Rig["forearm.L"]], faT = u.Rig.Tail[u.Rig["forearm.L"]];
        u.Pair("forearm.L", Tube(MaterialSlot.Armor, [faH, faT], [0.046f, 0.038f], 10), Id);
        Chronos4Hands(u);
        Vector3 thH = u.Rig.Head[u.Rig["thigh.L"]], thT = u.Rig.Tail[u.Rig["thigh.L"]];
        u.Pair("thigh.L", Tube(MaterialSlot.Gunmetal, [thH, thT], [0.068f, 0.056f], 10), Id);
        u.Pair("thigh.L", Ball(MaterialSlot.Gunmetal, 0.052f, 8), At(thT));
        Vector3 shH = u.Rig.Head[u.Rig["shin.L"]], shT = u.Rig.Tail[u.Rig["shin.L"]];
        u.Pair("shin.L", Tube(MaterialSlot.Gunmetal, [shH, shT], [0.052f, 0.04f], 10), Id);
        Chronos4SkirtAndLegs(u, elite);
    }

    private static void Chronos4SkirtAndLegs(UnitBuild u, bool elite)
    {
        string[] hang = ["hips", "thigh.L", "thigh.R"];
        float len = elite ? 0.42f : 0.38f;
        u.Soft(Shell(MaterialSlot.Cloth, [V(0.145f, 1.0f - len + 0.04f), V(0.145f, 1.01f)],
            0.012f, 360f, new Vector2(1f, 0.84f), 90f, 18), Id, hang);
        u.Rigid("hips", Shell(MaterialSlot.Trim, [V(0.168f, 0.99f), V(0.168f, 1.035f)], 0.018f, 360f,
            new Vector2(1f, 0.84f), 90f, 18), Id);
        foreach (float deg in new[] { 40f, 90f, 140f, 220f, 270f, 320f })
        {
            float rad = deg * MathF.PI / 180f;
            var plate = Slab(MaterialSlot.Armor, 0.016f, 0.004f,
                V(-0.075f, 0f), V(0.075f, 0f), V(0.048f, -len), V(0f, -len - 0.036f), V(-0.048f, -len));
            Matrix4x4 at = Rot(14f, 0f, 0f) * Matrix4x4.CreateRotationY((MathF.PI / 2f) - rad)
                * At(0.175f * MathF.Cos(rad), 1.01f, 0.145f * MathF.Sin(rad));
            u.Soft(plate, at, hang);
        }
        if (elite)
        {
            u.With(new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = true, Sabatons = 1.12f });
            return;
        }
        u.With(new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal, Knees = MaterialSlot.Armor,
            Sweep = 210f });
        Vector3 ftH = u.Rig.Head[u.Rig["foot.L"]], toT = u.Rig.Tail[u.Rig["toe.L"]];
        u.Pair("foot.L", Tube(MaterialSlot.Gunmetal, [ftH, toT], [0.048f, 0.036f], 8), Id);
    }

    private static void Chronos4Hands(UnitBuild u)
    {
        Vector3 wrist = u.Rig.Head[u.Rig["hand.L"]];
        u.Pair("hand.L", Box(MaterialSlot.Plate, 0.038f, 0.03f, 0.058f, 0.01f),
            At(wrist + new Vector3(0.016f, 0f, 0f)));
        foreach (string f in Hands.Fingers.Append("thumb"))
        {
            for (int k = 1; k <= 3; k++)
            {
                string bone = $"{f}.0{k}.L";
                Vector3 a = u.Rig.Head[u.Rig[bone]], b = u.Rig.Tail[u.Rig[bone]];
                u.Pair(bone, Tube(MaterialSlot.Plate, [a, b], [0.012f, 0.009f], 5), Id);
            }
        }
    }

    private static void Chronos4ArmsAndTools(UnitBuild u, bool elite, bool king)
    {
        Vector3 toward = ScreenPlane.Toward(u);
        if (elite)
        {
            u.With(new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true });
        }
        else
        {
            u.With(new GiltCuffs());
        }
        u.With(
            new DorsalSubArms
            {
                Spread = elite ? 0.54f : 0.50f, Lift = 0.07f, Girth = elite ? 1.12f : 1f,
                TipGlow = king ? MaterialSlot.Energy : null,
            },
            new DraftingCompass
            {
                Hand = "hand.R",
                Aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.74f, 0.66f) + (toward * 0.1f)),
                Length = elite ? 0.52f : 0.47f,
                Spread = elite ? 36f : 32f,
                ArcBrace = elite,
                TipGlow = king ? MaterialSlot.Energy : null,
            },
            new SetSquare
            {
                Hand = "hand.L",
                Aim = Vector3.Normalize(ScreenPlane.Mirrored(u, 1f, 0.42f, 0.9f) + (toward * 0.1f)),
                Size = elite ? 0.34f : 0.30f,
                Brace = elite,
                EdgeGlow = king ? MaterialSlot.Energy : null,
            });
    }
}
