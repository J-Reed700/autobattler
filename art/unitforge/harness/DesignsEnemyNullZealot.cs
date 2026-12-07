using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Null Zealot (<c>enemy_null_zealot</c>): a fanatic Null-Reaper Concord shock-zealot in matte obsidian-black plate
/// with crisp silver-white trim, a sharp blank silver mask pierced by a burning crimson-violet slit, and a glowing
/// crimson-violet void-breaker sword gripped in the right hand. Elite adds a high obsidian collar, heavier 3-lame
/// silver-trimmed pauldrons, a chest plackart, a forearm buckler on the left, and upgrades to a star-cut void
/// greatsword; Champion unleashes a blazing crimson-edged void-breaker greatsword, a spiked iron halo crown behind
/// the mask, and a tattered silver-trimmed zealot cloak.
/// </summary>
public static partial class Designs
{
    /// <summary>Shared matte obsidian-black, crisp silver-white, and harsh crimson-violet palette for Null-Reaper Concord.</summary>
    private static UnitBuild NullReaperPalette(UnitBuild u)
    {
        var crimsonRamp = new RampStyle(3, 0.22f, 0.05f, 6f, 1.25f);
        var deepCrimsonRamp = new RampStyle(3, 0.24f, 0.05f, 6f, 1.20f);
        return u
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#07050c")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#171520")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#221f2e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#282636")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#363446")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c6cbd9")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#dce0ec")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#e8ecf6")))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#c81e5a"), deepCrimsonRamp), 0f, 1f, true))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff2e7a"), crimsonRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e7a"))
            .Backdropped(Rgb.FromHex("#140a1a"));
    }

    private static UnitBuild EnemyNullZealot(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.12f : elite ? 1.06f : 1f;
        var u = NullReaperPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Abyss))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.02f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.02f * tier.Size());

        u.Tilt("spine.001", -5f).Tilt("spine.002", -5f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        NullZealotPose(u);
        AttachNullZealotArmor(u, elite, champion);
        AttachNullZealotWeaponAndCrown(u, tier, champion);
        return u;
    }

    private static void NullZealotPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.62f, 0.16f, 0.76f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.50f, -0.82f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.28f, -0.10f, 0.94f));
        Hands.Curl(u, "hand.L", 78f);
    }

    private static void AttachNullZealotArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new FacelessMask { Mask = MaterialSlot.Plate, Backing = MaterialSlot.Cloth },
            Faces.NullMaskSlit(),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = elite ? 1.10f : 1.04f,
                Plackart = elite ? MaterialSlot.Gunmetal : null,
            },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = champion ? 1.16f : elite ? 1.08f : 0.98f, Tip = 32f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, ClosedCuff = true },
            new Tassets
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth,
                Size = elite ? 1.10f : 1f,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.18f : 1f,
            });
        AttachNullZealotEliteGear(u, elite, champion);
    }

    private static void AttachNullZealotEliteGear(UnitBuild u, bool elite, bool champion)
    {
        if (elite)
        {
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                    Height = champion ? 1.72f : 1.64f, Sweep = 152f, Flare = 1.18f, Width = 1.04f,
                },
                new RoundShield
                {
                    Hand = "hand.L", Radius = champion ? 0.28f : 0.23f,
                    Board = MaterialSlot.Gunmetal, Metal = MaterialSlot.Trim, Seams = MaterialSlot.Abyss,
                });
        }
    }

    private static void AttachNullZealotWeaponAndCrown(UnitBuild u, Tier tier, bool champion)
    {
        if (tier == Tier.Standard)
        {
            u.With(new FlameSword
            {
                Hand = "hand.R", Aim = new Vector3(-0.36f, 0.92f, 0.16f),
                Facing = ScreenPlane.Toward(u), Length = 0.86f, Width = 0.048f, Quillons = 0.15f,
                Core = MaterialSlot.Gunmetal, FlameEdge = MaterialSlot.Crystal,
                Grip = MaterialSlot.Hide, Fittings = MaterialSlot.Trim,
            });
        }
        else
        {
            u.With(new StarGreatsword
            {
                Hand = "hand.R", Aim = new Vector3(-0.32f, 0.94f, 0.14f),
                Facing = ScreenPlane.Toward(u),
                Length = champion ? 1.16f : 0.98f,
                Width = champion ? 0.066f : 0.056f,
                Quillons = champion ? 0.20f : 0.165f,
                Blade = champion ? MaterialSlot.Gunmetal : MaterialSlot.Bone,
                Edge = champion ? MaterialSlot.Energy : MaterialSlot.Crystal,
                Guard = MaterialSlot.Trim, Haft = MaterialSlot.Hide,
                StarsCount = champion ? 3 : 2, BlazingEdge = true,
            });
        }

        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.24f, Torn = true, Flare = 1.68f,
        });
        AttachSpikedIronHalo(u, new Vector3(0f, 1.78f, 0f), behind: 0.08f, radius: 0.23f,
            spikes: 7, spikeLen: 0.14f, innerCrimson: true);
    }

    /// <summary>Shared viewer-aligned forged silver-and-obsidian spiked iron halo crown for Null-Reaper Concord.</summary>
    private static void AttachSpikedIronHalo(
        UnitBuild u, Vector3 at, float behind, float radius, int spikes, float spikeLen, bool innerCrimson)
    {
        Matrix4x4 halo = ViewerFrame.On(u, "head", at, behind);
        u.Rigid("head", Faceted.Band(MaterialSlot.Trim, 24, 90f, radius - 0.022f, radius + 0.018f, -0.016f, 0.016f),
            Rot(90f) * halo);
        if (innerCrimson)
        {
            u.Rigid("head", Faceted.Band(MaterialSlot.Energy, 24, 90f, radius - 0.048f, radius - 0.024f, -0.014f, 0.014f),
                Rot(90f) * halo);
        }
        for (int k = 0; k < spikes; k++)
        {
            float deg = -105f + (210f * k / (spikes - 1));
            float rad = deg * MathF.PI / 180f;
            float len = k == spikes / 2 ? spikeLen * 1.28f : spikeLen;
            Vector3 root = new(MathF.Sin(rad) * (radius - 0.008f), MathF.Cos(rad) * (radius - 0.008f), 0f);
            u.Rigid("head", Spike(MaterialSlot.Plate, 0.028f, len, 5), Rot(0f, 0f, -deg) * At(root) * halo);
        }
    }
}
