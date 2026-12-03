using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// NYX-0, Chrono Valkyrie: a heroic android valkyrie standing square with eight radial gold clock-hand dial wings
/// fanned across 232 degrees behind her shoulders, a swept-winged champagne helm with a crisp burning mint-white visor
/// slit, teal breastplate over a six-panel tapered plate skirt, and a double-ended clock-hand glaive gripped in her
/// right hand. Elite adds a plackart over the breastplate, tiered shoulder pauldrons, gauntlets, pointed greaves, and
/// thickened glaive blades and wings; champion keeps all of it and adds a tall valkyrie crown of five clock hands plus
/// a sweeping floor-length split cloak.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SovereignValkyrie(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.1f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1f, 0.94f, "shoulder.L", "shoulder.R")
            .Bones(0.95f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(0.96f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Plate, Dulled("#d2c49a", 0.08f))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#55666e")))
            .Style(MaterialSlot.Energy, Capped("#5fffd0"))
            .Scaled(1.15f * tier.Size());
        ValkyriePose(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Cloth, ["neck"]);
        ValkyrieHelmAndArmor(u, elite, king);
        ValkyrieWingsAndGlaive(u, elite, king);
        return u;
    }

    /// <summary>
    /// Squares the hips, legs, and head straight-on, levels the shoulders, raises the right fist out to wield the
    /// double glaive diagonally, and braces the left fist at the hip.
    /// </summary>
    private static void ValkyriePose(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.33f, -0.24f) + (toward * 0.24f),
            ScreenPlane.Mirrored(u, -1f, 0.38f, -0.65f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.24f, -0.34f) + (toward * 0.22f),
            ScreenPlane.Mirrored(u, 1f, 0.35f, -0.65f));
        Hands.Curl(u, "hand.L", 70f);
    }

    /// <summary>Winged champagne android helm, bodice/breastplate, six-plate valkyrie skirt, and tier armour.</summary>
    private static void ValkyrieHelmAndArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Plate, Hem = MaterialSlot.Cloth, Tee = false, Ridge = false,
                Flare = -0.2f, Dome = 0.9f, Visor = 0.022f, VisorSweep = 88f, Recess = MaterialSlot.Abyss,
                Slit = MaterialSlot.Abyss },
            Faces.StraightVisor());
        Matrix4x4 helm = ViewerFrame.On(u, "head", new Vector3(0f, 1.76f, 0f), behind: 0.02f);
        foreach (float side in new[] { 1f, -1f })
        {
            Shape wing = Slab(MaterialSlot.Trim, 0.016f, 0.004f,
                V(0f, -0.02f), V(0.095f * side, 0.05f), V(0.145f * side, 0.11f),
                V(0.06f * side, 0.075f), V(0f, 0.03f));
            u.Rigid("head", wing, At(0.095f * side, 0f, 0f) * helm);
        }
        if (elite)
        {
            u.With(new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                    Plackart = MaterialSlot.Armor },
                new PlatePauldrons { Seat = Seat.On("shoulder.L"), Lames = 2, Size = 1.02f },
                new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new Greaves { Plate = MaterialSlot.Armor, Knee = MaterialSlot.Trim, Pointed = true,
                    Sabatons = 1.18f });
        }
        else
        {
            u.With(new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 0.96f },
                new GiltCuffs(),
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal, Knees = null,
                    Sweep = 180f });
        }
        ValkyriePlateSkirt(u, elite);
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.16f,
                Flare = 2.0f, Panels = 2 });
        }
    }

    /// <summary>Six tapered plate skirt panels over a dark cloth underskirt, belted in gold at the waist.</summary>
    private static void ValkyriePlateSkirt(UnitBuild u, bool elite)
    {
        string[] hang = ["hips", "thigh.L", "thigh.R"];
        float len = elite ? 0.44f : 0.4f;
        u.Soft(Shell(MaterialSlot.Cloth, [V(0.185f, 1.0f - len + 0.04f), V(0.175f, 1.01f)],
            0.012f, 360f, new Vector2(1f, 0.82f), 90f, 18), Id, hang);
        u.Rigid("hips", Shell(MaterialSlot.Trim, [V(0.194f, 0.99f), V(0.194f, 1.045f)], 0.02f, 360f,
            new Vector2(1f, 0.92f), 90f, 18), At(0f, 0f, -0.015f));
        foreach (float deg in new[] { 40f, 90f, 140f, 220f, 270f, 320f })
        {
            float rad = deg * MathF.PI / 180f;
            var tasset = Slab(MaterialSlot.Armor, 0.018f, 0.004f,
                V(-0.082f, 0f), V(0.082f, 0f), V(0.052f, -len), V(0f, -len - 0.04f), V(-0.052f, -len));
            Matrix4x4 at = Rot(14f, 0f, 0f) * Matrix4x4.CreateRotationY((MathF.PI / 2f) - rad)
                * At(0.185f * MathF.Cos(rad), 1.01f, 0.155f * MathF.Sin(rad));
            u.Soft(tasset, at, hang);
        }
    }

    /// <summary>The radial dial wings, held double-ended glaive, and champion five-hand valkyrie crown.</summary>
    private static void ValkyrieWingsAndGlaive(UnitBuild u, bool elite, bool king)
    {
        u.With(new DialWings
        {
            Centre = new Vector3(0f, 1.38f, 0f),
            Behind = 0.18f,
            Span = 232f,
            HeadGap = 72f,
            PerSide = 4,
            Length = elite ? 0.62f : 0.56f,
            Width = elite ? 0.072f : 0.064f,
        },
        new DoubleGlaive
        {
            Aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.45f, 1f)),
            Swing = ScreenPlane.Mirrored(u, -1f, 1f, 0f) + (ScreenPlane.Toward(u) * 0.2f),
            Above = elite ? 0.52f : 0.46f,
            Below = elite ? 0.48f : 0.42f,
            BladeSize = elite ? new Vector2(0.36f, 0.125f) : new Vector2(0.28f, 0.092f),
        });
        if (!king) return;
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.88f, 0f), behind: 0.15f);
        for (int k = 0; k < 5; k++)
        {
            float angle = (-56f + (k * 28f)) * MathF.PI / 180f;
            float len = k == 2 ? 0.28f : k is 1 or 3 ? 0.23f : 0.18f;
            Matrix4x4 ray = Matrix4x4.CreateRotationZ(-angle) * crown;
            u.Rigid("head", Clockwork.Hand(MaterialSlot.Trim, len, 0.036f, 0.018f), ray);
        }
    }
}
