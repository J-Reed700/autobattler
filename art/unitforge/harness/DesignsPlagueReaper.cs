using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Plague Reaper (<c>enemy_plague_reaper</c>): a hunched hooded ossuary bone-armored plague executioner on <c>Ual</c>
/// cleanly gripping a dripping toxic-green scythe. Wears a deep pointed executioner cowl over a dark hollow with two
/// fierce toxic-green eyes, ossuary bone-ribbed torso armour over a tattered dark-plum shroud, and bone-plated
/// gauntlets and greaves. Elite thickens the frame, armours the cowl, adds heavy bone pauldrons, chest plackart, and
/// a barbed scythe blade; Champion drapes a torn executioner plague-cloak, raises a bone horn crown behind the cowl,
/// and widens the scythe with a blazing toxic-green venom cascade.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PlagueReaper(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.08f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.54f, "shoulder.L", "shoulder.R")
            .Bones(1.16f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.15f, 0.48f)
            .Tilt("spine.002", 12f).Tilt("spine.003", 15f)
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#24172a")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4a3448")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8c7d6e", 0.10f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dcd0b0", 0.12f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#e8dfc6", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#864f78", 0.10f, 0.04f))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#36323c")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a070e")))
            .Style(MaterialSlot.Energy, Kit.Ember("#8aff36"))
            .Glow(Rgb.FromHex("#8aff36"))
            .Backdropped(Rgb.FromHex("#0e2226"))
            .Scaled(1.16f * tier.Size());

        TokenStance.Square(u, knees: 32f, headOn: true);
        ReaperPose(u);
        AttachReaperGear(u, tier, elite, champion);
        return u;
    }

    private static void ReaperPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.34f, 0.24f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.38f, -0.36f, 0.80f));
        Hands.Curl(u, "hand.L", 55f);
    }

    private static void AttachReaperGear(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.54f, 0f), elite ? 1.24f : 1.16f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Shadow = MaterialSlot.Abyss, Rim = MaterialSlot.Armor,
                Band = elite ? MaterialSlot.Bone : null,
                Tail = champion ? 0f : (elite ? 1.35f : 1.2f),
                Plating = elite ? MaterialSlot.Armor : null,
                MantleDepth = 0.92f, MantleWidth = 0.82f, MantleSweep = 225f,
            },
            Faces.FungalHood(new Vector3(0f, 1.675f, DeepCowl.EyeDepth(0f, 1.675f)),
                "#8aff36", "#ebffcf") with { Seat = hood },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Width = 1.24f, Keel = null,
                Plackart = elite ? MaterialSlot.Bone : null,
            },
            new ScallopedSkirt
            {
                Hem = 0.30f, Apron = 0.56f, Flare = champion ? 1.42f : 1.22f,
                Belt = MaterialSlot.Bone, Cloth = MaterialSlot.Cloth,
                Buckle = elite ? MaterialSlot.Energy : MaterialSlot.Bone,
            },
            new Gauntlets { Plate = MaterialSlot.Bone, Trim = MaterialSlot.Armor, ClosedCuff = true },
            new Greaves
            {
                Plate = MaterialSlot.Bone, Trim = MaterialSlot.Armor, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.22f : 1f,
            },
            new PlagueScythe
            {
                Hand = "hand.R", Aim = new Vector3(-0.18f, 0.96f, 0.16f),
                Swing = new Vector3(-0.96f, 0.05f, 0.25f),
                Below = 0.56f, Above = elite ? 0.84f : 0.78f,
                Blade = champion ? new(0.68f, 0.50f) : elite ? new(0.60f, 0.44f) : new(0.54f, 0.38f),
                Shaft = MaterialSlot.Gunmetal, Metal = MaterialSlot.Plate,
                Fittings = MaterialSlot.Armor, Venom = MaterialSlot.Energy,
                Barbed = elite, Blazing = champion,
            });

        if (elite)
        {
            u.With(new PlatePauldrons
            {
                Offset = new(0.03f, -0.02f, 0f), Plate = MaterialSlot.Bone, Trim = MaterialSlot.Armor,
                Lames = 3, Size = 0.94f, Tip = 34f,
            });
        }
        if (!champion) return;
        u.With(
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.26f,
                Torn = true, Flare = 1.68f },
            new VoidHornCrown { Seat = hood, Anchor = new Vector3(0f, 1.76f, -0.02f), Size = 1.28f,
                Horn = MaterialSlot.Bone, Trim = MaterialSlot.Energy });
    }
}
