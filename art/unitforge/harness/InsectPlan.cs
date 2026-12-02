using System.Numerics;

/// <summary>
/// The layout of a six-legged crawler facing +Z (an insect, louse or beetle): the height of its body line, where along
/// it (z, front positive) its segments meet, where each pair of legs joins and how the legs reach, and where its
/// antennae root. <see cref="InsectRig"/> builds the skeleton from it.
/// </summary>
public sealed record InsectPlan
{
    /// <summary>The height of the body's centre line above the ground.</summary>
    public required float Height { get; init; }

    /// <summary>Where the abdomen ends, behind.</summary>
    public required float Tail { get; init; }

    /// <summary>Where the abdomen meets the body.</summary>
    public required float Waist { get; init; }

    /// <summary>Where the body meets the chest, which carries the front legs, the neck and the head.</summary>
    public required float Chest { get; init; }

    /// <summary>Where the chest meets the head.</summary>
    public required float Neck { get; init; }

    /// <summary>Where the head ends, in front.</summary>
    public required float Snout { get; init; }

    /// <summary>How far each hip sits out from the centre line.</summary>
    public required float Span { get; init; }

    /// <summary>The three leg pairs, front to back: where the hips join (z), and how far the legs swing forward of straight out, in degrees.</summary>
    public required (float Z, float Sweep)[] Pairs { get; init; }

    /// <summary>Every leg's knee, as (distance out from its hip across the ground, height above the ground).</summary>
    public required Vector2 Knee { get; init; }

    /// <summary>Every leg's ankle, as (distance out from its hip across the ground, height above the ground).</summary>
    public required Vector2 Ankle { get; init; }

    /// <summary>Every leg's toe tip, as (distance out from its hip across the ground, height above the ground).</summary>
    public required Vector2 Toe { get; init; }

    /// <summary>The left antenna's root on the brow; the right one mirrors it.</summary>
    public required Vector3 Brow { get; init; }

    /// <summary>The point the left antenna's bone reaches toward from the brow; the right one mirrors it.</summary>
    public required Vector3 Feeler { get; init; }

    /// <summary>The joints of leg <paramref name="leg"/> in bind space (1 up: pairs front to back, odd legs on the left, +X): hip, knee, ankle, toe.</summary>
    public Vector3[] Joints(int leg)
    {
        float side = leg % 2 == 1 ? 1f : -1f;
        (float z, float sweep) = Pairs[(leg - 1) / 2];
        float a = sweep * MathF.PI / 180f;
        Vector3 hip = new(side * Span, Height, z), foot = hip with { Y = 0 }, reach = new(side * MathF.Cos(a), 0, MathF.Sin(a));
        Vector3 Out(Vector2 j) => foot + (reach * j.X) + new Vector3(0, j.Y, 0);
        return [hip, Out(Knee), Out(Ankle), Out(Toe)];
    }
}
