using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of Tesla coil horns splayed out from a body's top, left and right as the viewer sees them, with a frozen
/// lightning arc jumping between the steel knobs on their tips: the bolt is a solid bar of light with bold kinks,
/// fattest mid-stroke and thinning where it leaves a knob, never loose sparks. With <see cref="Via"/> the arc leaps
/// through a lightning rod's tip on its way across, so rod and bolt read as one shape.
/// </summary>
public sealed record TeslaHorns : IPart
{
    private const string Bone = "top";

    /// <summary>The horns' roots: their distance out from the body's axis, and their height.</summary>
    public required Vector2 Root { get; init; }

    public required float Length { get; init; }

    /// <summary>How far each horn leans out from upright, in degrees.</summary>
    public float Splay { get; init; } = 20f;

    /// <summary>Which way the pair spreads across the ground: square across the viewer's line of sight.</summary>
    private static float Across => Faceted.Viewer + 90f;

    /// <summary>The bolt's radius, mid-stroke.</summary>
    public float Bolt { get; init; } = 0.02f;

    /// <summary>A point the arc leaps through between the tips, in bind space, or none.</summary>
    public Vector3? Via { get; init; }

    /// <summary>Peak height of each arc stroke as a share of the span between endpoints.</summary>
    public float ArcRise { get; init; } = 0.28f;

    public MaterialSlot Spark { get; init; } = MaterialSlot.Energy;

    /// <summary>The knobs on the horns' tips.</summary>
    public MaterialSlot Knob { get; init; } = MaterialSlot.Plate;

    public void Attach(UnitBuild u)
    {
        float a = Across * MathF.PI / 180f, lean = Splay * MathF.PI / 180f;
        Vector3 side = new(MathF.Cos(a), 0, MathF.Sin(a));
        CoilRod Horn(float s) => new()
        {
            Root = (side * (Root.X * s)) + new Vector3(0, Root.Y, 0), Length = Length, Cap = Knob,
            Axis = (Vector3.UnitY * MathF.Cos(lean)) + (side * (s * MathF.Sin(lean))),
        };
        CoilRod left = Horn(1f), right = Horn(-1f);
        u.With(left, right);
        float[] stroke = [Bolt * 0.5f, Bolt * 1.2f, Bolt * 1.2f, Bolt * 0.5f];
        if (Via is Vector3 via)
        {
            u.Rigid(Bone, Tube(Spark, Jag(left.End, via, ArcRise), stroke, 6), Id);
            u.Rigid(Bone, Tube(Spark, Jag(via, right.End, ArcRise), stroke, 6), Id);
        }
        else
        {
            u.Rigid(Bone, Tube(Spark, Jag(left.End, right.End, ArcRise), stroke, 6), Id);
        }
    }

    /// <summary>
    /// A lightning stroke from one point to another in three bold strokes: a steep climb to a peak, a long cut down
    /// below the line between the ends, and a climb to the far end. Lopsided on purpose; an even zigzag reads as a
    /// letter, and small kinks vanish at board size into a bar.
    /// </summary>
    private static Vector3[] Jag(Vector3 from, Vector3 to, float rise)
    {
        float span = Vector3.Distance(from, to);
        (float T, float Rise)[] points = [(0f, 0f), (0.34f, rise), (0.66f, -0.08f), (1f, 0f)];
        return [.. points.Select(p => Vector3.Lerp(from, to, p.T) + new Vector3(0, span * p.Rise, 0))];
    }
}
