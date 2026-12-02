using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A wide conical kasa hat seated over a shadowed mask head: a shallow lacquered cone pitched back slightly so the face
/// shadow beneath stays readable, rimmed at the edge (with optional armoured rim plates on higher tiers) and capped
/// with a small finial. Hide the standard head bone under it and pin <see cref="Faces.Ronin"/> to the same seat.
/// </summary>
public sealed record KasaHat : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>Outer radius of the wide conical brim.</summary>
    public float Radius { get; init; } = 0.34f;

    /// <summary>Cone rise from rim to peak.</summary>
    public float Height { get; init; } = 0.13f;

    /// <summary>Pitch-back angle in degrees so the front rim clears the eyes from the house camera.</summary>
    public float Tilt { get; init; } = -11f;

    public MaterialSlot Cone { get; init; } = MaterialSlot.Wood;

    public MaterialSlot Rim { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional outer armoured rim band, e.g. for an elite upgrade.</summary>
    public MaterialSlot? ArmourRim { get; init; }

    /// <summary>Shadowed head/mask underneath the hat.</summary>
    public MaterialSlot Shadow { get; init; } = MaterialSlot.Abyss;

    /// <summary>Lower face mask (menpo) under the eyes.</summary>
    public MaterialSlot Mask { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        // Smooth head silhouette in deep shadow under the hat, plus a lower face mask/menpo.
        Seat.Rigid(u, Ball(Shadow, 0.095f, 0.118f, 0.102f, 14, 8), At(0, 1.675f, 0.005f));
        Seat.Rigid(u, Shell(Mask, [V(0.092f, 1.56f), V(0.102f, 1.62f), V(0.096f, 1.655f)], 0.016f, 180f, new(1f, 1.08f),
            90f, 14), At(0, 0, 0.004f));
        Matrix4x4 hat = Rot(Tilt) * At(0, 1.748f, -0.015f);
        float r = Radius, h = Height;
        Vector2[] cone = [V(r, 0f), V(r * 0.68f, h * 0.42f), V(r * 0.34f, h * 0.78f), V(0.036f, h), V(0f, h + 0.01f)];
        Seat.Rigid(u, Shell(Cone, cone, 0.016f, 360f, null, 90f, 22), hat);
        Seat.Rigid(u, Shell(Rim, [V(r + 0.012f, -0.008f), V(r - 0.012f, 0.014f)], 0.016f, 360f, null, 90f, 22), hat);
        if (ArmourRim is { } plate)
        {
            Seat.Rigid(u, Shell(plate, [V(r + 0.03f, -0.014f), V(r + 0.004f, 0.024f)], 0.02f, 360f, null, 90f, 22),
                hat);
        }
        Seat.Rigid(u, Cyl(Rim, 0.042f, 0.022f, 10), At(0, h + 0.012f, 0) * hat);
        Seat.Rigid(u, Spike(Rim, 0.022f, 0.042f, 8), At(0, h + 0.02f, 0) * hat);
    }
}
