using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A rack of shells hung at the hip: a boxy magazine on the belt holding <see cref="Count"/> shells upright side by
/// side, each a short steel casing with a glowing nose standing out of the top. A shell magazine, an ammunition pouch,
/// a rack of grenades.
/// </summary>
public sealed record ShellRack : IPart
{
    public string Bone { get; init; } = "hips";

    /// <summary>The magazine's middle, in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0.25f, 0.94f, 0.02f);

    public int Count { get; init; } = 3;

    public MaterialSlot Casing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Shell { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The shells' glowing noses.</summary>
    public MaterialSlot Nose { get; init; } = MaterialSlot.Lava;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Vector3.UnitY);
        float pitch = 0.062f, span = pitch * Count;
        u.Rigid(Bone, Box(Casing, 0.1f, 0.15f, span + 0.03f, 0.012f), At(0, -0.03f, 0) * Rot(0, 90, 0) * frame);
        for (int k = 0; k < Count; k++)
        {
            Matrix4x4 at = At(0, 0.05f, (k - ((Count - 1) / 2f)) * pitch) * Rot(0, 90, 0) * frame;
            u.Rigid(Bone, Cyl(Shell, 0.026f, 0.1f, 8), at);
            u.Rigid(Bone, Spike(Nose, 0.026f, 0.06f, 8), At(0, 0.05f, 0) * at);
        }
    }
}
