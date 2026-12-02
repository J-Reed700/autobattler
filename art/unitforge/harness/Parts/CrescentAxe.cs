using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A crescent-moon battle axe held in <see cref="Hand"/> along <see cref="Aim"/> in the unit's stance: a slim dark haft
/// gripped inside the fist, capped with a gilded pommel and socket rings, carrying an ivory crescent axe blade (or a
/// double-bitted pair of opposing crescents when <see cref="Double"/> is set), optionally lit along its cutting arcs.
/// </summary>
public sealed record CrescentAxe : IPart
{
    private const int ArcSteps = 8;

    public string Hand { get; init; } = "hand.L";

    /// <summary>Direction the haft points from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.25f, 1f, 0.2f);

    /// <summary>Optional stance direction the blade's flat turns to face.</summary>
    public Vector3? Facing { get; init; }

    /// <summary>Length of the haft above the fist's centre.</summary>
    public float Haft { get; init; } = 0.64f;

    /// <summary>Vertical span of the crescent blade.</summary>
    public float Span { get; init; } = 0.34f;

    /// <summary>Reach of the crescent blade out from the haft.</summary>
    public float Reach { get; init; } = 0.2f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>Whether a matching second crescent blade mirrors the first on the back of the haft.</summary>
    public bool Double { get; init; }

    /// <summary>Optional glowing edge along the crescent cutting arcs.</summary>
    public MaterialSlot? Edge { get; init; }

    /// <summary>Optional top spear spike rising past the socket.</summary>
    public bool SpikeTop { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim);
        if (Facing is { } facing) fist = StanceSpace.TurnedToward(u, Hand, fist, facing);
        float[] along = [-0.14f, -0.055f, -0.045f, 0.045f, 0.055f, Haft];
        u.Rigid(Hand, Tube(Shaft, [.. along.Select(y => new Vector3(0f, y, 0f))], [0.02f, 0.02f, 0.016f, 0.016f, 0.021f,
            0.022f], 8), fist);
        u.Rigid(Hand, Ball(Fittings, 0.026f, 8), At(0f, -0.155f, 0f) * fist);
        float headY = Haft - (Span * 0.38f);
        u.Rigid(Hand, Cyl(Fittings, 0.028f, 0.04f, 10), At(0f, headY - 0.1f, 0f) * fist);
        u.Rigid(Hand, Cyl(Fittings, 0.028f, 0.04f, 10), At(0f, headY + 0.1f, 0f) * fist);
        AttachBlade(u, fist, headY, 1f);
        if (Double) AttachBlade(u, fist, headY, -1f);
        else u.Rigid(Hand, Slab(Blade, 0.02f, 0.005f, V(-0.015f, headY - 0.03f), V(-0.1f, headY), V(-0.015f,
            headY + 0.03f)), fist);
        if (SpikeTop) u.Rigid(Hand, Spike(Fittings, 0.024f, 0.12f, 6), At(0f, Haft, 0f) * fist);
    }

    private void AttachBlade(UnitBuild u, Matrix4x4 fist, float headY, float side)
    {
        Vector2[] outline = BladeOutline(headY, side);
        if (side < 0f) Array.Reverse(outline);
        u.Rigid(Hand, Slab(Blade, 0.022f, 0.007f, outline), fist);
        if (Edge is { } glow)
        {
            Vector3[] arc = [.. Enumerable.Range(0, ArcSteps + 1).Select(k =>
            {
                float t = (k / (float)ArcSteps) * 2f - 1f;
                float y = headY + (t * Span * 0.5f);
                float x = side * (Reach * (1f - (0.32f * t * t)));
                return new Vector3(x, y, 0f);
            })];
            u.Rigid(Hand, Tube(glow, arc, 0.014f, 6, 0.5f, Vector3.UnitZ), fist);
        }
    }

    private Vector2[] BladeOutline(float headY, float side)
    {
        var pts = new List<Vector2>(ArcSteps + 4) { V(side * 0.015f, headY - 0.06f) };
        for (int k = 0; k <= ArcSteps; k++)
        {
            float t = (k / (float)ArcSteps) * 2f - 1f;
            pts.Add(V(side * (Reach * (1f - (0.32f * t * t))), headY + (t * Span * 0.5f)));
        }
        pts.Add(V(side * 0.015f, headY + 0.06f));
        return [.. pts];
    }
}
