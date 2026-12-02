using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Void Inquisitor (Void enemy): a tall, gaunt null-clergy caster in a near-black train robe with crimson hems and
/// cuffs, a stiff dusk-violet high fan collar behind a smooth lavender-grey faceless mask pierced by a single vertical
/// glowing magenta eye-slit, and a chained tome at the hip. Raises a null staff in the right hand topped by an
/// inverted crimson crescent cradling a pitch-black orb ringed in glowing magenta, while extending the left hand
/// forward in judgement. Elite adds dusk-violet shoulder pauldrons and chest armor, a thicker, taller collar, and a
/// taller banded null staff; champion keeps all elite armor, upgrades the staff head with a spiked outer ring, widens
/// the robe train, and crowns the collar with a soaring inverted Void horn crown.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidInquisitor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.88f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.88f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.9f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2a1e36")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5c4870")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#9584a8")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#b8a8c8")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Matte(Rgb.FromHex("#d0405e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#463558")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3a3242")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Capped("#ff3a8a"))
            .Glow(Rgb.FromHex("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#180c22"))
            .Scaled(1.1f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        InquisitorPose(u);
        AttachInquisitorGear(u, tier, elite, king);
        return u;
    }

    private static void AttachInquisitorGear(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(
            new FacelessMask(),
            Faces.InquisitorSlit(),
            new FanCollar { Scale = elite ? 1.28f : 0.96f, Thickness = elite ? 0.032f : 0.022f },
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor,
                Buckle = MaterialSlot.Trim },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.14f,
                Flare = king ? 1.7f : 1.4f },
            new ChainedTome { Side = 1f },
            new NullStaff
            {
                Hand = "hand.R",
                Aim = new Vector3(-0.14f, 1f, 0.12f),
                Length = king ? 2.24f : elite ? 2.1f : 1.96f,
                OrbRadius = king ? 0.125f : elite ? 0.105f : 0.095f,
                Shaft = MaterialSlot.Bone,
                Banded = elite,
                Winged = king,
            });
        if (elite)
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.14f },
                new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Armor,
                    Width = 0.86f });
        }
        if (king)
        {
            u.With(new VoidHornCrown
            {
                Seat = Seat.On("head"),
                Anchor = new Vector3(0f, 1.74f, -0.04f),
                Behind = 0.05f,
                Size = 1.48f,
            });
        }
    }

    private static void InquisitorPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Limbs.Reach(u, ".R", chest + ScreenPlane.Mirrored(u, -1f, 0.42f, -0.02f) + (ScreenPlane.Toward(u) * 0.24f),
            ScreenPlane.Mirrored(u, -1f, 0.25f, -0.7f));
        Limbs.Reach(u, ".L", chest + ScreenPlane.Mirrored(u, 1f, 0.36f, -0.1f) + (ScreenPlane.Toward(u) * 0.28f),
            ScreenPlane.Mirrored(u, 1f, 0.25f, -0.7f));
        Hands.Curl(u, "hand.L", 22f);
    }
}
