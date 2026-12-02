using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Rift Hound: a black, deep-chested hellhound torn through from the rift. Pointed ears, ivory horns swept back along
/// the skull, burning eyes and throat, molten fissures across the ribs, a mane of rift fire licking back along the
/// tail, and a ridge of bone spikes down the back.
/// </summary>
public static partial class Designs
{
    // Torso cross-sections along the body (z): centre height, half-width, half-height. Deep chest, heavy haunch.
    private static (float Z, float Y, float W, float H)[] HoundTorso =>
    [
        (-0.57f, 0.78f, 0.07f, 0.07f), (-0.49f, 0.78f, 0.13f, 0.12f), (-0.35f, 0.77f, 0.15f, 0.14f),
        (-0.17f, 0.78f, 0.12f, 0.11f), (0.0f, 0.78f, 0.15f, 0.18f), (0.17f, 0.77f, 0.175f, 0.26f),
        (0.31f, 0.8f, 0.165f, 0.24f), (0.44f, 0.84f, 0.13f, 0.17f), (0.51f, 0.89f, 0.09f, 0.11f),
    ];

    private static string[] Trunk => ["pelvis", "spine1", "spine2", "chest"];

    /// <summary>The neck's centre line from the chest to the back of the skull.</summary>
    private static Vector3[] HoundNeck =>
        [new(0, 0.86f, 0.36f), new(0, 0.93f, 0.47f), new(0, 0.98f, 0.56f), new(0, 1.01f, 0.63f)];

    /// <summary>The tail's centre line from the rump to the tip, one point per tail bone after the pelvis.</summary>
    private static Vector3[] HoundTail =>
        [new(0, 0.82f, -0.5f), new(0, 0.8f, -0.7f), new(0, 0.73f, -0.86f),
         new(0, 0.64f, -0.99f), new(0, 0.56f, -1.07f)];

    private static float[] HoundTailRadii => [0.05f, 0.04f, 0.03f, 0.022f, 0.014f];

    /// <summary>How far the horns grow from elite up, on every head.</summary>
    private const float EliteHorns = 1.4f;

    private static UnitBuild RiftHound(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var energyRamp = new RampStyle(5, 0.42f, 0.1f, 32f, 1.3f);
        var u = new UnitBuild(new BeastRig(), UnitFaction.Void)
            .Bones(1f, 0.8f, "humerus.L", "humerus.R", "radius.L", "radius.R",
                "tibia.L", "tibia.R", "meta.L", "meta.R")
            .Bones(1f, 0.72f, "tail1", "tail2", "tail3", "tail4")
            .Style(MaterialSlot.Hide, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#3a2f3c"), RampStyle.Material), 0.35f, 12f, false))
            .Style(MaterialSlot.Bone, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#cbbd9a"), new RampStyle(5, 0.22f, 0.08f, 4f, 1f)),
                0.04f, 6f, false))
            .Bones(1.1f, 1.1f, "head", "jaw")
            .Tilt("neck1", -11f).Tilt("head", 5f)
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#6e666a")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#c9923a", 0.14f))
            .Glow(Rgb.FromHex("#ff4a1a"))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff7a1a"), energyRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Ember("#ff922c"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#7c2430")))
            .Backdropped(Rgb.FromHex("#2a0e10"))
            .Scaled(tier.Size());
        Vector3 lift = king ? ChampionHeadLift : Vector3.Zero;
        HoundBody(u, lift, king);
        var seat = Seat.On("head").Then(At(lift));
        u.With(new HoundHead { Seat = seat, Horns = king ? 1.55f : elite ? EliteHorns : 1f },
            Faces.Hound() with { Seat = seat });
        HoundLegs(u);
        HoundFire(u, elite, king);
        if (elite) HoundBarding(u, king);
        if (king) HoundPack(u);
        return u;
    }

