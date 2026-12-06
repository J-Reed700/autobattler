using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Blighted Eclipse Censor (<c>enemy_blight_censor</c>): a plague-censer priest in rotting tarnished-gold vestments
/// and verdigris robes with a hooded skeletal sun-mask, swinging a glowing emerald blight censer in the right hand
/// while raising a glowing blight relic lantern-chalice in the left. Elite adds gilded dome pauldrons, a high collar,
/// a sun-wheel halo cage around the swinging censer, and a ringed blight lantern; Champion sweeps a tattered
/// rotting-gold mantle, crowns the skeletal sun-mask with a blazing blackened-gold solar corona, and ignites both
/// censer and lantern with toxic emerald flames.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightCensor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.98f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.02f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f, 1.08f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.01f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        BlightCensorPose(u);
        AttachBlightCensorKit(u, elite, champion);
        return u;
    }

    private static void BlightCensorPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.36f, -0.14f) + (toward * 0.22f),
            ScreenPlane.Mirrored(u, -1f, 0.45f, -0.60f));
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.34f, -0.16f) + (toward * 0.24f),
            ScreenPlane.Mirrored(u, 1f, 0.45f, -0.60f));
    }

    private static void AttachBlightCensorKit(UnitBuild u, bool elite, bool champion)
    {
        Seat skull = Seat.On("head").Resized(new Vector3(0f, 1.66f, 0.02f), 0.93f);
        u.With(
            new Hood { Cloth = MaterialSlot.Gold, Trim = MaterialSlot.Trim },
            new SkullHead { Seat = skull, Material = MaterialSlot.Bone },
            Faces.Skull("#74ff4a", "#e8ffbe") with { Seat = skull },
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Gold, Trim = MaterialSlot.Armor,
                Sash = MaterialSlot.Cloth, Buckle = MaterialSlot.Trim,
            },
            new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = elite ? 0.12f : 0.08f },
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null,
                Top = 1.02f, Hem = 0.46f, Sweep = 54f,
            },
            new SunCenser
            {
                Hand = "hand.R",
                Aim = new Vector3(-0.45f, 0.78f, 0.32f),
                Hang = new Vector3(-0.14f, -1f, 0.08f),
                Haft = 0.24f,
                Links = 3,
                Link = 0.072f,
                Bowl = champion ? 0.135f : elite ? 0.120f : 0.105f,
                Metal = MaterialSlot.Trim,
                Chain = MaterialSlot.Bone,
                Glow = MaterialSlot.Energy,
                Ring = elite,
                Flame = champion,
            },
            new SolarChalice
            {
                Hand = "hand.L",
                Aim = new Vector3(0.14f, 1f, 0.12f),
                Scale = champion ? 1.24f : elite ? 1.12f : 1f,
                Cup = MaterialSlot.Trim,
                Trim = MaterialSlot.Bone,
                Core = MaterialSlot.Crystal,
                Ring = elite,
                Rays = champion,
            });
        // Sun-mask gilt ray prongs framing the hooded skull.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, -0.02f));
        for (int k = 0; k < 5; k++)
        {
            float deg = -68f + (k * 34f);
            float rad = deg * MathF.PI / 180f;
            u.Rigid("head", Spike(MaterialSlot.Trim, 0.022f, elite ? 0.14f : 0.10f, 5),
                Rot(0f, 0f, -deg) * At(0.125f * MathF.Sin(rad), 0.125f * MathF.Cos(rad), 0f) * head);
        }
        if (elite)
        {
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.44f, 0.01f);
            Symmetry.Pair(u, "spine.003", [
                Dome(MaterialSlot.Armor, 0.125f, 0.090f, seg: 14, lip: 0.018f),
                Cyl(MaterialSlot.Trim, 0.128f, 0.018f, 14).Moved(At(0f, -0.008f, 0f)),
            ], Rot(0f, 0f, -24f) * At(0.22f, 0.02f, 0f), sh);
            u.With(new HighCollar { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Trim, Height = 1.56f, Flare = 1.10f });
        }
        if (!champion) return;
        u.With(
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.20f, Torn = true, Flare = 1.85f,
            },
            new Corona
            {
                Centre = new Vector3(0f, 1.76f, -0.22f), Radius = 0.22f,
                Disc = MaterialSlot.Abyss, Rim = MaterialSlot.Energy, Rays = MaterialSlot.Trim,
                RayCount = 12, Long = 0.18f, Short = 0.11f,
            });
    }
}
