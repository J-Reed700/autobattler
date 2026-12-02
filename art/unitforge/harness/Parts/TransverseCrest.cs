using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A transverse brush crest standing across a helm from ear to ear: a half-round fan of bristles radiating from the
/// helm's crown, its edge cut into tufts, set in a gilded holder that runs over the crown. Made for a
/// <see cref="GaleaHelm"/>; it sits on any helm by <see cref="Seat"/> and <see cref="Centre"/>.
/// </summary>
public sealed record TransverseCrest : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>The middle of the helm's crown curve the fan radiates from, in the seat's bind space.</summary>
    public Vector3 Centre { get; init; } = new(0, 1.75f, -0.01f);

    /// <summary>Where the bristles start, just over the helm.</summary>
    public float Inner { get; init; } = 0.1f;

    /// <summary>How far the tufts reach from <see cref="Centre"/> either side: half the crest's width.</summary>
    public float Reach { get; init; } = 0.22f;

    /// <summary>How far the tufts reach up from <see cref="Centre"/>, when not <see cref="Reach"/>: lower makes a flatter fan.</summary>
    public float? Rise { get; init; }

    /// <summary>The fan's thickness front to back.</summary>
    public float Depth { get; init; } = 0.06f;

    /// <summary>Degrees the fan's ends hang below level, either side.</summary>
    public float Droop { get; init; } = 8f;

    public int Tufts { get; init; } = 11;

    public MaterialSlot Brush { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Ridge { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        float from = -Droop * MathF.PI / 180f, span = MathF.PI - (2f * from);
        var fan = new List<Vector2>();
        for (int k = 0; k <= 16; k++) fan.Add(Polar(Inner, from + (span * k / 16f)));
        float rise = (Rise ?? Reach) / Reach;
        for (int k = 2 * Tufts; k >= 0; k--)
        {
            Vector2 tuft = Polar(k % 2 == 0 ? Reach : Reach * 0.88f, from + (span * k / (2f * Tufts)));
            fan.Add(tuft with { Y = tuft.Y * rise });
        }
        Seat.Rigid(u, Slab(Brush, Depth, 0.01f, [.. fan]), At(Centre));
        var holder = new List<Vector2>();
        for (int k = 0; k <= 16; k++) holder.Add(Polar(Inner - 0.012f, from + (span * k / 16f)));
        for (int k = 16; k >= 0; k--) holder.Add(Polar(Inner + 0.026f, from + (span * k / 16f)));
        Seat.Rigid(u, Slab(Ridge, Depth + 0.016f, 0.006f, [.. holder]), At(Centre));
    }

    private static Vector2 Polar(float r, float a) => V(r * MathF.Cos(a), r * MathF.Sin(a));
}