    private static void HoundBody(UnitBuild u, Vector3 headLift, bool king)
    {
        float g = king ? 1.1f : 1f;
        var path = HoundTorso.Select(s => new Vector3(0, s.Y, s.Z)).ToArray();
        u.Soft(Shape.Sweep(MaterialSlot.Hide, path, HoundTorso.Select(s => s.W * g).ToArray(),
            HoundTorso.Select(s => s.H * g).ToArray(), 14, Vector3.UnitY), Id, Trunk);
        Vector3[] neck = [.. HoundNeck.Select((p, k) => p + (headLift * (k / 3f)))];
        u.Soft(Shape.Sweep(MaterialSlot.Hide, neck, [0.14f * g, 0.12f * g, 0.1f, 0.09f],
            [0.18f * g, 0.145f * g, 0.11f, 0.09f], 12, Vector3.UnitY), Id, "chest", "neck1", "neck2", "head");
        u.Soft(Tube(MaterialSlot.Hide, HoundTail, HoundTailRadii, 8), Id, "pelvis", "tail1", "tail2", "tail3", "tail4");
        for (int k = 0; k < 7; k++)
        {
            float z = 0.14f - (k * 0.1f);
            (float y, float h) = TorsoAt(z);
            string bone = z > 0.17f ? "chest" : z > -0.05f ? "spine2" : z > -0.28f ? "spine1" : "pelvis";
            float tall = 0.11f - (MathF.Abs(k - 1.5f) * 0.01f);
            u.Rigid(bone, Spike(MaterialSlot.Bone, 0.022f, tall, 5).Moved(Rot(-48)), At(0, y + (h * g) - 0.02f, z));
        }
        foreach (float side in new[] { 1f, -1f })
        {
            foreach (var crack in Fissures)
            {
                Vector3[] line = crack.Select(c => Flank(c.X, c.Y, side)).ToArray();
                u.Soft(Tube(MaterialSlot.Lava, line, 0.011f, 5, 0.5f, Vector3.UnitX * side), Id, Trunk);
            }
        }
    }

    /// <summary>Jagged molten cracks along the flanks as (z, height from -1 belly to 1 back) polylines.</summary>
    private static Vector2[][] Fissures =>
    [
        [new(0.3f, 0.75f), new(0.26f, 0.56f), new(0.29f, 0.4f), new(0.24f, 0.22f),
         new(0.27f, 0.04f), new(0.22f, -0.16f), new(0.25f, -0.42f)],
        [new(0.29f, 0.4f), new(0.21f, 0.33f), new(0.19f, 0.16f), new(0.14f, 0.04f)],
        [new(0.05f, 0.58f), new(0.01f, 0.42f), new(0.04f, 0.27f), new(0f, 0.1f)],
        [new(-0.3f, 0.66f), new(-0.35f, 0.47f), new(-0.31f, 0.3f), new(-0.37f, 0.1f),
         new(-0.32f, -0.1f), new(-0.38f, -0.34f)],
        [new(-0.31f, 0.3f), new(-0.4f, 0.22f), new(-0.44f, 0.05f)],
    ];

    /// <summary>The fire licks along the tail, front to tip, uneven so they flicker instead of combing.</summary>
    private static float[] TailFlames => [0.08f, 0.11f, 0.07f, 0.12f, 0.09f, 0.1f, 0.06f];

    private static (float Y, float H) TorsoAt(float z)
    {
        int i = Math.Clamp(Array.FindIndex(HoundTorso, s => s.Z > z) - 1, 0, HoundTorso.Length - 2);
        var (a, b) = (HoundTorso[i], HoundTorso[i + 1]);
        float t = Math.Clamp((z - a.Z) / (b.Z - a.Z), 0f, 1f);
        return (float.Lerp(a.Y, b.Y, t), float.Lerp(a.H, b.H, t));
    }

    private static Vector3 Flank(float z, float up, float side)
    {
        int i = Math.Clamp(Array.FindIndex(HoundTorso, s => s.Z > z) - 1, 0, HoundTorso.Length - 2);
        var (a, b) = (HoundTorso[i], HoundTorso[i + 1]);
        float t = Math.Clamp((z - a.Z) / (b.Z - a.Z), 0f, 1f);
        float w = float.Lerp(a.W, b.W, t) + 0.004f, h = float.Lerp(a.H, b.H, t) + 0.004f;
        float phi = MathF.Asin(Math.Clamp(up, -0.98f, 0.98f));
        return new Vector3(side * w * MathF.Cos(phi), float.Lerp(a.Y, b.Y, t) + (h * MathF.Sin(phi)), z);
    }

