using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Penumbra Stalker: a sleek umbral panther on <see cref="BeastRig"/> with an obsidian coat, five swept
/// silver-gold crescent blade-fins lined with violet energy running down its arched spine, an ivory
/// crescent faceplate mask over its muzzle with glowing violet-amber eyes, ivory paw claws, and a long whip
/// tail curled high over its back ending in a curved crescent moon-blade. Elite adds sculpted ivory
/// shoulder and haunch armour plates and thicker, taller spine blade-fins; champion lowers the lead head
/// and raises a second masked panther head high from the shoulders on an arched neck.
/// </summary>
public static partial class Designs
{
    private static (float Z, float Y, float W, float H)[] PantherTorso =>
    [
        (-0.56f, 0.79f, 0.062f, 0.062f),
        (-0.46f, 0.80f, 0.118f, 0.128f),
        (-0.30f, 0.81f, 0.125f, 0.135f),
        (-0.12f, 0.82f, 0.095f, 0.105f),
        (0.08f, 0.82f, 0.118f, 0.148f),
        (0.24f, 0.84f, 0.138f, 0.178f),
        (0.38f, 0.87f, 0.122f, 0.155f),
        (0.49f, 0.91f, 0.086f, 0.106f),
    ];

    private static string[] PantherTrunk => ["pelvis", "spine1", "spine2", "chest"];

    private static Vector3[] PantherNeck =>
        [new(0f, 0.89f, 0.38f), new(0f, 0.94f, 0.48f), new(0f, 0.98f, 0.56f), new(0f, 1.005f, 0.63f)];

    private static Vector3[] PantherTail =>
    [
        new(0f, 0.83f, -0.50f),
        new(0f, 0.87f, -0.68f),
        new(0f, 0.96f, -0.84f),
        new(0f, 1.07f, -0.94f),
        new(0f, 1.18f, -0.92f),
    ];

