using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A forward-facing lamprey disc head on a thick hide neck: a flared circular oral disc in hide rimmed with mauve
/// membrane around a smooth sunken face plate where <see cref="Faces.Lamprey"/> stamps the tooth ring and glowing
/// throat cleanly without 3D spike speckle.
/// </summary>
public sealed record LampreyHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Hide { get; init; } = MaterialSlot.Hide;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Maw { get; init; } = MaterialSlot.Abyss;

    /// <summary>Radius of the outer lamprey oral disc, in metres.</summary>
    public float Disc { get; init; } = 0.142f;

    /// <summary>
    /// Draws the vertical hide neck column under the oral disc (set false when mounted directly on a calyx).
    /// </summary>
    public bool Neck { get; init; } = true;

    /// <summary>Bind-space point on the front of the oral disc where <see cref="Faces.Lamprey"/> pins.</summary>
    public static Vector3 FaceAt => new(0, 1.69f, 0.116f);

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(0, 1.69f, 0.01f);
        if (Neck)
        {
            Seat.Rigid(u, Tube(Hide, [new(0, 1.48f, -0.02f), new(0, 1.60f, -0.01f), new(0, 1.69f, 0.01f)],
                [0.064f, 0.072f, 0.082f], 10), Id);
        }
        Seat.Rigid(u, Ball(Hide, Disc * 0.86f, Disc * 0.88f, Disc * 0.88f, 14, 8), At(0, 0, -0.015f) * at);
        Vector2[] funnel = [V(Disc * 0.62f, -0.02f), V(Disc * 0.92f, 0.03f), V(Disc, 0.07f), V(Disc * 0.72f, 0.07f),
            V(0f, 0.055f)];
        Seat.Rigid(u, Shape.Lathe(Rim, funnel, 20, smoothProfile: true).Moved(Rot(90f)), At(0, 0, 0.04f) * at);
        Seat.Rigid(u, Cyl(Maw, Disc * 0.74f, 0.03f, 16).Moved(Rot(90f)), At(0, 0, 0.095f) * at);
    }
}
