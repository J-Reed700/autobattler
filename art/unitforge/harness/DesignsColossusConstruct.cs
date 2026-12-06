using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Sovereign Colossus (<c>forge_colossus_construct</c>): a massive gilded Forge construct in burnished bronze plate
/// and blackened iron, with a blazing orange four-point star shining behind a radial iron chest grille, huge
/// symmetrical gilded anvil pauldrons with warm orange under-glow seams, heavy blackened-iron slab gauntlets
/// braced cleanly at waist height to leave the chest star unobstructed, a small closed bronze helm sunk cleanly
/// between the pauldrons with a crisp glowing orange visor slit, and an oxblood loincloth banner charged with a
/// gold four-point star. Elite doubles the anvil pauldrons, doubles the radial chest grille, adds gilded thigh
/// tassets and forearm armour, and widens the sabatons; Champion lowers the helm dome strictly beneath a tall
/// five-star gold crown rising cleanly above the pauldrons and reinforces the slab gauntlets in gold.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SovereignColossus(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.1f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Bones(1.44f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R")
            .Bones(1.24f * girth, 1f, "forearm.L", "forearm.R")
            .Bones(1.36f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, "hand.L", "hand.R")
            .Bones(1.45f, 1.22f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bone("neck", 1.1f, 0.38f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#e8ae3c")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#c8902e")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#120e12")))
            .Style(MaterialSlot.Lava, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#df540c"),
                new RampStyle(4, 0.35f, 0.05f, 10f, 1.2f)), 0f, 1f, true))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.38f);
        AlignChest(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        ColossusPose(u);
        AttachColossusKit(u, elite, champion);
        return u;
    }

    /// <summary>
    /// Braced wide colossus stance: heavy slab gauntlets held forward at waist height clear of the radial chest star.
    /// </summary>
    private static void ColossusPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, shoulder - chest);
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.31f, -0.62f + lift)
                + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.54f, -0.2f));
            Hands.Curl(u, "hand" + arm, 80f);
        }
    }

    private static void AttachColossusKit(UnitBuild u, bool elite, bool champion)
    {
        Seat helmSeat = Seat.On("head").Then(At(0f, -0.04f, 0.01f));
        AttachColossusHelm(u, helmSeat, champion);
        AttachColossusTorso(u, elite);
        AttachColossusShoulders(u, elite, champion);
        AttachColossusLegs(u, elite);
        AttachColossusGauntlets(u, elite, champion);
        AttachColossusCrown(u, helmSeat, champion);
        if (champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth,
                Trim = MaterialSlot.Gold,
                Collar = false,
                BackOffset = 0.055f,
                Sweep = 104f,
                Hem = 0.34f,
                Flare = 1.52f,
                Panels = 1,
            });
        }
    }

    private static void AttachColossusHelm(UnitBuild u, Seat helmSeat, bool champion) => u.With(
        new Greathelm
        {
            Seat = helmSeat,
            Metal = MaterialSlot.Armor,
            Trim = MaterialSlot.Gold,
            Hem = MaterialSlot.Gunmetal,
            Flat = true,
            Dome = champion ? 0.48f : 0.78f,
            Drop = 0.88f,
            Brow = 0.008f,
            Ridge = false,
            Tee = false,
            Slit = MaterialSlot.Abyss,
            Visor = 0.034f,
            VisorSweep = 88f,
            Recess = MaterialSlot.Abyss,
        },
        Faces.ColossusVisor() with { Seat = helmSeat });

    private static void AttachColossusTorso(UnitBuild u, bool elite)
    {
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor,
                Trim = MaterialSlot.Gold,
                Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null,
                PlackartTrim = false,
            },
            new RadialStarGrille
            {
                Centre = new Vector3(0f, 1.30f, 0.215f),
                Radius = elite ? 0.17f : 0.155f,
                Core = MaterialSlot.Lava,
                Halo = MaterialSlot.Energy,
                Doubled = elite,
            },
            new Tabard
            {
                Top = 1.06f,
                Hem = 0.62f,
                Sweep = 56f,
                Depth = 0.94f,
                Cloth = MaterialSlot.Cloth,
                Trim = MaterialSlot.Gold,
                Belt = null,
                Star = true,
            });
        AttachColossusFlanks(u);
    }

    private static void AttachColossusFlanks(UnitBuild u)
    {
        Matrix4x4 flank = Symmetry.ChestFrame(u, 1.24f, 0.02f, "spine.002");
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Armor, 0.13f, 0.26f, 0.3f, 0.024f),
            Rot(0f, 0f, -8f) * At(0.22f, 0.03f, 0f), flank);
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Plate, 0.11f, 0.16f, 0.27f, 0.02f),
            Rot(0f, 0f, -12f) * At(0.23f, -0.09f, 0.01f), flank);
        Symmetry.Pair(u, "spine.002", Box(MaterialSlot.Gold, 0.12f, 0.032f, 0.29f, 0.008f),
            Rot(0f, 0f, -10f) * At(0.225f, -0.02f, 0.01f), flank);
    }

    private static void AttachColossusShoulders(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shoulder = Symmetry.ChestFrame(u, 1.52f, -0.04f);
        float s = elite ? 1.12f : 0.98f;
        float px = elite ? 0.325f : 0.305f;
        Matrix4x4 seat = Matrix4x4.CreateScale(s) * Rot(0f, 0f, -18f) * At(px, 0f, 0f);
        Vector2[] anvil =
        [
            V(-0.115f, 0.028f), V(0.125f, 0.028f), V(0.10f, 0.082f), V(0.245f, 0.142f),
            V(0.175f, 0.178f), V(-0.145f, 0.178f), V(-0.175f, 0.136f), V(-0.088f, 0.082f),
        ];
        Vector2[] anvilRim =
        [
            V(-0.132f, 0.014f), V(0.142f, 0.014f), V(0.118f, 0.072f), V(0.268f, 0.142f),
            V(0.188f, 0.196f), V(-0.162f, 0.196f), V(-0.196f, 0.138f), V(-0.106f, 0.072f),
        ];
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Energy, 0.14f, 0.024f, 0.15f, 0.006f),
            At(0.01f, -0.022f, 0.015f) * seat, shoulder);
        Symmetry.Pair(u, "spine.003", Dome(MaterialSlot.Armor, 0.145f, 0.1f, seg: 16, lip: 0.018f), seat, shoulder);
        Symmetry.Pair(u, "spine.003", Shell(MaterialSlot.Gunmetal, [V(0.146f, -0.015f), V(0.151f, 0.015f)],
            0.014f, 360f, null, 90f, 16), seat, shoulder);
        Symmetry.Pair(u, "spine.003", Shape.BladeSlab(MaterialSlot.Gunmetal, anvilRim, 0.145f),
            At(0.012f, 0.025f, -0.008f) * seat, shoulder);
        Symmetry.Pair(u, "spine.003", Shape.BladeSlab(MaterialSlot.Gold, anvil, 0.17f),
            At(0.012f, 0.025f, 0.012f) * seat, shoulder);
        if (!elite) return;

        Matrix4x4 step = Matrix4x4.CreateScale(s) * Rot(0f, 0f, -26f) * At(px + 0.062f, -0.068f, 0f);
        Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Energy, 0.08f, 0.022f, 0.11f, 0.005f),
            At(0f, 0.018f, 0.015f) * step, shoulder);
        Symmetry.Pair(u, "spine.003", Dome(MaterialSlot.Armor, 0.148f, 0.088f, seg: 16, lip: 0.018f), step, shoulder);
        Symmetry.Pair(u, "spine.003", Shell(MaterialSlot.Gold, [V(0.148f, -0.02f), V(0.154f, 0.008f)],
            0.014f, 360f, null, 90f, 16), step, shoulder);
        AttachColossusStacks(u, shoulder, champion);
    }

    private static void AttachColossusStacks(UnitBuild u, Matrix4x4 shoulder, bool champion)
    {
        float h = champion ? 0.26f : 0.19f;
        float r = champion ? 0.05f : 0.046f;
        Matrix4x4 stack = Rot(0f, 0f, -10f) * At(0.265f, 0.17f, -0.11f);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, r, h, 10), stack, shoulder);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gold, r + 0.012f, 0.042f, 10),
            At(0f, h * 0.42f, 0f) * stack, shoulder);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Energy, r * 0.78f, 0.028f, 8),
            At(0f, (h * 0.5f) + 0.006f, 0f) * stack, shoulder);
        if (champion)
        {
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Energy, 0.04f, 0.095f, 8),
                At(0f, (h * 0.5f) + 0.014f, 0f) * stack, shoulder);
        }
    }

    private static void AttachColossusLegs(UnitBuild u, bool elite)
    {
        u.With(
            new BoxTassets
            {
                Plate = elite ? MaterialSlot.Gold : MaterialSlot.Armor,
                Edge = MaterialSlot.Trim,
                Belt = MaterialSlot.Gunmetal,
                Lames = elite ? 2 : 1,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor,
                Trim = MaterialSlot.Gold,
                Knee = MaterialSlot.Gold,
                Pointed = false,
                Sabatons = elite ? 1.42f : 1.18f,
            });
        u.Pair("thigh.L", Box(MaterialSlot.Armor, 0.095f, 0.24f, 0.18f, 0.02f),
            Rot(0f, 0f, -6f) * At(0.18f, 0.76f, 0.01f));
        u.Pair("shin.L", Box(MaterialSlot.Armor, 0.09f, 0.3f, 0.15f, 0.02f), At(0.125f, 0.32f, 0f));
        u.Pair("shin.L", Box(MaterialSlot.Gold, 0.14f, 0.05f, 0.17f, 0.012f), At(0.095f, 0.16f, 0f));
    }

    private static void AttachColossusGauntlets(UnitBuild u, bool elite, bool champion)
    {
        u.Soft(Shell(MaterialSlot.Gunmetal, [V(0.132f, 1.51f), V(0.118f, 1.56f)], 0.014f, 360f, new(1f, 0.92f),
            90f, 16), Id, "spine.003", "neck");
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Trim });

        u.With(new LimbPlate
        {
            Bone = "forearm.L",
            Span = new(0.12f, 0.84f),
            Radii = new(elite ? 0.088f : 0.076f, elite ? 0.072f : 0.062f),
            Plate = elite ? MaterialSlot.Gold : MaterialSlot.Armor,
            Rim = MaterialSlot.Trim,
        });
        float fs = champion ? 1.34f : elite ? 1.1f : 1f;
        Matrix4x4 fistAt = At(0.76f, 1.44f, -0.06f);
        u.Pair("hand.L", Box(MaterialSlot.Plate, 0.16f * fs, 0.18f * fs, 0.155f * fs, 0.018f), fistAt);
        u.Pair("hand.L", Box(champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            0.174f * fs, 0.046f * fs, 0.17f * fs, 0.008f), At(0f, -0.02f * fs, 0f) * fistAt);
        if (champion)
        {
            u.Pair("hand.L", Box(MaterialSlot.Plate, 0.05f * fs, 0.19f * fs, 0.17f * fs, 0.012f),
                At(0.082f * fs, 0.01f * fs, 0f) * fistAt);
        }
    }

    private static void AttachColossusCrown(UnitBuild u, Seat helmSeat, bool champion)
    {
        if (!champion)
        {
            Vector2[] crest =
            [
                V(-0.08f, 0f), V(-0.056f, 0.07f), V(-0.026f, 0.038f), V(0f, 0.095f),
                V(0.026f, 0.038f), V(0.056f, 0.07f), V(0.08f, 0f),
            ];
            helmSeat.Rigid(u, Slab(MaterialSlot.Gold, 0.034f, 0.006f, crest), At(0f, 1.8f, 0.01f));
        }
        else
        {
            u.With(new StarCrown
            {
                Seat = helmSeat.Resized(new Vector3(0f, 1.76f, 0f), 1.28f, new Vector3(0f, 0.04f, 0f)),
                Tall = 0.15f,
                Gold = MaterialSlot.Trim,
            });
        }
    }
}
