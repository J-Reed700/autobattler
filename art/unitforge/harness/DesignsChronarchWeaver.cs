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
    /// Upgrading Chrono Weaver helmet (simple sleek visor helm at T1, armored winged helm at T2, gilded sovereign
    /// crest helm at T3), robe with champagne overskirt, ringed gauntlet, and tier upgrades.
    /// </summary>
    private static void LyraHeadAndRobe(UnitBuild u, bool elite, bool king)
    {
        AttachChronarchHelm(u, elite, king);
        u.With(
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = elite ? null : MaterialSlot.Armor,
                Buckle = elite ? null : MaterialSlot.Trim, Sleeves = Sides.Left },
            new Tabard { Cloth = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Belt = null, Top = 1.0f,
                Hem = 0.44f, Sweep = 54f, Depth = 0.94f });
        if (!elite)
        {
            foreach (float along in new[] { 0.44f, 0.64f, 0.84f })
            {
                u.Rigid("forearm.R", Cyl(MaterialSlot.Trim, 0.056f, 0.024f, 10),
                    u.Rig.Place("forearm.R", along, Vector3.Zero));
            }
        }
        if (elite)
        {
            u.With(new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = 0.03f },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.1f },
                new Gauntlets { Sides = Sides.Right, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    HandPlate = false, ClosedCuff = true, Banded = true });
        }
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.14f,
                Flare = 1.85f });
        }
    }

    /// <summary>
    /// Three-tier upgrading Chrono helmet: sleek teal visor helm at T1, gilded brow &amp; swept temple fins at T2,
    /// full sovereign chronarch crown-helm with central crest and winged fins at T3.
    /// </summary>
    private static void AttachChronarchHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = king ? MaterialSlot.Plate : MaterialSlot.Armor,
                Trim = MaterialSlot.Trim,
                Hem = MaterialSlot.Cloth,
                Flat = false,
                Dome = king ? 0.96f : elite ? 0.92f : 0.86f,
                Drop = 0.86f,
                Ridge = elite,
                Nasal = null,
                Tee = false,
                Flare = elite ? 0.08f : 0.04f,
                Visor = 0.042f,
                VisorSweep = 88f,
                Recess = MaterialSlot.Gunmetal,
                Slit = MaterialSlot.Abyss,
            },
            Faces.VisorLine(1.72f));
        if (!elite) return;
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.75f, 0f), behind: -0.02f);
        float wScale = king ? 1.30f : 0.92f;
        Vector2[] fin =
        [
            V(0.095f, -0.015f), V(0.165f * wScale, 0.035f * wScale),
            V(0.205f * wScale, 0.115f * wScale), V(0.125f * wScale, 0.075f * wScale),
            V(0.092f, 0.030f),
        ];
        u.Rigid("head", Slab(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.024f, 0.005f, fin), brow);
        u.Rigid("head", Slab(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.024f, 0.005f, fin), Mirror * brow);
        if (!king) return;
        // Epic Champion central gilded crest & brow star.
        Vector2[] crest = [V(-0.024f, 0.08f), V(0.024f, 0.08f), V(0.042f, 0.21f), V(0f, 0.28f), V(-0.042f, 0.21f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.026f, 0.005f, crest), At(0f, 0f, 0.02f) * brow);
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Energy, 0.042f, 0.014f, 0.40f), At(0f, 0.155f, 0.042f) * brow);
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
