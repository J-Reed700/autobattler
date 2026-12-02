using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hard hat over a <see cref="HumanHead"/>: an iron dome sitting high on the skull with a ridge from brow to nape, a
/// brim all round that juts furthest over the brow, and a lamp on the front of the dome: a dark housing with a glowing
/// lens. The brim sits above the brows, so the face stays clear under it.
/// </summary>
public sealed record HardHat : IPart
{
    /// <summary>The dome is deeper front to back than it is wide.</summary>
    private static readonly Vector2 Plan = new(1f, 1.1f);

    private const float Radius = 0.094f, Height = 0.1f;

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The middle of the hat's rim, in the seat's bind space: just above the brows.</summary>
    public Vector3 Base { get; init; } = new(0, 1.752f, -0.006f);

    /// <summary>How far the brim reaches past the dome over the brow; it is half that at the back.</summary>
    public float Brim { get; init; } = 0.036f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Housing { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Lamp { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(Base);
        Seat.Rigid(u, Dome(Metal, Radius, Height, seg: 20, ellipse: Plan), at);
        float inner = Radius - 0.012f, outer = Radius + (Brim * 0.75f);
        Vector2[] ring = [V(inner, -0.012f), V(outer, -0.012f), V(outer, -0.002f), V(inner, 0.004f), V(inner, -0.012f)];
        Seat.Rigid(u, Shape.Lathe(Metal, ring, 22, radii: new(1f, Plan.Y * 1.12f)), At(0, 0, Brim * 0.25f) * at);
        Vector3[] ridge = [.. Enumerable.Range(0, 9).Select(k => RidgeAt(MathF.PI * (0.06f + (0.88f * k / 8f))))];
        Seat.Rigid(u, Tube(Metal, ridge, 0.016f, 6, 0.55f, Vector3.UnitX), at);
        LampOn(u, at);
    }

    /// <summary>The point on the dome's crown line at <paramref name="a"/> radians from the brow round to the nape.</summary>
    private static Vector3 RidgeAt(float a) => new(0, Height * MathF.Sin(a), Radius * Plan.Y * MathF.Cos(a));

    /// <summary>The lamp on the front of the dome above the brim, looking ahead and a little down.</summary>
    private void LampOn(UnitBuild u, Matrix4x4 at)
    {
        float rise = 0.036f, front = Radius * Plan.Y * MathF.Sqrt(1f - (rise * rise / (Height * Height)));
        Matrix4x4 lamp = Rot(96f) * At(0, rise, front + 0.012f) * at;
        Seat.Rigid(u, Cyl(Housing, 0.03f, 0.04f, 12), lamp);
        Seat.Rigid(u, Cyl(Housing, 0.034f, 0.01f, 12), At(0, 0.02f, 0) * lamp);
        Seat.Rigid(u, Cyl(Lamp, 0.024f, 0.01f, 12), At(0, 0.022f, 0) * lamp);
    }
}