    private static UnitBuild PenumbraStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = new UnitBuild(new BeastRig(), UnitFaction.Eclipse)
            .Bones(0.9f * girth, 1.04f, "humerus.L", "humerus.R", "radius.L", "radius.R",
                "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(0.95f * girth, 1f, "scap.L", "scap.R", "femur.L", "femur.R")
            .Bones(1.06f, 1.06f, "head", "jaw")
            .Tilt("neck1", -12f).Tilt("head", 6f)
            .Style(MaterialSlot.Hide, new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#2f2146"),
                RampStyle.Material), 0.35f, 12f, false))
            .Style(MaterialSlot.Plate, Dulled("#e8d8b0", 0.08f))
            .Style(MaterialSlot.Trim, Dulled("#ebd07a", 0.08f))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#f0d8c8")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a1e5a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Ember("#d47aff"))
            .Glow(Rgb.FromHex("#d47aff"))
            .Backdropped(Rgb.FromHex("#231236"))
            .Scaled(tier.Size());
        Vector3 headDrop = king ? new Vector3(0.06f, -0.08f, 0.16f) : Vector3.Zero;
        PantherBody(u, headDrop, elite);
        var seat = king
            ? Seat.On("head").Then(At(headDrop))
            : Seat.On("head");
        u.With(
            new PantherHead { Seat = seat, Crest = elite ? 1.25f : 1f, EarSweep = king ? 52f : 0f },
            Faces.PantherMask() with { Seat = seat });
        PantherLegs(u, elite);
        PantherTailAndFins(u, elite, king);
        if (king)
        {
            u.Faced(6f);
            PantherSecondHead(u);
        }
        return u;
    }

    private static void PantherBody(UnitBuild u, Vector3 headDrop, bool elite)
    {
        float g = elite ? 1.08f : 1f;
        var path = PantherTorso.Select(s => new Vector3(0f, s.Y, s.Z)).ToArray();
        u.Soft(Shape.Sweep(MaterialSlot.Hide, path, PantherTorso.Select(s => s.W * g).ToArray(),
            PantherTorso.Select(s => s.H * g).ToArray(), 14, Vector3.UnitY), Id, PantherTrunk);
        Vector3[] neck = [.. PantherNeck.Select((p, k) => p + (headDrop * (k / 3f)))];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck, [0.115f, 0.098f, 0.084f, 0.076f],
            [0.135f, 0.11f, 0.092f, 0.082f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2", "head");
        if (!elite) return;
        u.Pair("scap.L", Slab(MaterialSlot.Plate, 0.032f, 0.01f,
            V(-0.075f, -0.05f), V(0f, -0.115f), V(0.085f, -0.055f), V(0.09f, 0.065f), V(-0.03f, 0.11f))
            .Moved(Rot(0f, 84f, -12f)), At(0.195f, 0.84f, 0.34f));
        u.Pair("femur.L", Slab(MaterialSlot.Plate, 0.032f, 0.01f,
            V(-0.08f, -0.05f), V(0f, -0.115f), V(0.075f, -0.055f), V(0.085f, 0.065f), V(-0.04f, 0.105f))
            .Moved(Rot(0f, 84f, 10f)), At(0.208f, 0.77f, -0.35f));
        u.Soft(Tube(MaterialSlot.Plate, [new(-0.075f, 0.94f, 0.40f), new(0f, 0.79f, 0.46f),
            new(0.075f, 0.94f, 0.40f)], [0.022f, 0.03f, 0.022f], 8), Id, "chest", "neck1");
    }

    private static void PantherLegs(UnitBuild u, bool elite)
    {
        const MaterialSlot hide = MaterialSlot.Hide;
        Vector3[] fore = [new(0.10f, 0.90f, 0.31f), new(0.125f, 0.70f, 0.39f),
            new(0.128f, 0.46f, 0.31f), new(0.125f, 0.28f, 0.315f), new(0.125f, 0.10f, 0.33f)];
        u.SoftPair(Tube(hide, fore, [0.102f, 0.086f, 0.058f, 0.042f, 0.036f], 10), Id,
            "scap.L", "humerus.L", "radius.L", "fpaw.L");
        Vector3[] hind = [new(0.088f, 0.84f, -0.42f), new(0.118f, 0.68f, -0.33f),
            new(0.128f, 0.50f, -0.26f), new(0.128f, 0.25f, -0.45f), new(0.125f, 0.08f, -0.41f)];
        u.SoftPair(Tube(hide, hind, [0.116f, 0.102f, 0.062f, 0.04f, 0.034f], 10), Id,
            "femur.L", "tibia.L", "meta.L", "hpaw.L");
        u.Pair("fpaw.L", Ball(hide, 0.058f, 0.036f, 0.074f, 9, 5), At(0.125f, 0.045f, 0.37f));
        u.Pair("hpaw.L", Ball(hide, 0.054f, 0.034f, 0.07f, 9, 5), At(0.125f, 0.042f, -0.36f));
        foreach (float dx in new[] { -0.022f, -0.007f, 0.007f, 0.022f })
        {
            u.Pair("fpaw.L", Spike(MaterialSlot.Bone, 0.007f, 0.038f, 4).Moved(Rot(112f)),
                At(0.125f + dx, 0.032f, 0.42f));
            u.Pair("hpaw.L", Spike(MaterialSlot.Bone, 0.006f, 0.032f, 4).Moved(Rot(112f)),
                At(0.125f + dx, 0.03f, -0.315f));
        }
        if (!elite) return;
        u.Pair("radius.L", Slab(MaterialSlot.Plate, 0.024f, 0.006f,
            V(-0.028f, -0.08f), V(0.03f, -0.07f), V(0.034f, 0.08f), V(-0.024f, 0.08f))
            .Moved(Rot(0f, 84f, 0f)), At(0.172f, 0.34f, 0.32f));
    }

    private static void PantherTailAndFins(UnitBuild u, bool elite, bool king)
    {
        float[] zs = [0.24f, 0.10f, -0.05f, -0.21f, -0.37f];
        float[] hs = [0.15f, 0.195f, 0.18f, 0.15f, 0.12f];
        for (int k = 0; k < zs.Length; k++)
        {
            float z = zs[k], yTop = PantherSpineTop(z) + (elite ? 0.01f : 0f);
            string bone = z > 0.17f ? "chest" : z > -0.05f ? "spine2" : z > -0.28f ? "spine1" : "pelvis";
            float h = hs[k] * (elite ? 1.38f : 1f), sw = h * 0.84f, d = elite ? 0.038f : 0.026f;
            Matrix4x4 at = Rot(0f, 90f, 0f) * At(0f, yTop - 0.018f, z);
            u.Rigid(bone, CrescentBlade.Fin(MaterialSlot.Trim, h, sw, d), at);
            u.Rigid(bone, Ball(MaterialSlot.Energy, d * 0.62f, 0.026f, 0.036f, 8, 4),
                At(0f, yTop + 0.006f, z + 0.01f));
        }
        u.Soft(Tube(MaterialSlot.Hide, PantherTail, [0.038f, 0.03f, 0.025f, 0.021f, 0.018f], 8),
            Id, "pelvis", "tail1", "tail2", "tail3", "tail4");
        float moonR = king ? 0.21f : elite ? 0.185f : 0.145f;
        Matrix4x4 tipAt = Rot(0f, 90f, 34f) * At(PantherTail[^1] + new Vector3(0f, 0.01f, 0.01f));
        u.Rigid("tail4", CrescentBlade.Moon(MaterialSlot.Trim, moonR, 0.44f, elite ? 0.034f : 0.026f), tipAt);
    }

    private static float PantherSpineTop(float z)
    {
        int i = Math.Clamp(Array.FindIndex(PantherTorso, s => s.Z > z) - 1, 0, PantherTorso.Length - 2);
        var (a, b) = (PantherTorso[i], PantherTorso[i + 1]);
        float t = Math.Clamp((z - a.Z) / (b.Z - a.Z), 0f, 1f);
        return float.Lerp(a.Y + a.H, b.Y + b.H, t);
    }

    private static void PantherSecondHead(UnitBuild u)
    {
        Vector3 pivot = new(0f, 0.99f, 0.62f);
        Vector3 skull = new(-0.14f, 1.30f, 0.56f);
        Matrix4x4 place = At(-pivot) * Matrix4x4.CreateScale(0.95f) * Matrix4x4.CreateRotationX(-0.08f)
            * Matrix4x4.CreateRotationY(0.18f) * At(skull);
        Vector3 root = new(-0.04f, 0.92f, 0.34f);
        Vector3 back = Vector3.Transform(new Vector3(0f, 1.0f, 0.57f), place);
        Vector3[] neck =
        [
            root,
            Vector3.Lerp(root, back, 0.35f) + new Vector3(-0.03f, 0.05f, -0.02f),
            Vector3.Lerp(root, back, 0.72f) + new Vector3(-0.01f, 0.04f, 0f),
            back,
        ];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck, [0.105f, 0.088f, 0.078f, 0.072f],
            [0.12f, 0.098f, 0.084f, 0.078f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2");
        var seat = new Seat("neck2", place);
        Matrix4x4 jawOpen = At(0f, -0.945f, -0.66f) * Matrix4x4.CreateRotationX(0.24f) * At(0f, 0.945f, 0.66f);
        u.With(
            new PantherHead { Seat = seat, JawBone = "neck2", JawPose = jawOpen, Crest = 1.25f },
            Faces.PantherMask() with { Seat = seat });
    }
}
