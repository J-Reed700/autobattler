using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A dorsal hardlight barrier emitter pylon strapped to <c>spine.003</c> that projects one or more concentric glowing
/// emitter rings in <see cref="ViewerFrame"/> behind the sentinel's shoulders and head.
/// </summary>
public sealed record ArcEmitterRings : IPart
{
    public string Bone { get; init; } = "spine.003";

    public MaterialSlot Pylon { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Ring { get; init; } = MaterialSlot.Stone;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>Number of concentric barrier rings projected behind the sentinel (1 to 3).</summary>
    public int Rings { get; init; } = 1;

    /// <summary>Radius of the outermost emitter ring in metres.</summary>
    public float Radius { get; init; } = 0.42f;

    /// <summary>Whether to add wide horizontal barrier arms flanking the emitter spine.</summary>
    public bool Winged { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 spine = ViewerFrame.On(u, Bone, new(0f, 1.48f, -0.14f), 0.12f);
        u.Rigid(Bone, Box(Pylon, 0.14f, 0.30f, 0.11f, 0.016f), spine);
        u.Rigid(Bone, Box(Trim, 0.17f, 0.045f, 0.13f, 0.01f), At(0f, 0.14f, 0f) * spine);
        u.Rigid(Bone, Ball(Core, 0.052f, 10), At(0f, 0.21f, 0.01f) * spine);
        if (Winged)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Matrix4x4 fin = Rot(0f, 0f, side * 34f) * At(side * 0.13f, 0.09f, -0.01f) * spine;
                u.Rigid(Bone, Box(Pylon, 0.055f, 0.22f, 0.05f, 0.01f), fin);
                u.Rigid(Bone, Box(Trim, 0.025f, 0.24f, 0.058f, 0.006f), At(side * 0.02f, 0f, 0f) * fin);
            }
        }
        Matrix4x4 halo = ViewerFrame.On(u, Bone, new(0f, 1.54f, 0f), 0.25f);
        for (int i = 0; i < Rings; i++) AttachRing(u, halo, Radius - (i * 0.11f), i == 0 ? 0.022f : 0.016f, i);
    }

    private void AttachRing(UnitBuild u, Matrix4x4 frame, float radius, float thickness, int index)
    {
        if (radius < 0.14f) return;
        Vector3[] loop = Enumerable.Range(0, 25).Select(k =>
        {
            float a = MathF.Tau * k / 24f;
            return new Vector3(radius * MathF.Cos(a), radius * MathF.Sin(a), -index * 0.025f);
        }).ToArray();
        u.Rigid(Bone, Tube(Ring, loop, thickness, 8), frame);
    }
}
