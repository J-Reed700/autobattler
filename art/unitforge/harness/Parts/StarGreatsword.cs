using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A massive star-cut greatsword gripped along <see cref="Aim"/> in <see cref="Hand"/>: a two-handed grip with a
/// wheel pommel, a bold four-point star crossguard, and a broad steel blade etched with glowing four-point star
/// cutouts and a blazing cutting edge. Point-down planted poses set <see cref="Aim"/> downward and let the off-hand
/// grip the upper hilt.
/// </summary>
public sealed record StarGreatsword : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction from the grip toward the blade tip in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.04f, -1f, 0.04f);

    /// <summary>Desired facing normal of the blade's flat in the stance.</summary>
    public Vector3 Facing { get; init; } = new(0.35f, 0f, 0.94f);

    /// <summary>Blade length from guard to tip.</summary>
    public float Length { get; init; } = 0.98f;

    /// <summary>Blade half-width at the guard.</summary>
    public float Width { get; init; } = 0.056f;

    /// <summary>Half-span of the crossguard quillons.</summary>
    public float Quillons { get; init; } = 0.165f;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    /// <summary>Blazing cutting edge and star cutout glow.</summary>
    public MaterialSlot Edge { get; init; } = MaterialSlot.Lava;

    /// <summary>Crossguard and pommel.</summary>
    public MaterialSlot Guard { get; init; } = MaterialSlot.Gold;

    /// <summary>Two-handed grip leather.</summary>
    public MaterialSlot Haft { get; init; } = MaterialSlot.Hide;

    /// <summary>Number of glowing four-point star cutouts inlaid down the blade.</summary>
    public int StarsCount { get; init; } = 2;

    /// <summary>Adds an outer glowing bevel along the blade edges (champion upgrade).</summary>
    public bool BlazingEdge { get; init; }

    /// <summary>A closed fist mitt wrapping the grip cleanly so fingers never spike past the hilt.</summary>
    public MaterialSlot? Mitt { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 grip = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Facing);
        if (Mitt is { } mitt) u.Rigid(Hand, Ball(mitt, 0.058f, 0.064f, 0.058f, 14, 7), grip);
        u.Rigid(Hand, Tube(Haft, [new(0, -0.20f, 0), new(0, 0.09f, 0)], 0.017f, 8), grip);
        u.Rigid(Hand, Cyl(Guard, 0.04f, 0.028f, 12).Moved(Rot(90)), At(0, -0.22f, 0) * grip);
        float guardY = 0.105f;
        Vector2[] starGuard =
        [
            V(0, guardY + 0.12f), V(0.036f, guardY + 0.036f), V(Quillons, guardY),
            V(0.036f, guardY - 0.036f), V(0, guardY - 0.045f), V(-0.036f, guardY - 0.036f),
            V(-Quillons, guardY), V(-0.036f, guardY + 0.036f),
        ];
        u.Rigid(Hand, Slab(Guard, 0.036f, 0.008f, starGuard), grip);
        u.Rigid(Hand, Ball(Edge, 0.024f, 0.024f, 0.026f, 10, 6), At(0, guardY + 0.004f, 0) * grip);
        AttachBlade(u, grip, guardY + 0.015f);
    }

    private void AttachBlade(UnitBuild u, Matrix4x4 grip, float root)
    {
        float tip = root + Length, shoulder = root + (Length * 0.84f), narrow = Width * 0.8f;
        Vector2[] blade = [V(-Width, root), V(Width, root), V(narrow, shoulder), V(0, tip), V(-narrow, shoulder)];
        u.Rigid(Hand, Shape.BladeSlab(Blade, blade, 0.016f), grip);
        if (BlazingEdge)
        {
            float ew = Width + 0.024f, en = narrow + 0.02f;
            Vector2[] edge = [V(-ew, root + 0.02f), V(ew, root + 0.02f), V(en, shoulder), V(0, tip + 0.03f), V(-en,
                shoulder)];
            u.Rigid(Hand, Shape.BladeSlab(Edge, edge, 0.012f), grip);
        }
        for (int k = 0; k < StarsCount; k++)
        {
            float y = root + 0.22f + (k * 0.24f);
            float r = Width * 0.82f;
            u.Rigid(Hand, Stars.FourPoint(Edge, r, 0.028f, 0.34f), At(0, y, 0) * grip);
        }
    }
}
