using System.Numerics;

/// <summary>
/// The legs of a radial walker round its body: which way each one reaches across the ground (degrees from +X toward
/// +Z), and each joint as (distance out from the body's axis, height above the ground). The angles need not be even:
/// splaying the front legs wide and tucking the back legs in keeps each pair from stacking on screen.
/// </summary>
public sealed record LegPlan(float[] Angles, Vector2 Hip, Vector2 Knee, Vector2 Ankle, Vector2 Toe)
{
    public int Count => Angles.Length;

    /// <summary>The joints of leg <paramref name="leg"/> (1 up) in bind space: hip, knee, ankle and toe.</summary>
    public Vector3[] Joints(int leg)
    {
        float a = Angles[leg - 1] * MathF.PI / 180f;
        Vector3 spoke = new(MathF.Cos(a), 0, MathF.Sin(a));
        return [.. new[] { Hip, Knee, Ankle, Toe }.Select(j => (spoke * j.X) + new Vector3(0, j.Y, 0))];
    }
}
