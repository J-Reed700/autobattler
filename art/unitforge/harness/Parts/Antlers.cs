using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of branching antlers rising from a hooded head, each a swept beam with two tines. They are laid out square to the
/// viewer (see <see cref="ViewerFrame"/>), so the pair stands level and matched on screen although the head turns
/// three-quarter on. Seated on the head's bone, drawn for a hood that tops out near 1.84 m.
/// </summary>
public sealed record Antlers : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Material { get; init; } = MaterialSlot.Bone;

    /// <summary>Scales the antlers from their roots.</summary>
    public float Size { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, new Vector3(0, 1.7f, 0));
        Vector3[] beam = [new(0.045f, 0.0f, 0), new(0.09f, 0.12f, 0), new(0.125f, 0.21f, 0), new(0.115f, 0.3f, 0)];
        Vector3[] inner = [new(0.1f, 0.14f, 0), new(0.068f, 0.21f, 0), new(0.05f, 0.28f, 0)];
        Vector3[] outer = [new(0.125f, 0.21f, 0), new(0.18f, 0.24f, 0), new(0.225f, 0.3f, 0)];
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Seat.Bone, Antler(beam, [0.026f, 0.022f, 0.017f, 0.006f], side), frame);
            u.Rigid(Seat.Bone, Antler(inner, [0.017f, 0.012f, 0.004f], side), frame);
            u.Rigid(Seat.Bone, Antler(outer, [0.017f, 0.012f, 0.004f], side), frame);
        }
    }

    /// <summary>One tine or beam: <paramref name="path"/> scaled by <see cref="Size"/> and mirrored to <paramref name="side"/>.</summary>
    private Shape Antler(Vector3[] path, float[] radii, float side) =>
        Tube(Material, path.Select(p => new Vector3(side * p.X, p.Y, 0) * Size).ToArray(), radii.Select(r => r * Size).ToArray(), 7);
}
