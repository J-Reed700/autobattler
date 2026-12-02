using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>A sunburst of flat rays round a <see cref="Halo"/>, long and short in turn, on the halo's seat.</summary>
public sealed record Sunburst : IPart
{
    public required Halo Around { get; init; }

    public MaterialSlot Material { get; init; } = MaterialSlot.Trim;

    public int Rays { get; init; } = 16;

    public float Long { get; init; } = 0.15f;

    public float Short { get; init; } = 0.085f;

    public void Attach(UnitBuild u)
    {
        float root = Around.Radius + 0.012f;
        Matrix4x4 frame = Around.Frame(u);
        for (int k = 0; k < Rays; k++)
        {
            float a = MathF.Tau * k / Rays, len = k % 2 == 0 ? Long : Short;
            Shape ray = Slab(Material, 0.012f, 0.003f, V(-0.026f, 0), V(0.026f, 0), V(0, len));
            u.Rigid(Around.Seat.Bone, ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2)) * At(root * MathF.Cos(a), root * MathF.Sin(a), 0)), frame);
        }
    }
}
