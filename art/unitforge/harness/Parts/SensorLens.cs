using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A machine's sensor lens: a glowing ball set in a raised n-gon bezel on its hull, the bezel's rim picked out in trim,
/// looking out along a direction. One clear focal point for a walker or turret that has no face.
/// </summary>
public sealed record SensorLens : IPart
{
    private const string Bone = "body";

    /// <summary>The lens's centre, on the hull's surface, in bind space.</summary>
    public required Vector3 Centre { get; init; }

    /// <summary>The way the lens looks: level toward the viewer.</summary>
    private static Vector3 Look => Faceted.Normal(1, Faceted.Viewer, 0);

    /// <summary>The glowing ball's radius.</summary>
    public float Radius { get; init; } = 0.05f;

    private const int Sides = 6;

    public MaterialSlot Bezel { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The line round the bezel's rim.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Lens { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Vector3 look = Vector3.Normalize(Look);
        Matrix4x4 turn = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, look)) * At(Centre);
        u.Rigid(Bone, Faceted.Band(Bezel, Sides, 90f, Radius * 0.85f, Radius * 1.45f,
            -Radius * 0.6f, Radius * 0.35f), turn);
        u.Rigid(Bone, Faceted.Band(Edge, Sides, 90f, Radius * 1.32f, Radius * 1.75f,
            -Radius * 0.6f, Radius * 0.25f), turn);
        u.Rigid(Bone, Ball(Lens, Radius, 10), At(Centre + (look * (Radius * 0.15f))));
    }
}
