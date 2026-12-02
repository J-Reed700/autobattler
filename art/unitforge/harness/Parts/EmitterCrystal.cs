using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A faceted emitter crystal standing point-up on a bone: an n-sided bipyramid, short below its girdle and long above,
/// for pylon heads, relay masts, finials and staff tips. With <see cref="Ridge"/> the edge facing the viewer is inlaid
/// with a line of light from the girdle to the point, so a solid spire carries its glow as one clean stroke; with
/// <see cref="Socket"/> its lower point sits in a metal socket, so it stands on whatever is under it rather than floating.
/// </summary>
public sealed record EmitterCrystal : IPart
{
    public string Bone { get; init; } = "crown";

    public int Sides { get; init; } = 6;

    /// <summary>Which way one facet looks across the ground (degrees from +X toward +Z).</summary>
    public float Facing { get; init; } = Faceted.Viewer;

    /// <summary>The height of its lower point.</summary>
    public required float From { get; init; }

    public required float Height { get; init; }

    /// <summary>The circumradius at its girdle.</summary>
    public required float Radius { get; init; }

    /// <summary>Where the girdle sits, as a fraction of the height.</summary>
    public float Girdle { get; init; } = 0.3f;

    public MaterialSlot Slot { get; init; } = MaterialSlot.Energy;

    /// <summary>The inlay along the edge facing the viewer, from the girdle up to the point, or none.</summary>
    public MaterialSlot? Ridge { get; init; }

    /// <summary>The socket round its lower point, up to the girdle, or none.</summary>
    public MaterialSlot? Socket { get; init; }

    public void Attach(UnitBuild u)
    {
        float girdle = From + (Height * Girdle);
        u.Rigid(Bone, Faceted.Solid(Slot, Sides, Facing, V(0, From), V(Radius, girdle), V(0, From + Height)), Id);
        if (Socket is MaterialSlot socket)
        {
            float lip = (girdle - From) * 0.3f;
            u.Rigid(Bone, Faceted.Solid(socket, Sides, Facing, V(0, From), V(Radius * 1.3f, From), V(Radius * 1.15f, girdle - lip), V(Radius * 1.05f, girdle), V(0, girdle)), Id);
        }
        if (Ridge is not MaterialSlot ridge) return;
        Vector3 view = Faceted.Normal(1, Faceted.Viewer, 0), front = Enumerable.Range(0, Sides).Select(k => Corner(k, girdle)).MaxBy(c => Vector3.Dot(c, view));
        u.Rigid(Bone, Tube(ridge, [front, new Vector3(0, From + Height, 0)], [Radius * 0.14f, Radius * 0.09f], 4), Id);
    }

    /// <summary>Corner <paramref name="k"/> of the girdle, halfway between two facets.</summary>
    private Vector3 Corner(int k, float y)
    {
        float a = (Facing + (180f / Sides) + (360f * k / Sides)) * MathF.PI / 180f;
        return new Vector3(MathF.Cos(a) * Radius, y, MathF.Sin(a) * Radius);
    }
}
