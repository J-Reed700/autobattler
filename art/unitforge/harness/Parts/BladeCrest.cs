using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A blade crest standing on a helm's midline: one flat fin of metal rising from the top of the brow to a point over the
/// crown and falling away to the nape, its foot sunk into the helm. It lies in the head's midplane,
/// so it is symmetric by construction, and from the house camera it reads as a narrow upright fin over the helm. Seat it at
/// the crown of the helm it stands on.
/// </summary>
public sealed record BladeCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The crown of the helm, where the fin stands.</summary>
    public Vector3 Crown { get; init; } = Greathelm.Crown;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>How far the fin rises above the crown.</summary>
    public float Height { get; init; } = 0.2f;

    public void Attach(UnitBuild u)
    {
        float h = Height;
        Vector2[] fin =
        [
            V(0.105f, -0.075f), V(0.09f, h * 0.5f), V(0.045f, h), V(-0.04f, h * 0.72f), V(-0.135f, h * 0.3f), V(-0.112f, -0.1f),
            V(0f, -0.11f),
        ];
        Seat.Rigid(u, Slab(Metal, 0.04f, 0.01f, fin), Matrix4x4.CreateRotationY(-MathF.PI / 2) * At(Crown));
    }
}
