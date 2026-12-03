using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sleek curved void scimitar or assassin blade gripped in <see cref="Hand"/> along <see cref="Point"/> in the unit's
/// stance: a wrapped haft with a pommel cap, a swept crossguard, a curved tapered blade whose flat faces
/// <see cref="Face"/> and sweeps toward <see cref="CurveSide"/>, and an optional glowing cutting edge.
/// </summary>
public sealed record VoidBlade : IPart
{
    private const float Handle = 0.085f, Root = 0.115f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the blade points from the fist in the unit's stance.</summary>
    public Vector3 Point { get; init; } = new(0.5f, -0.8f, 0.1f);

    /// <summary>Direction the blade's flat faces in the unit's stance.</summary>
    public Vector3 Face { get; init; } = Vector3.UnitZ;

    /// <summary>Sign (+1 or -1) controlling which side the scimitar curves toward in screen space.</summary>
    public float CurveSide { get; init; } = 1f;

    /// <summary>Blade length past the crossguard.</summary>
    public float Length { get; init; } = 0.44f;

    /// <summary>Maximum width of the curved blade belly.</summary>
    public float Width { get; init; } = 0.085f;

    public float Thickness { get; init; } = 0.016f;

    /// <summary>Main blade body material.</summary>
    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    /// <summary>Optional glowing outer cutting edge material.</summary>
    public MaterialSlot? Edge { get; init; } = MaterialSlot.Energy;

    /// <summary>Crossguard and pommel material.</summary>
    public MaterialSlot Guard { get; init; } = MaterialSlot.Trim;

    /// <summary>Gripped handle material.</summary>
    public MaterialSlot Haft { get; init; } = MaterialSlot.Hide;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Point), Face);
        u.Rigid(Hand, Tube(Haft, [new(0, -Handle, 0), new(0, Handle, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Spike(Guard, 0.024f, 0.055f, 6), Rot(180f) * At(0, -Handle, 0) * fist);
        u.Rigid(Hand, Box(Guard, Width * 1.45f, 0.028f, Thickness + 0.02f, 0.006f), At(0, Root - 0.012f, 0) * fist);
        float len = Length, w = Width, s = CurveSide >= 0f ? 1f : -1f;
        Vector2[] body =
        [
            V(s * (-w * 0.28f), Root),
            V(s * (w * 0.36f), Root),
            V(s * (w * 0.85f), Root + (len * 0.36f)),
            V(s * (w * 1.05f), Root + (len * 0.7f)),
            V(s * (w * 0.35f), Root + len),
            V(s * (w * 0.3f), Root + (len * 0.65f)),
            V(s * (-w * 0.05f), Root + (len * 0.32f)),
        ];
        if (s < 0f) Array.Reverse(body);
        u.Rigid(Hand, Slab(Blade, Thickness, Thickness * 0.28f, body), fist);
        if (Edge is { } edge)
        {
            Vector2[] strip =
            [
                V(s * (w * 0.56f), Root + (len * 0.18f)),
                V(s * (w * 1.16f), Root + (len * 0.42f)),
                V(s * (w * 1.24f), Root + (len * 0.72f)),
                V(s * (w * 0.38f), Root + (len * 1.04f)),
                V(s * (w * 0.82f), Root + (len * 0.68f)),
                V(s * (w * 0.65f), Root + (len * 0.38f)),
            ];
            if (s < 0f) Array.Reverse(strip);
            u.Rigid(Hand, Slab(edge, Thickness * 0.72f, 0.003f, strip), fist);
        }
    }
}