    private static void HoundLegs(UnitBuild u)
    {
        const MaterialSlot hide = MaterialSlot.Hide;
        Vector3[] fore =
        [
            new(0.105f, 0.9f, 0.31f), new(0.13f, 0.7f, 0.4f), new(0.135f, 0.46f, 0.32f),
            new(0.13f, 0.28f, 0.315f), new(0.13f, 0.11f, 0.33f),
        ];
        u.SoftPair(Tube(hide, fore, [0.112f, 0.097f, 0.062f, 0.042f, 0.037f], 10),
            Id, "scap.L", "humerus.L", "radius.L", "fpaw.L");
        Vector3[] hind =
        [
            new(0.09f, 0.86f, -0.42f), new(0.12f, 0.68f, -0.33f), new(0.135f, 0.5f, -0.26f),
            new(0.135f, 0.25f, -0.45f), new(0.13f, 0.08f, -0.41f),
        ];
        u.SoftPair(Tube(hide, hind, [0.132f, 0.115f, 0.066f, 0.04f, 0.035f], 10),
            Id, "femur.L", "tibia.L", "meta.L", "hpaw.L");
        u.Pair("fpaw.L", Ball(hide, 0.064f, 0.04f, 0.08f, 9, 5), At(0.13f, 0.05f, 0.37f));
        u.Pair("hpaw.L", Ball(hide, 0.06f, 0.038f, 0.076f, 9, 5), At(0.13f, 0.046f, -0.36f));
        foreach (float dx in new[] { -0.022f, 0f, 0.022f })
        {
            u.Pair("fpaw.L", Spike(MaterialSlot.Bone, 0.008f, 0.04f, 4).Moved(Rot(115)),
                At(0.13f + dx, 0.035f, 0.42f));
            u.Pair("hpaw.L", Spike(MaterialSlot.Bone, 0.007f, 0.034f, 4).Moved(Rot(115)),
                At(0.13f + dx, 0.033f, -0.31f));
        }
        u.Pair("humerus.L", Spike(MaterialSlot.Bone, 0.02f, 0.07f, 5).Moved(Rot(-40, 0, -50)),
            At(0.17f, 0.8f, 0.36f));
    }

    /// <summary>A crest of rift fire down the top of the neck, swept back in uneven clumps.</summary>
    private static void HoundMane(UnitBuild u, bool elite, bool king)
    {
        float scale = king ? 1.35f : elite ? 1.15f : 1f;
        Vector3 headTop = new(0, 1.05f + (king ? 0.16f : 0f), 0.5f + (king ? 0.08f : 0f));
        for (int k = 0; k < 9; k++)
        {
            float t = k / 8f;
            var at = Vector3.Lerp(headTop, new Vector3(0, 1.0f, 0.2f), t);
            string bone = t < 0.35f ? "neck2" : t < 0.7f ? "neck1" : "chest";
            int inClump = k % 3;
            float len = (0.11f + (0.07f * MathF.Sin(t * MathF.PI)) + (0.05f * (inClump == 1 ? 1 : 0))) * scale;
            float side = ((inClump - 1) * 0.018f) - (king ? 0.035f : 0f);
            Vector3 sweep = new(side * 0.6f, 1f, -0.7f - (0.3f * inClump));
            u.Rigid(bone, Flame(MaterialSlot.Energy, at with { X = side }, sweep, -Vector3.UnitZ, len, 0.036f), Id);
        }
    }

    private static void HoundFire(UnitBuild u, bool elite, bool king)
    {
        HoundMane(u, elite, king);
        float scale = king ? 1.48f : elite ? 1.25f : 1f;
        for (int k = 0; k < TailFlames.Length; k++)
        {
            float t = 1.6f + (k * 0.4f);
            int i = Math.Min((int)t, HoundTail.Length - 2);
            float f = t - i, top = float.Lerp(HoundTailRadii[i], HoundTailRadii[i + 1], f) * 0.25f;
            Vector3 at = Vector3.Lerp(HoundTail[i], HoundTail[i + 1], f) + new Vector3(0, top, 0);
            u.Rigid($"tail{(int)MathF.Round(t)}", Flame(MaterialSlot.Energy, at,
                new Vector3(0, 1f, -1.3f), -Vector3.UnitZ, TailFlames[k] * scale, 0.032f * (king ? 1.15f : 1f)), Id);
        }
    }
}
