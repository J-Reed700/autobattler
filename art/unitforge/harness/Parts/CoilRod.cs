using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A Tesla coil rod: a metal shaft rising from a socket along an axis, wound with a few fat rings that shrink toward a
/// ball on its tip, spaced so the shaft shows between them, with plain shaft above the last ring. Horns on a capacitor, a
/// mast on a relay, a lightning rod on a pack.
/// </summary>
public sealed record CoilRod : IPart
{
    private const string Bone = "top";

    /// <summary>The foot of the rod, in bind space.</summary>
    public required Vector3 Root { get; init; }

    /// <summary>The way the rod points.</summary>
    public Vector3 Axis { get; init; } = Vector3.UnitY;

    public required float Length { get; init; }

    private const float Shaft = 0.038f;

    private const int Coils = 3;

    /// <summary>The radius of the lowest coil; each one above is smaller.</summary>
    private const float Coil = 0.062f;

    /// <summary>The radius of the ball on the tip.</summary>
    private const float Tip = 0.07f;

    public MaterialSlot Rod { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>The ball on the tip.</summary>
    public MaterialSlot Cap { get; init; } = MaterialSlot.Energy;

    /// <summary>Where the tip ball's centre sits, in bind space.</summary>
    public Vector3 End => Root + (Vector3.Normalize(Axis) * Length);

    public void Attach(UnitBuild u)
    {
        Vector3 axis = Vector3.Normalize(Axis);
        Matrix4x4 turn = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, axis));
        u.Rigid(Bone, Tube(Rod, [Root, End], [Shaft, Shaft * 0.8f], 8), Id);
        u.Rigid(Bone, Cyl(Metal, Shaft * 2.2f, Length * 0.12f, 10).Moved(At(0, Length * 0.04f, 0) * turn * At(Root)), Id);
        for (int k = 0; k < Coils; k++)
        {
            float step = k / (float)Math.Max(1, Coils - 1), r = Coil * (1f - (0.25f * step));
            u.Rigid(Bone, Torus.Of(Metal, r, r * 0.5f, 14, 6).Moved(At(0, Length * (0.2f + (0.4f * step)), 0) * turn * At(Root)), Id);
        }
        u.Rigid(Bone, Ball(Cap, Tip, 10), At(End));
    }
}
