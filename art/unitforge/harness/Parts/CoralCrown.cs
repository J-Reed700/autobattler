using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A branching coral crown or cluster of coral horn spurs seated on the head in <see cref="ViewerFrame"/> so left and
/// right tines read level and balanced on screen. Spurs root cleanly into the top-back rim of the brow band so no
/// intersection streaks bleed onto the forehead, and outer spurs stay compact enough to clear held staves.
/// </summary>
public sealed record CoralCrown : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Coral { get; init; } = MaterialSlot.Bone;

    /// <summary>Material of the brow circlet uniting the coral roots (defaults to <see cref="Coral"/>).</summary>
    public MaterialSlot? Band { get; init; }

    public MaterialSlot? Tip { get; init; }

    /// <summary>Height of the tallest central spire above the brow, in metres.</summary>
    public float Height { get; init; } = 0.14f;

    /// <summary>Base radius of the main branches.</summary>
    public float Thickness { get; init; } = 0.02f;

    /// <summary>Whether main trunks fork outward into staghorn coral branches.</summary>
    public bool Branched { get; init; }

    /// <summary>Height in the head's bind space where the crown roots.</summary>
    public float BrowY { get; init; } = 1.77f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, Vector3.Transform(new Vector3(0, BrowY, 0.01f), Seat.Move));
        u.Rigid(Seat.Bone, Shell(Band ?? Coral, [V(0.090f, -0.022f), V(0.088f, 0.016f)], 0.015f, 220f, new(1f, 1.08f),
            90f, 16), At(0, 0, 0.002f) * frame);
        Spur(u, frame, new(0, 0.006f, -0.012f), new(0f, Height * 0.52f, 0f), new(0f, Height, 0.005f), Thickness);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 r1 = new(side * 0.044f, 0.004f, -0.014f);
            Vector3 m1 = new(side * 0.098f, Height * 0.50f, -0.005f);
            Vector3 t1 = new(side * 0.128f, Height * 0.94f, 0.005f);
            Spur(u, frame, r1, m1, t1, Thickness * 0.94f);
            Vector3 r2 = new(side * 0.074f, -0.002f, -0.02f);
            Vector3 m2 = new(side * 0.145f, Height * 0.24f, -0.012f);
            Vector3 t2 = new(side * 0.215f, Height * 0.50f, -0.002f);
            Spur(u, frame, r2, m2, t2, Thickness * 0.84f);
            if (!Branched) continue;
            Spur(u, frame, m1, Vector3.Lerp(m1, t1, 0.35f) + new Vector3(side * 0.062f, Height * 0.06f, 0f),
                new(side * 0.22f, Height * 0.76f, 0.005f), Thickness * 0.72f);
        }
    }

    /// <summary>One curved coral spur with an optional glowing tip bulb.</summary>
    private void Spur(UnitBuild u, Matrix4x4 frame, Vector3 p0, Vector3 p1, Vector3 p2, float r)
    {
        Vector3[] path = new Curve(p0, Vector3.Lerp(p0, p1, 0.6f), p1, p2).Path(6);
        float tipR = r * 0.58f;
        float[] radii = [.. Enumerable.Range(0, path.Length).Select(k => float.Lerp(r, tipR, k / (path.Length - 1f)))];
        u.Rigid(Seat.Bone, Tube(Coral, path, radii, 7), frame);
        if (Tip is { } tip) u.Rigid(Seat.Bone, Ball(tip, MathF.Max(0.021f, tipR * 1.45f), 8), At(p2) * frame);
    }
}
