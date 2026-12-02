using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A plain domed pauldron capping each shoulder, riding the upper arm; <see cref="Size"/> above 1 makes a heavier pair. The
/// dome stays bare: a rim round its foot, a toothed gear flange or stacked lames turn with the arm and read in the
/// three-quarter view as a stray strap, beads or parallel lines at board size.
/// </summary>
public sealed record DomePauldrons : IPart
{
    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public float Size { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        var plan = new Vector2(1f, 0.92f);
        Matrix4x4 cap = Matrix4x4.CreateScale(Size) * Rot(0, 0, -32) * At(0.205f, 1.475f, -0.05f);
        Seat.Pair(u, Dome(Plate, 0.105f, 0.075f, seg: 16, ellipse: plan), cap);
    }
}
