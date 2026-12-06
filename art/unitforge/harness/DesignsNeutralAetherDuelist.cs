using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Aether Duelist (<c>neutral_aether_duelist</c>, Neutral Rare PhaseStalker): an agile crouched mercenary rogue
/// duelist wrapped in a silver-and-violet hood and shoulder scarf with luminous violet eyes inside the dark cowl,
/// wearing a sleek silver-and-violet duelist cuirass and wielding twin curved silver aether sabers in a symmetric
/// picture-plane guard over a tattered duelist cloak. Elite adds plated hood flanks, a silver brow band, domed
/// silver pauldrons, armored shin guards, wider flared cloak panels, and longer violet-edged aether sabers; Champion
/// crowns the hood with twin swept silver-violet plumes, widens the billowing cloak, adds gilded gauntlets, and
/// ignites blazing full-aether twin curved sabers.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralAetherDuelist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Jump_Land", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck", "head")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2c2a3a")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#543874")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#868e9e", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#cfd6e2")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#dce2ec")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#b886e8")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#d4b468")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e4252")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c16")))
            .Style(MaterialSlot.Energy, Capped("#c87aff"))
            .Glow(Rgb.FromHex("#c87aff"))
            .Backdropped(Rgb.FromHex("#1a1228"))
            .Bones(1f, 0.68f, "shoulder.L", "shoulder.R")
            .Tilt("spine.001", -10f).Tilt("spine.002", -14f).Tilt("spine.003", -14f).Tilt("neck", -12f)
            .Scaled(0.98f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 42f, headOn: true);
        AetherDuelistGuard(u);
        AttachAetherDuelistKit(u, tier, elite, champion);
        return u;
    }

    private static void AetherDuelistGuard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.30f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.26f, rise) + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.36f, -0.58f));
        }
    }

    private static void AttachAetherDuelistKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.50f, 0f), 1.20f);
        AttachDuelistGarb(u, hood, elite, champion);
        AttachTwinAetherSabers(u, tier, elite, champion);
        if (elite) u.With(new DomePauldrons { Size = champion ? 1.16f : 1.04f, Screen = true, Plate = MaterialSlot.Plate });
        if (champion) AttachDuelistCrestAndWings(u, hood);
    }

    private static void AttachDuelistGarb(UnitBuild u, Seat hood, bool elite, bool champion) => u.With(
        new DeepCowl
        {
            Seat = hood, Cloth = MaterialSlot.Cloth, ShoulderMantle = MaterialSlot.Plate,
            Rim = MaterialSlot.Plate, Hem = MaterialSlot.Trim,
            Band = elite ? MaterialSlot.Plate : null, Plating = elite ? MaterialSlot.Armor : null,
            Tail = 0.72f, MantleDepth = 0.96f, MantleWidth = 0.78f, MantleSweep = 230f,
        },
        Faces.CowlArcEyes("#c87aff", "#f8ecff", hood),
        new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Belt = MaterialSlot.Trim, Width = 0.84f },
        new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Plate },
        new ShinGuards
        {
            Plate = elite ? MaterialSlot.Plate : MaterialSlot.Armor,
            Works = MaterialSlot.Gunmetal, Knees = elite ? MaterialSlot.Trim : null,
            Sweep = 220f, Girth = 1.22f,
        },
        new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Plate, Torn = true,
            Hem = champion ? 0.26f : elite ? 0.34f : 0.44f,
            Flare = champion ? 2.55f : elite ? 2.05f : 1.48f,
        });

    private static void AttachDuelistCrestAndWings(UnitBuild u, Seat hood)
    {
        u.With(new VectorCrest
        {
            Seat = hood, Crown = new(0f, 1.825f, -0.01f),
            Metal = MaterialSlot.Plate, Edge = MaterialSlot.Energy, Height = 0.22f,
        });
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.10f);
        Symmetry.Pair(u, "spine.003",
            Slab(MaterialSlot.Cloth, 0.028f, 0.008f,
                V(0.06f, 0.02f), V(0.32f, 0.16f), V(0.46f, -0.02f), V(0.30f, -0.14f), V(0.06f, -0.08f)),
            At(0.06f, 0.02f, -0.04f), back);
        Symmetry.Pair(u, "spine.003",
            Slab(MaterialSlot.Energy, 0.034f, 0.006f,
                V(0.14f, 0.04f), V(0.32f, 0.14f), V(0.42f, 0.00f), V(0.28f, -0.04f)),
            At(0.06f, 0.02f, -0.04f), back);
    }

    private static void AttachTwinAetherSabers(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        Vector2[] saber =
        [
            V(0.45f, 0f), V(0.75f, 0.45f), V(0.55f, 0.82f), V(-0.15f, 1f),
            V(-0.62f, 0.72f), V(-0.42f, 0.35f), V(-0.45f, 0f),
        ];
        Vector2[] broad =
        [
            V(0.50f, 0f), V(0.95f, 0.50f), V(0.75f, 0.86f), V(-0.18f, 1f),
            V(-0.75f, 0.74f), V(-0.48f, 0.36f), V(-0.50f, 0f),
        ];
        foreach (float side in new[] { 1f, -1f })
        {
            u.With(new LongKnife
            {
                Hand = side > 0f ? "hand.L" : "hand.R",
                Point = ScreenPlane.Mirrored(u, side, 0.62f, 0.96f),
                Face = ScreenPlane.Toward(u),
                Fittings = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
                Blade = tier switch
                {
                    Tier.Standard => new Vector2(0.42f, 0.095f),
                    Tier.Elite => new Vector2(0.56f, 0.135f),
                    _ => new Vector2(0.68f, 0.165f),
                },
                Outline = elite ? broad : saber,
                Steel = champion ? MaterialSlot.Energy : MaterialSlot.Bone,
                Thickness = elite ? 0.022f : 0.018f,
            });
        }
    }
}
