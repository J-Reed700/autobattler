using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Ritual Acolyte (<c>mythic_ritual_acolyte</c>): the Arch-Lich Court's linked Phylactery shield channeler on
/// <c>Ual</c>. A hooded dark-violet and bone-trimmed ritualist holding a glowing emerald-violet Phylactery Lantern
/// aloft framed by an unmistakable orbiting ward-ring so players immediately spot them as the shield-shatter
/// priority target. Elite adds bone-trimmed shoulder pauldrons, a warding palm orb, and an enlarged ringed
/// phylactery reliquary; Champion raises a sweeping tattered violet cloak, a raised horned bone phylactery halo above
/// the cowl, and a colossal blazing dual-ringed phylactery censer angled cleanly clear of the hood and halo.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicRitualAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var greenRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var violetRamp = new RampStyle(3, 0.24f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.92f, 1.02f, "spine.001", "spine.002", "spine.003")
            .Style(MaterialSlot.Cloth, TwoTone.Of("#2c2044", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#4a3868", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#58427c", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d6bc", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#c4b28a", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#464256", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0812")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#5eff72"), greenRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#b85cff"), violetRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#5eff72"))
            .Backdropped(Rgb.FromHex("#141a24"))
            .Scaled(1.02f * tier.Size());

        TokenStance.Square(u, knees: 14f, headOn: true);
        Hands.Curl(u, "hand.R", 52f);
        AttachRitualAcolyteGarb(u, elite, champion);
        AttachPhylacteryLanternStaff(u, elite, champion);
        return u;
    }

    private static void AttachRitualAcolyteGarb(UnitBuild u, bool elite, bool champion)
    {
        float eyeY = 1.675f;
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Bone,
                Band = elite ? MaterialSlot.Bone : null,
                Hem = MaterialSlot.Bone, MantleSweep = 260f,
                ShoulderMantle = MaterialSlot.Hide,
            },
            Faces.NecroticEyes(new Vector3(0f, eyeY, DeepCowl.EyeDepth(0f, eyeY))),
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Energy,
            });

        if (elite) AttachRitualAcolyteUpgrades(u, champion);
    }

    private static void AttachRitualAcolyteUpgrades(UnitBuild u, bool champion)
    {
        u.With(
            new Capelet { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Bone },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Bone, Size = 1.16f },
            new PalmOrb
            {
                Hand = "hand.R",
                Radius = champion ? 0.082f : 0.068f,
                Offset = new Vector3(0f, 0.115f, 0.095f),
                Material = MaterialSlot.Crystal,
                Ring = MaterialSlot.Energy,
            });
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Bone, Collar = false,
            Hem = 0.22f, Torn = true, Flare = 1.72f,
        });
        // Raised radiant phylactery halo seated cleanly ABOVE and behind the hood crown (never cutting into face/cowl).
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.96f, -0.14f));
        u.Rigid("head", Faceted.Band(MaterialSlot.Energy, 24, 90f, 0.145f, 0.185f, -0.016f, 0.016f),
            Rot(90f) * halo);
        u.Rigid("head", Spike(MaterialSlot.Bone, 0.030f, 0.19f, 5), At(0f, 0.175f, 0f) * halo);
        Symmetry.Pair(u, "head", [
            Spike(MaterialSlot.Bone, 0.024f, 0.15f, 5).Moved(Rot(0f, 0f, -42f) * At(0.125f, 0.130f, 0f)),
            Ball(MaterialSlot.Crystal, 0.032f, 8).Moved(At(0.175f, 0.01f, 0.01f)),
        ], Id, halo);
    }

    private static void AttachPhylacteryLanternStaff(UnitBuild u, bool elite, bool champion)
    {
        // Raised phylactery lantern staff angled cleanly screen-right so its rings stay well clear of the hood & halo.
        Vector3 aim = Vector3.Normalize(new Vector3(champion ? 0.24f : 0.18f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.L", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.84f : elite ? 1.76f : 1.66f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.026f, 0.030f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachPhylacteryCageAndRing(u, head, elite, champion);
    }

    private static void AttachPhylacteryCageAndRing(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float cageR = champion ? 0.138f : elite ? 0.122f : 0.108f;
        float cageH = champion ? 0.28f : elite ? 0.24f : 0.21f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Bone, cageR * 0.92f, 0.044f, 8), At(0f, 0.02f, 0f) * head);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, cageR * 0.80f, cageH * 0.56f, cageR * 0.80f, 12, 8),
            At(0f, 0.04f + (cageH * 0.5f), 0f) * head);
        u.Rigid("hand.L", Dome(MaterialSlot.Bone, cageR * 1.05f, 0.092f, 8), At(0f, 0.04f + cageH, 0f) * head);
        u.Rigid("hand.L", Spike(MaterialSlot.Bone, 0.032f, 0.15f, 5), At(0f, 0.12f + cageH, 0f) * head);
        Symmetry.Pair(u, "hand.L", Tube(MaterialSlot.Gunmetal,
            [new(cageR * 0.85f, 0.02f, 0f), new(cageR * 0.98f, 0.04f + (cageH * 0.5f), 0f),
                new(cageR * 0.85f, 0.04f + cageH, 0f)],
            [0.026f, 0.024f, 0.026f], 6), Id, head);
        Matrix4x4 lanternMid = At(0f, 0.04f + (cageH * 0.5f), 0f) * head;
        float ringR = cageR * (champion ? 1.66f : elite ? 1.62f : 1.54f);
        u.Rigid("hand.L", Torus.Of(MaterialSlot.Crystal, ringR, 0.032f, 20, 7).Moved(Rot(68f, 0f, 22f)), lanternMid);
        Symmetry.Pair(u, "hand.L", Box(MaterialSlot.Bone, ringR * 0.86f, 0.034f, 0.034f, 0.008f)
            .Moved(Rot(0f, 0f, 22f) * At(ringR * 0.52f, 0f, 0f)), Id, lanternMid);
        if (!champion) return;
        u.Rigid("hand.L", Torus.Of(MaterialSlot.Energy, ringR * 1.12f, 0.030f, 20, 7)
            .Moved(Rot(68f, 0f, -24f)), lanternMid);
        u.Rigid("hand.L", Flame(MaterialSlot.Energy, new Vector3(0f, 0.21f + cageH, 0f),
            new Vector3(0f, 1f, 0.08f), Vector3.UnitZ, 0.26f, 0.064f), head);
    }
}
