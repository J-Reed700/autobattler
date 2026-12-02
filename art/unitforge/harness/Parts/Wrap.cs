using System.Numerics;

/// <summary>
/// Bends a flat badge onto a curved face. The badge lies in the X/Y plane facing +Z; it is rolled round a cylinder on the
/// Y axis so its middle stays put and its sides follow the curve back, keeping their depth off the surface. A star or
/// crest laid on a curved shield, a helm or a barrel then hugs it instead of floating off at the ends. Only the corners
/// move, so long flat spans stay flat: fine for badges much narrower than the curve.
/// </summary>
public static class Wrap
{
    /// <summary>A copy of <paramref name="flat"/> rolled round a cylinder of <paramref name="radius"/>, its axis at -Z.</summary>
    public static Shape Around(Shape flat, float radius)
    {
        var bent = new Shape(flat.Slot);
        for (int i = 0; i < flat.P.Count; i += 3)
        {
            bent.Tri(Bend(flat.P[i], radius), Bend(flat.P[i + 1], radius), Bend(flat.P[i + 2], radius),
                Turn(flat.N[i], flat.P[i].X / radius), Turn(flat.N[i + 1], flat.P[i + 1].X / radius), Turn(flat.N[i + 2], flat.P[i + 2].X / radius));
        }
        return bent;
    }

    private static Vector3 Bend(Vector3 p, float radius)
    {
        float a = p.X / radius, r = radius + p.Z;
        return new Vector3(r * MathF.Sin(a), p.Y, (r * MathF.Cos(a)) - radius);
    }

    private static Vector3 Turn(Vector3 n, float a) => new((n.X * MathF.Cos(a)) + (n.Z * MathF.Sin(a)), n.Y, (n.Z * MathF.Cos(a)) - (n.X * MathF.Sin(a)));
}
