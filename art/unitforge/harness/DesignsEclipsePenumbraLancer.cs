using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Penumbra Lancer (<c>eclipse_penumbra_lancer</c>): an Eclipse Rare Medium split solar-gold and lunar-indigo
/// duelist-lancer wearing a split crescent half-mask, sleek split-trimmed armor, and a flowing twin-tone cape,
/// wielding a long solar-edged eclipse polearm-lance in the right hand. Elite adds split solar-and-umbral dome
/// pauldrons, a flared high collar, armored tassets, an off-hand crescent duelist buckler, a wider flowing cape,
/// and a broader eclipse polearm; Champion crowns the mask with a star diadem and a dramatic split solar-umbral
/// eclipse corona behind the head, sweeps out a grand twin-panel cape, and raises an oversized blazing eclipse
/// glaive-lance.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipsePenumbraLancer(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = PenumbraLancerPalette(new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L")])
            .Bones(0.94f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.04f * tier.Size()));
        TokenStance.Square(u, knees: 14f, headOn: true);
        PenumbraLancerPose(u);
        PenumbraLancerArmor(u, elite, king);
        PenumbraLancerArms(u, elite, king);
        return u;
    }

    private static UnitBuild PenumbraLancerPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#4e3e86", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#e8d8ae", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#f0c050", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e2b242", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c184a")))
        .Style(MaterialSlot.Gunmetal, Dulled("#3a324e", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
        .Style(MaterialSlot.Energy, Capped("#d47aff"))
        .Style(MaterialSlot.Lava, Ember("#ff8424"))
        .Glow(Rgb.FromHex("#d47aff"))
        .Backdropped(Rgb.FromHex("#221136"));

    private static void PenumbraLancerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.48f, -0.82f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, -0.08f, 0.93f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.54f, -0.80f, 0.20f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.42f, -0.14f, 0.89f));
        Hands.Curl(u, "hand.L", 70f);
    }

    private static void PenumbraLancerArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new JanusMask { Solar = MaterialSlot.Gold, Umbral = MaterialSlot.Armor, Diadem = king },
            Faces.MaskVisor(JanusMask.EyeLine, "#d47aff", "#f5e6ff"),
            new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Belt = MaterialSlot.Gold,
                Width = elite ? 0.94f : 0.86f },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Top = 1.06f, Hem = 0.56f,
                Sweep = 54f, Belt = null, Star = true },
            new GiltCuffs(),
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = true, Sabatons = elite ? 1.18f : 1.04f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = king ? 0.16f : 0.22f, Flare = king ? 2.25f : elite ? 1.92f : 1.56f,
                Sweep = king ? 210f : 170f, Panels = king ? 2 : 1, BackOffset = 0.04f,
            });

        PenumbraLancerUpgrades(u, elite, king);
    }

    private static void PenumbraLancerUpgrades(UnitBuild u, bool elite, bool king)
    {
        // Sculpted golden crescent crest crowning the split mask on Standard and Elite.
        if (!king)
        {
            Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.825f, 0f));
            float r = elite ? 0.095f : 0.075f;
            Vector3[] arc = [.. Enumerable.Range(0, 11).Select(k =>
            {
                float a = (-MathF.PI * 0.82f) + (MathF.PI * 0.64f * k / 10f);
                return new Vector3(r * MathF.Cos(a), r * (1f + MathF.Sin(a)), 0.03f);
            })];
            u.Rigid("head", Tube(MaterialSlot.Gold, arc, [0.008f, 0.014f, 0.018f, 0.020f, 0.022f, 0.023f,
                0.022f, 0.020f, 0.018f, 0.014f, 0.008f], 6), brow);
        }

        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, RightPlate = MaterialSlot.Gold,
                    Size = king ? 1.24f : 1.14f },
                new HighCollar { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate, Height = 1.54f,
                    Flare = 1.12f, Sweep = 135f },
                new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Belt = MaterialSlot.Gold,
                    Tabard = MaterialSlot.Cloth });
        }
        if (king)
        {
            u.With(new SplitCorona
            {
                Centre = new Vector3(0f, 1.76f, -0.22f), Radius = 0.25f, Long = 0.14f, Short = 0.09f,
                RayCount = 14, Richer = true, OuterHalo = false,
            });
        }
    }

    private static void PenumbraLancerArms(UnitBuild u, bool elite, bool king)
    {
        u.With(new AegisGlaive
        {
            Hand = "hand.R", Aim = new Vector3(-0.18f, 0.98f, 0.08f),
            Length = king ? 0.64f : elite ? 0.56f : 0.48f, Butt = 0.96f,
            Reach = king ? 0.66f : elite ? 0.56f : 0.46f,
            Breadth = king ? 0.082f : elite ? 0.070f : 0.056f,
            Guard = king ? 0.092f : elite ? 0.080f : 0.068f,
            Blade = MaterialSlot.Plate, Shaft = MaterialSlot.Gunmetal,
            Trim = MaterialSlot.Gold, Edge = MaterialSlot.Lava,
        });

        if (elite)
        {
            u.With(new CrescentShield
            {
                Hand = "hand.L", Face = new Vector3(0.42f, 0f, 0.90f),
                Height = king ? 0.72f : 0.60f, Width = king ? 0.30f : 0.25f, Belly = king ? 0.18f : 0.15f,
                Shift = 0.04f, Lift = 0.02f, Standoff = 0.07f,
                Board = MaterialSlot.Armor, Rim = MaterialSlot.Gold, Glow = MaterialSlot.Energy,
                Boss = king ? MaterialSlot.Gold : null,
            });
        }
    }
}
