using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Siege Ballista (<c>neutral_siege_ballista</c>, Neutral Rare Anchor): a heavy armored mercenary siege engineer
/// planted in a braced stance in riveted slate steel and bronze plate under a flat armored siege helm with glowing
/// amber optics, wielding a massive heavy timber-and-iron Siege Ballista with wide-sweeping twin torsion bow-limbs,
/// paired bronze torsion spring drums, taut steel tension cables, an armored forward mantlet, and an oversized barbed
/// steel siege lance loaded on the track. Elite upgrades to a Reinforced Heavy Twin-Limb Siege Ballista with larger
/// bronze torsion drums, compound bow-arms, broad armored forward mantlet plates, a heated molten-tipped siege
/// harpoon, 3-lame pauldrons, chest plackart, box tassets, and a dorsal bolt quiver; Champion unleashes a colossal
/// Quad-Limb Astral Siege Rail-Ballista with double-stacked gilded torsion wings, blazing energy bowstrings, an
/// overcharged white-hot siege spear, heavy dorsal bolt rack and stabilizer fins, sweeping cloak, and crested
/// siege-master war-helm.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralSiegeBallista(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = champion ? 1.16f : elite ? 1.09f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "thigh.L", "thigh.R")
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.12f, 1.48f, "shoulder.L", "shoulder.R")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f * girth, 0.98f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#5a6474", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#96a0ae", 0.08f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#cf9642", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#ecb84e", 0.08f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#323a46")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#343a44", 0.08f, 0.04f))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#724b2e")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#10141a")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a18"))
            .Style(MaterialSlot.Energy, Capped("#ffb83c"))
            .Glow(Rgb.FromHex("#ffaa38"))
            .Backdropped(Rgb.FromHex("#181e24"))
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        SiegeBallistaPose(u);
        AttachSiegeBallistaArmor(u, elite, champion);
        AttachBallistaWeapon(u, elite, champion);
        AttachBallistaPack(u, elite, champion);
        return u;
    }

    private static void SiegeBallistaPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.78f, 0.22f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.24f, 0.16f, 0.94f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.64f, 0.42f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, 0.48f, 0.78f));
        Hands.Curl(u, "hand.L", 75f);
        Hands.Curl(u, "hand.R", 75f);
    }

    private static void AttachSiegeBallistaArmor(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
                Flat = true, Dome = 0.76f, Drop = 0.88f, Flare = 0.12f, Ridge = elite, Brow = elite ? 0.022f : 0.018f,
                Tee = false, Visor = 0.036f, VisorSweep = 108f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.MercenaryVisor(1.714f, "#ffaa38", "#fff2cc"),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                Width = champion ? 1.28f : 1.22f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = champion,
            },
            new PlatePauldrons
            {
                Offset = new(0.03f, -0.015f, 0f), Plate = MaterialSlot.Armor,
                Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = champion ? 1.14f : elite ? 1.02f : 0.90f,
            },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new BoxTassets { Plate = MaterialSlot.Plate, Edge = champion ? MaterialSlot.Gold : MaterialSlot.Trim, Lames = champion ? 3 : elite ? 2 : 1 },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                Knee = champion ? MaterialSlot.Gold : MaterialSlot.Plate,
                Pointed = champion, Sabatons = elite ? 1.24f : 1.08f,
            });
        if (champion)
        {
            u.With(
                new BladeCrest { Crown = new(0f, 1.81f, 0.003f), Metal = MaterialSlot.Gold, Height = 0.24f },
                new HelmWings { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Trim, Length = 0.16f },
                new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Hem = 0.26f, Flare = 2.15f });
        }
    }

    private static void AttachBallistaWeapon(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(-0.90f, 0.20f, 0.38f));
        Matrix4x4 rear = Hands.Grip(u, "hand.L", Vector3.Normalize(Vector3.UnitY + (0.2f * aim)));
        Vector3 y = Vector3.Normalize(LimbFrame.InFrame(u, "hand.L", rear, aim));
        Vector3 up = LimbFrame.InFrame(u, "hand.L", rear, Vector3.UnitY);
        Vector3 z = Vector3.Normalize(up - (Vector3.Dot(up, y) * y));
        Vector3 x = Vector3.Cross(y, z);
        Matrix4x4 at = new Matrix4x4(x.X, x.Y, x.Z, 0f, y.X, y.Y, y.Z, 0f, z.X, z.Y, z.Z, 0f, 0f, 0.11f, 0f, 1f) * rear;

        float len = champion ? 1.28f : elite ? 1.14f : 1.00f;
        float bowHalf = champion ? 0.66f : elite ? 0.56f : 0.46f;
        // Heavy timber-and-iron siege track, rear winch stock, and loaded oversized siege spear-bolt!
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [new(0f, -0.09f, 0f), new(0f, 0.12f, 0f)], 0.017f, 8), rear);
        u.Rigid("hand.L", Box(MaterialSlot.Wood, 0.125f, len * 0.92f, 0.115f, 0.016f),
            At(0f, (len * 0.46f) - 0.18f, 0.03f) * at);
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.145f, len * 0.86f, 0.068f, 0.012f),
            At(0f, (len * 0.46f) - 0.16f, 0.00f) * at);
        u.Rigid("hand.L", Box(champion ? MaterialSlot.Gold : MaterialSlot.Trim, 0.155f, 0.16f, 0.155f, 0.016f),
            At(0f, -0.18f, 0.03f) * at);
        AttachBallistaBoltAndMantlet(u, at, len, elite, champion);
        AttachBallistaTorsionWings(u, at, len, bowHalf, elite, champion);
        ForegripPost.Attach(u, new("hand.R", "hand.L", at, aim), MaterialSlot.Gunmetal, MaterialSlot.Trim);
    }

    private static void AttachBallistaBoltAndMantlet(UnitBuild u, Matrix4x4 at, float len, bool elite, bool champion)
    {
        // Oversized heavy steel / molten Siege Lance loaded right along the top trough!
        MaterialSlot boltShaft = champion ? MaterialSlot.Gold : MaterialSlot.Plate;
        MaterialSlot boltTip = champion ? MaterialSlot.Energy : elite ? MaterialSlot.Lava : MaterialSlot.Plate;
        float boltRad = champion ? 0.034f : elite ? 0.028f : 0.024f;
        u.Rigid("hand.L", Tube(boltShaft, [new(0f, 0.02f, 0.095f), new(0f, len - 0.02f, 0.095f)], boltRad, 8), at);
        Vector2[] spearHead =
        [
            V(0f, 0.42f), V(0.115f, 0.10f), V(0.055f, 0.04f), V(0.085f, -0.05f),
            V(0f, 0.02f), V(-0.085f, -0.05f), V(-0.055f, 0.04f), V(-0.115f, 0.10f),
        ];
        Matrix4x4 tipFrame = Rot(0f, 52f, 0f) * At(0f, len - 0.06f, 0.095f) * at;
        u.Rigid("hand.L", Slab(boltTip, 0.034f, 0.008f, [.. spearHead.Select(p => p * (champion ? 1.15f : elite ? 1.0f : 0.85f))]), tipFrame);
        if (champion)
        {
            u.Rigid("hand.L", Box(MaterialSlot.Energy, 0.064f, len * 0.72f, 0.042f, 0.008f),
                At(0f, len * 0.44f, 0.092f) * at);
        }
        // Armored forward shield-mantlet framing the siege head.
        float mw = champion ? 0.44f : elite ? 0.34f : 0.24f;
        float mh = champion ? 0.26f : elite ? 0.20f : 0.14f;
        Matrix4x4 mantletFrame = Rot(0f, 52f, 0f) * At(0f, len - 0.34f, 0.05f) * at;
        u.Rigid("hand.L", Box(MaterialSlot.Armor, mw, 0.062f, mh, 0.012f), mantletFrame);
        u.Rigid("hand.L", Box(champion ? MaterialSlot.Gold : MaterialSlot.Trim, mw + 0.025f, 0.036f, mh + 0.024f, 0.008f),
            At(0f, -0.018f, 0f) * mantletFrame);
    }

    private static void AttachBallistaTorsionWings(
        UnitBuild u, Matrix4x4 at, float len, float bowHalf, bool elite, bool champion)
    {
        // Tilt the bow-plane 52 deg around the barrel axis so BOTH wide torsion bow-limbs span boldly in screen space!
        Matrix4x4 bow = Rot(0f, 52f, 0f) * at;
        float prodY = len - 0.20f;
        float stringCatchY = 0.08f;
        MaterialSlot limbSlot = champion ? MaterialSlot.Gold : elite ? MaterialSlot.Trim : MaterialSlot.Wood;
        MaterialSlot stringSlot = champion ? MaterialSlot.Energy : MaterialSlot.Plate;

        foreach (float s in new[] { -1f, 1f })
        {
            // Heavy vertical bronze torsion spring drums flanking the siege rail.
            u.Rigid("hand.L", Cyl(champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                elite ? 0.072f : 0.060f, elite ? 0.22f : 0.17f, 10).Moved(Rot(90f)),
                At(s * 0.14f, prodY, 0.035f) * bow);
            // Sweeping primary torsion bow-limb!
            Vector3[] limb =
            [
                new(s * 0.12f, prodY, 0.045f),
                new(s * (bowHalf * 0.56f), prodY - 0.06f, 0.045f),
                new(s * bowHalf, prodY - 0.28f, 0.045f),
            ];
            u.Rigid("hand.L", Tube(limbSlot, limb, [0.056f, 0.048f, 0.036f], 8), bow);
            u.Rigid("hand.L", Ball(champion ? MaterialSlot.Energy : MaterialSlot.Trim, 0.044f, 8), At(limb[^1]) * bow);
            // Taut bowstring tension cable drawn cleanly from the limb tip back to the winch catch!
            u.Rigid("hand.L", Tube(stringSlot, [limb[^1], new(s * 0.04f, stringCatchY, 0.088f)],
                champion ? 0.020f : 0.015f, 6), bow);
            if (elite)
            {
                AttachBallistaSecondaryLimb(u, bow, s, prodY, stringCatchY, bowHalf, champion);
            }
        }
    }

    private static void AttachBallistaSecondaryLimb(
        UnitBuild u, Matrix4x4 bow, float s, float prodY, float stringCatchY, float bowHalf, bool champion)
    {
        float rearSpan = champion ? bowHalf * 0.92f : bowHalf * 0.72f;
        Vector3[] rearLimb =
        [
            new(s * 0.12f, prodY - 0.24f, 0.045f),
            new(s * (rearSpan * 0.58f), prodY - 0.34f, 0.045f),
            new(s * rearSpan, prodY - 0.52f, 0.045f),
        ];
        u.Rigid("hand.L", Tube(champion ? MaterialSlot.Plate : MaterialSlot.Armor, rearLimb,
            [0.046f, 0.040f, 0.030f], 8), bow);
        if (champion)
        {
            u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.040f, 8), At(rearLimb[^1]) * bow);
            u.Rigid("hand.L", Tube(MaterialSlot.Energy, [rearLimb[^1], new(s * 0.04f, stringCatchY - 0.08f, 0.085f)],
                0.018f, 6), bow);
        }
    }

    private static void AttachBallistaPack(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.42f, -0.15f);
        u.Rigid("spine.003", Box(MaterialSlot.Gunmetal, 0.28f, 0.32f, 0.15f, 0.016f), At(0f, 0f, -0.04f) * back);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Trim, 0.034f, 0.42f, 8).Moved(Rot(0f, 0f, -14f)),
                At(0.14f, 0.22f, -0.04f), back);
            Symmetry.Pair(u, "spine.003", Spike(champion ? MaterialSlot.Energy : MaterialSlot.Plate, 0.042f, 0.14f, 6)
                .Moved(Rot(0f, 0f, -14f)), At(0.19f, 0.42f, -0.04f), back);
        }
        if (champion)
        {
            Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gold, 0.036f, 0.50f, 8).Moved(Rot(0f, 0f, -24f)),
                At(0.24f, 0.24f, -0.06f), back);
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Energy, 0.048f, 0.16f, 6).Moved(Rot(0f, 0f, -24f)),
                At(0.35f, 0.48f, -0.06f), back);
        }
    }
}
