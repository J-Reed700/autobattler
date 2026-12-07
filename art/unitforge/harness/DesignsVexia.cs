using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Vexia, The Chrono-Weaver: a tall, slim commander in a deep-teal split tailcoat and fitted teal bodice, a high flared
/// gold gear collar framing a sculpted champagne porcelain mask-helm with burning mint-white visor slits, her left hip
/// carrying a gilt hourglass and her left hand weaving an arc of glowing mint thread while her right hand holds a giant
/// clock-hand war-scythe. Elite adds plated corset/tasset panels, tiered shoulder pauldrons, gauntlets, pointed
/// greaves, and a banded scythe haft; champion adds a crown of five radiating clock hands rising cleanly above the
/// collar and lengthens the tailcoat into a sweeping floor-length split cloak.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CommanderVexia(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1f, 0.86f, "shoulder.L", "shoulder.R")
            .Bones(0.88f * girth, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(0.92f * girth, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(0.9f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Plate, Dulled("#d2c49a", 0.08f))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#55666e")))
            .Style(MaterialSlot.Energy, Capped("#5fffd0"))
            .Scaled(1.1f * tier.Size());
        VexiaPose(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Cloth, ["neck"]);
        VexiaAttire(u, elite, king);
        AttachVexiaBodice(u);
        VexiaCollarAndProps(u, elite, king);
        return u;
    }

    /// <summary>
    /// Squares the shoulders, hips, legs, and head straight-on, then sets the right arm out to hold the scythe and the
    /// left arm forward to weave a glowing thread.
    /// </summary>
    private static void VexiaPose(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.25f, -0.34f) + (toward * 0.2f),
            ScreenPlane.Mirrored(u, -1f, 0.35f, -0.65f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.25f, -0.18f) + (toward * 0.28f),
            ScreenPlane.Mirrored(u, 1f, 0.35f, -0.65f));
        Limbs.Aim(u, "hand.L", ScreenPlane.Mirrored(u, 1f, 0.35f, 0.65f));
        Hands.Curl(u, "hand.L", 45f);
    }

    /// <summary>Mask-helm, bodice, split tailcoat, armour upgrades, and clock-hand war-scythe.</summary>
    private static void VexiaAttire(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Plate, Hem = MaterialSlot.Cloth, Tee = false, Ridge = false,
                Flare = -0.22f, Dome = 0.88f, Visor = 0.022f, VisorSweep = 84f, Recess = MaterialSlot.Abyss,
                Slit = MaterialSlot.Abyss },
            Faces.StraightVisor(),
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.01f,
                Hem = 0.56f, Sweep = 62f, Plated = elite ? MaterialSlot.Armor : null },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = king ? 0.14f : 0.34f, Flare = king ? 2.15f : elite ? 1.75f : 1.5f, Panels = 2 },
            new ClockScythe { Aim = new Vector3(-0.26f, 1f, 0.08f), Swing = ScreenPlane.Across(u) * -1f,
                Above = king ? 0.82f : elite ? 0.78f : 0.72f, Below = 0.6f,
                BladeLength = king ? 0.66f : elite ? 0.6f : 0.54f, BladeWidth = 0.115f, Banded = elite });
        if (elite)
        {
            u.With(
                new PlatePauldrons { Seat = Seat.On("shoulder.L"), Lames = 2, Size = 0.96f },
                new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new Greaves { Plate = MaterialSlot.Armor, Knee = MaterialSlot.Trim, Pointed = true,
                    Sabatons = 1.15f });
        }
        else
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 0.76f },
                new GiltCuffs(),
                new ShinGuards { Plate = MaterialSlot.Cloth, Works = MaterialSlot.Gunmetal, Knees = null,
                    Sweep = 180f });
        }
    }

    /// <summary>
    /// The high flared collar behind the neck with gold gear rim (and a crown of five radiating clock hands on
    /// champion), plus the hip hourglass and left-hand thread loop.
    /// </summary>
    private static void VexiaCollarAndProps(UnitBuild u, bool elite, bool king)
    {
        u.Soft(Shell(MaterialSlot.Cloth, [V(0.105f, 1.44f), V(0.105f, 1.54f)], 0.014f, 360f,
            new Vector2(1f, 0.86f), 90f, 16), Id, "spine.003", "neck");
        Matrix4x4 neck = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, -0.02f), behind: 0.025f);
        u.Rigid("spine.003", Shell(MaterialSlot.Cloth, [V(0.13f, 0f), V(0.175f, 0.11f), V(0.215f, 0.21f)],
            0.014f, 164f, new Vector2(1f, 0.72f), 270f, 16), neck);
        u.Rigid("spine.003", Shell(MaterialSlot.Trim, [V(0.214f, 0.2f), V(0.222f, 0.225f)],
            0.016f, 168f, new Vector2(1f, 0.72f), 270f, 16), neck);
        Matrix4x4 collar = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.54f, -0.02f), behind: 0.15f);
        u.Rigid("spine.003", Clockwork.Gear(MaterialSlot.Trim, 0.185f, 7, 0.036f, 0.02f, 150f), collar);
        if (king)
        {
            Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.83f, 0f), behind: 0.14f);
            for (int k = 0; k < 5; k++)
            {
                float angle = (-60f + (k * 30f)) * MathF.PI / 180f;
                Matrix4x4 ray = Matrix4x4.CreateRotationZ(-angle) * crown;
                u.Rigid("head", Clockwork.Hand(MaterialSlot.Trim, 0.24f, 0.036f, 0.018f), ray);
            }
        }
        VexiaHipHourglass(u, elite);
        VexiaThread(u);
    }

    /// <summary>A small gilt hourglass with glowing mint sand hung on her left hip belt over a dark backing.</summary>
    private static void VexiaHipHourglass(UnitBuild u, bool elite)
    {
        Matrix4x4 hip = At(0.185f, 0.91f, 0.07f);
        u.Rigid("hips", Box(MaterialSlot.Gunmetal, 0.056f, 0.14f, 0.02f, 0.004f), At(0f, 0f, -0.014f) * hip);
        u.Rigid("hips", Cyl(MaterialSlot.Trim, 0.036f, 0.014f, 10), At(0f, 0.075f, 0f) * hip);
        u.Rigid("hips", Cyl(MaterialSlot.Trim, 0.036f, 0.014f, 10), At(0f, -0.075f, 0f) * hip);
        u.Rigid("hips", Tube(MaterialSlot.Energy, [new(0, -0.06f, 0), new(0, 0, 0), new(0, 0.06f, 0)],
            [0.024f, 0.009f, 0.022f], 8), hip);
        if (elite) u.Rigid("hips", Box(MaterialSlot.Trim, 0.044f, 0.024f, 0.036f, 0.005f), hip);
    }

    /// <summary>A glowing mint thread loop arched cleanly above her left fingers.</summary>
    private static void VexiaThread(UnitBuild u)
    {
        Vector3[] loop =
        [
            new(0.79f, 1.47f, -0.066f), new(0.84f, 1.65f, 0.03f),
            new(1.01f, 1.61f, 0.0f), new(0.96f, 1.47f, -0.045f),
            new(0.83f, 1.47f, -0.066f),
        ];
        u.Rigid("hand.L", Tube(MaterialSlot.Energy, loop, 0.017f, 6), Id);
    }

    /// <summary>
    /// Fitted teal bodice with a gold waist girdle projected in a level viewer-aligned frame on <c>hips</c> so the
    /// belt and its front V-point sit dead-centre across the waist midline on all tiers.
    /// </summary>
    private static void AttachVexiaBodice(UnitBuild u)
    {
        const float T = 0.016f, Point = 0.04f;
        Vector2 plan = new(1f, 0.92f);
        string[] torso = ["spine.003", "spine.002", "spine.001", "hips"];
        Vector2[] fall = [V(0.176f, 1.02f), V(0.172f, 1.1f), V(0.192f, 1.2f), V(0.214f, 1.3f), V(0.206f, 1.37f)];
        Matrix4x4 waist = At(-0.014f, 0f, 0f) * Symmetry.ChestFrame(u, 1.02f, 0f, "hips");
        float Dip(float ang, float front)
        {
            float d = MathF.Atan2(MathF.Sin(ang - front), MathF.Cos(ang - front));
            return Point * MathF.Max(0f, 1f - (MathF.Abs(d) / (58f * MathF.PI / 180f)));
        }
        Vector2[] plateShell =
        [
            fall[0] with { X = fall[0].X - T }, fall[0], .. fall[1..^1], fall[^1],
            fall[^1] with { X = fall[^1].X - T }, fall[0] with { X = fall[0].X - T },
        ];
        u.Soft(Shape.Lathe(MaterialSlot.Armor, plateShell, 28, smoothProfile: false, faceted: false, radii: plan,
            sweepDegrees: 360f, startDegrees: -90f,
            dipY: (k, ang) => k is 0 or 1 or 7 ? Dip(ang, MathF.PI * 0.5f) : 0f), Id, torso);
        float r = fall[0].X;
        Vector2[] girdle =
        [
            V(r - 0.008f, -0.026f), V(r + 0.024f, -0.024f),
            V(r + 0.024f, 0.024f), V(r - 0.008f, 0.026f),
            V(r - 0.008f, -0.026f),
        ];
        u.Rigid("hips", Shape.Lathe(MaterialSlot.Trim, girdle, 28, smoothProfile: false, faceted: false, radii: plan,
            sweepDegrees: 360f, startDegrees: -90f, dipY: (_, ang) => Dip(ang, MathF.PI * 0.5f)), waist);
    }
}
