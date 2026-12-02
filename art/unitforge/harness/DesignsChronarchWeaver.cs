using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Lyra, Chronarch Weaver: a tall, slender time-mage in a deep-teal robe layered with a champagne overskirt panel,
/// flowing dark hair dressed with swept gilt hairpins, her left fist firmly gripping a tall gilded chrono harp-staff
/// strung with three glowing mint light-strings while her right arm gestures forward in a three-ringed cuff. Elite
/// adds a fitted teal bodice, domed shoulder pauldrons, a right-arm armoured gauntlet keeping the three rings, and a
/// larger gear-crested harp-staff with an armoured sleeve; champion keeps all of it and crowns her with a wide
/// clock-hand halo topped by four radiating clock hands behind her head plus a floor-length deep-teal mantle.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronarchWeaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1f, 0.86f, "shoulder.L", "shoulder.R")
            .Bones(0.88f * girth, 1.05f, "spine.001", "spine.002", "spine.003")
            .Bones(0.92f * girth, 1.05f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(0.9f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#d2c49a")))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Gold, Dulled("#f0c85c"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#55666e")))
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#e3ab86"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#2b2422")))
            .Style(MaterialSlot.Energy, Capped("#5fffd0"))
            .Scaled(1.1f * tier.Size());
        LyraPose(u);
        u.Paint(MaterialSlot.Cloth, "forearm.R");
        u.Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        LyraHeadAndRobe(u, elite, king);
        LyraStaffAndHalo(u, elite, king);
        return u;
    }

    /// <summary>
    /// Squares the stance head-on, sets the left fist out to hold the harp-staff upright, and raises the right arm
    /// forward in a clean open casting gesture.
    /// </summary>
    private static void LyraPose(UnitBuild u)
    {
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shL = Limbs.Head(u, "upper_arm.L"), shR = Limbs.Head(u, "upper_arm.R");
        Vector3 staffFist = shL + ScreenPlane.Mirrored(u, 1f, 0.27f, -0.26f) + (toward * 0.24f);
        Limbs.Reach(u, ".L", staffFist, ScreenPlane.Mirrored(u, 1f, 0.35f, -0.65f));
        Vector3 castFist = shR + ScreenPlane.Mirrored(u, -1f, 0.26f, -0.14f) + (toward * 0.28f);
        Limbs.Reach(u, ".R", castFist, ScreenPlane.Mirrored(u, -1f, 0.32f, -0.65f));
        Limbs.Aim(u, "hand.R", ScreenPlane.Mirrored(u, -1f, 0.55f, 0.45f) + (toward * 0.4f));
        Hands.Curl(u, "hand.R", 12f);
    }

    /// <summary>
    /// Bare head with flowing mane and hairpins, robe with champagne overskirt, ringed gauntlet, and upgrades.
    /// </summary>
    private static void LyraHeadAndRobe(UnitBuild u, bool elite, bool king)
    {
        Seat headSeat = Seat.On("head");
        var head = new HumanHead { Seat = headSeat, Female = true, Cut = HairCut.Mane };
        u.With(head, Faces.Human(head, "#2b2422"),
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = elite ? MaterialSlot.Cloth : MaterialSlot.Armor,
                Buckle = elite ? null : MaterialSlot.Trim, Sleeves = Sides.Left },
            new Tabard { Cloth = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Belt = null, Top = 1.0f,
                Hem = 0.44f, Sweep = 54f, Depth = 0.94f });
        foreach (float side in new[] { 1f, -1f })
        {
            Matrix4x4 pin = Rot(0f, 0f, -110f * side) * At(0.064f * side, 1.77f, -0.02f);
            headSeat.Rigid(u, Ball(MaterialSlot.Gold, 0.021f, 0.021f, 0.015f, 8, 5), pin);
            headSeat.Rigid(u, Tube(MaterialSlot.Trim, [new(0, 0, 0), new(0, 0.04f, -0.01f)],
                [0.011f, 0.006f], 6), pin);
        }
        float ring = elite ? 0.068f : 0.056f;
        foreach (float along in new[] { 0.44f, 0.64f, 0.84f })
        {
            u.Rigid("forearm.R", Cyl(MaterialSlot.Trim, ring, 0.024f, 10),
                u.Rig.Place("forearm.R", along, Vector3.Zero));
        }
        if (elite)
        {
            u.With(new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = 0.03f },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.1f },
                new Gauntlets { Sides = Sides.Right, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        }
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.14f,
                Flare = 1.85f });
        }
    }

    /// <summary>The gripped chrono harp-staff in the left fist and champion clock-hand halo behind the head.</summary>
    private static void LyraStaffAndHalo(UnitBuild u, bool elite, bool king)
    {
        u.With(new ChronoHarpStaff
        {
            Aim = Vector3.Normalize(Vector3.UnitY + (ScreenPlane.Across(u) * 0.1f) + (ScreenPlane.Toward(u) * 0.05f)),
            Face = Vector3.Normalize(ScreenPlane.Toward(u) - (ScreenPlane.Across(u) * 0.18f)),
            Length = elite ? 2.04f : 1.92f,
            HeadSize = elite ? new Vector2(0.44f, 0.56f) : new Vector2(0.36f, 0.46f),
            FrameRadius = elite ? 0.024f : 0.019f,
            Sleeve = elite ? MaterialSlot.Armor : null,
            Ornate = elite,
        });
        if (!king) return;
        var halo = new ClockHalo { Centre = new Vector3(0f, 1.72f, -0.22f), Radius = 0.28f, Hands = null,
            Quarters = false };
        u.With(halo);
        Matrix4x4 frame = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f), behind: 0.22f);
        foreach (float deg in new[] { -54f, -26f, 26f, 54f })
        {
            float angle = deg * MathF.PI / 180f;
            Matrix4x4 ray = Matrix4x4.CreateRotationZ(-angle) * At(0.28f * MathF.Sin(angle),
                0.28f * MathF.Cos(angle), 0f) * frame;
            u.Rigid("head", Clockwork.Hand(MaterialSlot.Trim, 0.14f, 0.032f, 0.016f), ray);
        }
    }
}
