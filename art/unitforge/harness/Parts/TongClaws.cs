using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Heavy forged iron tong-claws dangling symmetrically beneath a floating hull or crucible rim: each claw sweeps out
/// past a heavy elbow knuckle and hooks inward toward an open pincer jaw at the bottom, leaving the central core clear.
/// </summary>
public sealed record TongClaws : IPart
{
    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>Height where the claws root inside the hull rim.</summary>
    public required float Root { get; init; }

    /// <summary>Radial offset from the centre line where each claw roots.</summary>
    public required float Radius { get; init; }

    /// <summary>Vertical drop from the root down to the hooked jaw tips.</summary>
    public required float Reach { get; init; }

    /// <summary>Tube radius at the claw elbow.</summary>
    public float Thickness { get; init; } = 0.048f;

    /// <summary>Whether to add heavy forged outer shoulder brackets at each claw elbow.</summary>
    public bool Guards { get; init; }

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u)
    {
        Vector3[] path =
        [
            new(Radius * 0.96f, Root, 0f),
            new(Radius * 1.24f, Root - (Reach * 0.36f), 0f),
            new(Radius * 1.12f, Root - (Reach * 0.70f), 0f),
            new(Radius * 0.68f, Root - Reach, 0f),
        ];
        float[] radii = [Thickness * 0.88f, Thickness * 1.06f, Thickness * 0.88f, Thickness * 0.56f];
        Shape claw = Tube(Metal, path, radii, 8);
        Shape knuckle = Ball(Metal, Thickness * 1.2f, 8).Moved(At(path[1]));
        Shape guard = Box(Trim, Thickness * 1.4f, Thickness * 2.2f, Thickness * 1.8f, 0.01f)
            .Moved(At(Radius * 1.26f, Root - (Reach * 0.30f), 0f));

        foreach (float offset in new[] { 62f, -62f, 180f })
        {
            float a = (Faceted.Viewer + offset) * MathF.PI / 180f;
            Matrix4x4 turn = Matrix4x4.CreateRotationY(-a);
            Seat.Rigid(u, claw, turn);
            Seat.Rigid(u, knuckle, turn);
            if (Guards) Seat.Rigid(u, guard, turn);
        }
    }
}
