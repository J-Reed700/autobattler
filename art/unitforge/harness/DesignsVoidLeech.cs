using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Abyssal Siphon (<c>void_leech</c>): a gaunt, slim, long-armed reef drainer with a tooth-ringed lamprey oral disc
/// for a face, gill collar folds across the upper chest, and two long mauve whip proboscises with glowing sucker
/// mouths lashing upward in S-curves from its wrists over weathered shell bracers, greaves, and a ragged plum
/// membrane wrap. Elite adds weathered shell chest and shoulder plates and bony rings thickening the proboscises;
/// champion grows a second lamprey disc-head on a thick stalk over the right shoulder and a torn plum membrane
/// cloak.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidLeech(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = OssuaryPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Hide, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.88f * girth, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(0.86f * girth, 1.10f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.92f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.05f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        LeechPose(u);
        u.With(
            new LampreyHead(),
            Faces.Lamprey(LampreyHead.FaceAt),
            new ScallopedSkirt { Hem = 0.36f, Apron = 0.62f, Flare = king ? 1.38f : 1.18f, Belt = MaterialSlot.Hide },
            new LimbPlate { Bone = "forearm.L", Span = new(0.14f, 0.86f), Radii = new(0.056f, 0.044f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Hide },
            new LimbPlate { Bone = "shin.L", Span = new(0.12f, 0.88f), Radii = new(0.072f, 0.058f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Hide },
            new ProboscisWhips { Girth = elite ? 1.28f : 1f, Reach = king ? 1.08f : 0.96f, Rings = elite });
        LeechWrap(u);
        if (elite) LeechElite(u);
        if (king) LeechSecondHead(u);
        return u;
    }

    /// <summary>
    /// Reaches both gaunt arms forward and slightly out in <see cref="ScreenPlane"/> so the S-curved whips frame the
    /// body compactly.
    /// </summary>
    private static void LeechPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.28f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.24f, rise) + (ScreenPlane.Toward(u) * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.25f, -0.8f));
            Hands.Curl(u, "hand" + arm, 55f);
        }
    }

    /// <summary>Ragged plum shoulder wrap and hide gill collar.</summary>
    private static void LeechWrap(UnitBuild u)
    {
        u.Rigid("spine.003", Shell(MaterialSlot.Cloth, [V(0.22f, 1.33f), V(0.205f, 1.43f), V(0.14f, 1.50f)], 0.013f,
            240f, new(1f, 0.8f), 270f, 16), At(0, 0, -0.015f));
        u.Rigid("spine.003", Shell(MaterialSlot.Hide, [V(0.145f, 1.45f), V(0.118f, 1.52f)], 0.014f, 210f, new(1f,
            0.85f), 90f, 14), At(0, 0, 0.005f));
    }

    /// <summary>Elite weathered shell chest plate, shoulder domes, and thigh cuisses.</summary>
    private static void LeechElite(UnitBuild u) => u.With(
        new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Hide, Keel = null },
        new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 0.98f },
        new LimbPlate { Bone = "thigh.L", Span = new(0.18f, 0.84f), Radii = new(0.088f, 0.072f),
            Plate = MaterialSlot.Armor, Rim = MaterialSlot.Hide });

    /// <summary>
    /// Champion: a second lamprey disc-head opening on a thick stalk over the right shoulder, plus a torn cloak.
    /// </summary>
    private static void LeechSecondHead(UnitBuild u)
    {
        Vector3 root = new(-0.14f, 1.44f, -0.04f), top = new(-0.32f, 1.78f, 0.04f);
        Vector3[] stalk = [root, new(-0.28f, 1.58f, -0.03f), top];
        u.Rigid("spine.003", Tube(MaterialSlot.Hide, stalk, [0.072f, 0.062f, 0.056f], 9), Id);
        Seat second = Seat.On("spine.003").Resized(new Vector3(0, 1.69f, 0), 0.92f, top - new Vector3(0, 1.56f, 0))
            .Then(Matrix4x4.CreateRotationY(0.28f));
        u.With(new LampreyHead { Seat = second, Disc = 0.135f },
            Faces.Lamprey(LampreyHead.FaceAt) with { Seat = second },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Hide, Collar = false, Hem = 0.28f, Torn = true,
                Flare = 1.55f });
    }

    /// <summary>Applies the Abyssal Verdance palette in clean two-tone ramps and capped lime bioluminescence.</summary>
    private static UnitBuild OssuaryPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, TwoTone.Of("#8a7f72", 0.09f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#d8ccb0", 0.12f, 0.05f))
        .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.11f, 0.05f))
        .Style(MaterialSlot.Cloth, TwoTone.Of("#4a3552", 0.10f, 0.04f))
        .Style(MaterialSlot.Bone, TwoTone.Of("#e6dcc0", 0.12f, 0.05f))
        .Style(MaterialSlot.Hide, TwoTone.Of("#64535f", 0.09f, 0.04f))
        .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4c4552", 0.08f, 0.03f))
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#a9b394"))
        .Glow(Rgb.FromHex("#9cff4a"))
        .Style(MaterialSlot.Energy, Kit.Ember("#9cff4a"))
        .Backdropped(Rgb.FromHex("#0e2226"));
}
