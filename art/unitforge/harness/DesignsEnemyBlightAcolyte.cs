using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Blighted Eclipse Acolyte (<c>enemy_blight_acolyte</c>): a tattered obsidian-and-verdigris cultist wearing a
/// cracked bone eclipse mask and tarnished gold brow circlet, gripping a dripping emerald-blight eclipse staff in the
/// left hand while raising a bone-clawed right hand over a toxic blight orb. Elite adds a verdigris mantle capelet,
/// tarnished gold dome pauldrons, a high eclipsed collar, and a ringed sun-blight staff; Champion crowns the veil
/// with a blackened-gold lunar corona, sweeps a torn verdigris cloak, and upgrades to a clawed triple-prong blight
/// staff with a blazing emerald core.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.95f, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, 1f, "upper_arm.L", "upper_arm.R")
            .Scaled(0.98f * tier.Size());

        TokenStance.Square(u, knees: 16f, headOn: true);
        Hands.Curl(u, "hand.R", 50f);
        AttachBlightAcolyteGarb(u, elite, champion);
        AttachBlightAcolyteStaff(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleBlightEclipse(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1e2624")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2c3832")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#365046")))
        .Style(MaterialSlot.Bone, TwoTone.Of("#d2c6a6", 0.10f, 0.04f))
        .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#ccc09c")))
        .Style(MaterialSlot.Trim, Dulled("#c89e3c", 0.10f))
        .Style(MaterialSlot.Gold, Dulled("#b68b30", 0.12f))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c4440")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a100c")))
        .Style(MaterialSlot.Energy, Capped("#74ff4a"))
        .Style(MaterialSlot.Crystal, Capped("#d8ff48"))
        .Glow(Rgb.FromHex("#74ff4a"))
        .Backdropped(Rgb.FromHex("#121c16"));

    private static void AttachBlightAcolyteGarb(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new LunarMask { Mask = MaterialSlot.Bone, Veil = MaterialSlot.Cloth, Brow = MaterialSlot.Trim },
            Faces.BlightEclipseMask(LunarMask.EyeLine),
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Trim,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = null,
                Top = 1.02f, Hem = 0.42f, Sweep = 48f,
            },
            new PalmOrb
            {
                Hand = "hand.R", Material = MaterialSlot.Energy,
                Radius = champion ? 0.074f : elite ? 0.062f : 0.050f,
                Offset = new Vector3(0f, 0.115f, 0.095f),
                Ring = elite ? MaterialSlot.Trim : null,
            });
        // Diagonal crack scar etched across the lower-right cheek of the bone eclipse mask.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.012f, 0.064f, 0.014f, 0.002f),
            Rot(0f, 0f, -28f) * At(0.036f, 1.635f, 0.104f));
        if (elite)
        {
            u.With(
                new Capelet { Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Trim, Size = 1.12f },
                new HighCollar { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Height = 1.56f, Flare = 1.08f });
        }
        if (!champion) return;
        u.With(
            new Cape
            {
                Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.20f, Torn = true, Flare = 1.82f,
            },
            new LunarCorona
            {
                Centre = new Vector3(0f, 1.75f, -0.22f), Radius = 0.22f,
                Long = 0.16f, Short = 0.11f, Rays = 8,
                Disc = MaterialSlot.Abyss, Ring = MaterialSlot.Energy,
                RayA = MaterialSlot.Trim, RayB = MaterialSlot.Bone,
            });
    }

    private static void AttachBlightAcolyteStaff(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(0.14f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.L", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.86f : elite ? 1.74f : 1.62f)));

        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal,
            [new(0f, below, 0f), new(0f, -0.07f, 0f), new(0f, -0.055f, 0f), new(0f, 0.055f, 0f),
                new(0f, 0.07f, 0f), new(0f, top, 0f)],
            [0.025f, 0.025f, 0.015f, 0.015f, 0.026f, 0.030f], 8), fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.044f, 0.042f, 10), At(0f, top, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachBlightStaffCrown(u, head, elite, champion);
    }

    private static void AttachBlightStaffCrown(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        // Corrupted eclipse crescent cradling a dripping emerald-blight core.
        Vector3[] arc =
        [
            new(-0.12f * s, 0.24f * s, 0f), new(-0.14f * s, 0.12f * s, 0f), new(0f, 0.02f, 0f),
            new(0.14f * s, 0.12f * s, 0f), new(0.12f * s, 0.24f * s, 0f),
        ];
        u.Rigid("hand.L", Tube(MaterialSlot.Trim, arc, [0.018f, 0.026f, 0.030f, 0.026f, 0.018f], 7), head);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.078f * s, 0.090f * s, 0.078f * s, 10, 7),
            At(0f, 0.16f * s, 0f) * head);
        // Thick connected blight drip column hanging from the crescent cradle.
        u.Rigid("hand.L", Tube(MaterialSlot.Crystal,
            [new(0f, 0.08f * s, 0.01f), new(0f, -0.02f, 0.015f), new(0f, -0.10f * s, 0.015f)],
            [0.030f, 0.024f, 0.036f], 7), head);
        if (elite)
        {
            Vector3[] ring = [.. Enumerable.Range(0, 17).Select(k =>
            {
                float a = MathF.Tau * k / 16f;
                return new Vector3(0.155f * s * MathF.Cos(a), (0.16f * s) + (0.155f * s * MathF.Sin(a)), 0f);
            })];
            u.Rigid("hand.L", Tube(MaterialSlot.Bone, ring, 0.020f, 6), head);
        }
        if (!champion) return;
        u.Rigid("hand.L", Spike(MaterialSlot.Trim, 0.026f, 0.22f, 6), At(0f, 0.31f * s, 0f) * head);
        u.Rigid("hand.L", Flame(MaterialSlot.Energy, new Vector3(0f, 0.22f * s, 0.01f),
            new Vector3(0.08f, 1f, 0f), Vector3.UnitZ, 0.26f, 0.068f), head);
    }
}
