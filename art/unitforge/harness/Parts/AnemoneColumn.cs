using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hovering ribbed anemone column with trailing root tendrils below, a jagged bleached shell collar around its
/// upper rim, optional calcified column armour plates and root claws for elite tiers, and optional glowing blight
/// fissures down the column for apex tiers. Sits on <see cref="FloatRig"/>'s <c>body</c> bone.
/// </summary>
public sealed record AnemoneColumn : IPart
{
    public string Bone { get; init; } = "body";

    /// <summary>Height of the column underside above ground, in metres.</summary>
    public float Base { get; init; } = 0.42f;

    /// <summary>Total height of the column from base to calyx rim.</summary>
    public float Height { get; init; } = 0.90f;

    /// <summary>Mean radius of the column.</summary>
    public float Radius { get; init; } = 0.21f;

    /// <summary>Adds calcified shell armour plates encrusting the column and root claws (elite upgrade).</summary>
    public bool Armoured { get; init; }

    /// <summary>
    /// Adds glowing bioluminescent blight fissures running down the column flanks (champion upgrade).
    /// </summary>
    public bool Fissures { get; init; }

    public MaterialSlot Flesh { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Rib { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Collar { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Root { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        float top = Base + Height;
        Vector2[] profile =
        [
            V(0f, Base + 0.04f), V(Radius * 0.92f, Base), V(Radius * 1.05f, Base + (Height * 0.14f)),
            V(Radius * 0.86f, Base + (Height * 0.48f)), V(Radius * 0.96f, Base + (Height * 0.78f)),
            V(Radius * 1.24f, top), V(Radius * 0.72f, top), V(0f, top - 0.04f),
        ];
        u.Rigid(Bone, Shape.Lathe(Flesh, profile, 22, smoothProfile: true), Id);
        Ribs(u);
        CollarShards(u, top);
        RootTendrils(u);
        if (Armoured) ArmourPlates(u);
        if (Fissures) BlightFissures(u);
    }

    private void Ribs(UnitBuild u)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = MathF.Tau * k / 8f;
            float cx = MathF.Cos(a), sz = MathF.Sin(a);
            Vector3[] path =
            [
                new(cx * Radius * 0.98f, Base + (Height * 0.10f), sz * Radius * 0.98f),
                new(cx * Radius * 0.88f, Base + (Height * 0.48f), sz * Radius * 0.88f),
                new(cx * Radius * 1.14f, Base + (Height * 0.94f), sz * Radius * 1.14f),
            ];
            u.Rigid(Bone, Tube(Rib, path, [0.026f, 0.024f, 0.028f], 6), Id);
        }
    }

    private void CollarShards(UnitBuild u, float top)
    {
        float front = Faceted.Viewer * MathF.PI / 180f;
        int count = Armoured ? 12 : 10;
        float shardH = Armoured ? 0.19f : 0.14f;
        for (int k = 0; k < count; k++)
        {
            float a = MathF.Tau * k / count;
            float diff = MathF.Abs(MathF.IEEERemainder(a - front, MathF.Tau));
            if (diff < 0.65f) continue;
            Matrix4x4 at = Rot(30f, -a * 180f / MathF.PI, 0f)
                * At(MathF.Cos(a) * Radius * 1.14f, top - 0.05f, MathF.Sin(a) * Radius * 1.14f);
            u.Rigid(Bone, Spike(Collar, Armoured ? 0.064f : 0.052f, shardH, 4), at);
        }
    }

    private void RootTendrils(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, new Vector3(0f, Base + 0.04f, 0f));
        float girth = Armoured ? 1.32f : 1f;
        foreach (float side in new[] { -1f, 1f })
        {
            foreach (var (rx, ox, drop, z) in new[]
            {
                (0.05f, 0.08f, 0.30f, 0.04f),
                (0.11f, 0.18f, 0.27f, 0f),
                (0.15f, 0.26f, 0.23f, -0.05f),
            })
            {
                Vector3[] path = new Curve(
                    new(side * rx, 0.02f, z),
                    new(side * (rx + 0.03f), -drop * 0.45f, z + 0.02f),
                    new(side * ox, -drop * 0.82f, z),
                    new(side * (ox + 0.04f), -drop, z - 0.02f)).Path(7);
                MaterialSlot slot = Armoured && ox > 0.10f ? Collar : Root;
                u.Rigid(Bone, Tube(slot, path, [0.036f * girth, 0.030f * girth, 0.024f * girth,
                    0.018f * girth, 0.015f, 0.013f, 0.011f], 6), frame);
            }
        }
    }

    private void ArmourPlates(UnitBuild u)
    {
        u.Rigid(Bone, Shell(Collar, [V(Radius * 1.16f, Base + (Height * 0.16f)),
            V(Radius * 1.12f, Base + (Height * 0.44f))], 0.036f, 250f, null, Faceted.Viewer, 14), Id);
        u.Rigid(Bone, Shell(Collar, [V(Radius * 1.14f, Base + (Height * 0.52f)),
            V(Radius * 1.28f, Base + (Height * 0.80f))], 0.038f, 250f, null, Faceted.Viewer, 14), Id);
        foreach (float offset in new[] { -62f, 62f })
        {
            float a = (Faceted.Viewer + offset) * MathF.PI / 180f;
            u.Rigid(Bone, Spike(Collar, 0.044f, 0.14f, 4).Moved(Rot(38f, -a * 180f / MathF.PI, 0f)),
                At(MathF.Cos(a) * Radius * 1.18f, Base + (Height * 0.66f), MathF.Sin(a) * Radius * 1.18f));
        }
    }

    private void BlightFissures(UnitBuild u)
    {
        foreach (float offset in new[] { -24f, 24f, -84f, 84f })
        {
            float a = (Faceted.Viewer + offset) * MathF.PI / 180f;
            float cx = MathF.Cos(a), sz = MathF.Sin(a);
            Vector3[] vein =
            [
                new(cx * Radius * 1.12f, Base + (Height * 0.14f), sz * Radius * 1.12f),
                new(cx * Radius * 1.10f, Base + (Height * 0.48f), sz * Radius * 1.10f),
                new(cx * Radius * 1.22f, Base + (Height * 0.84f), sz * Radius * 1.22f),
            ];
            u.Rigid(Bone, Tube(Glow, vein, [0.022f, 0.026f, 0.022f], 6), Id);
        }
    }
}
