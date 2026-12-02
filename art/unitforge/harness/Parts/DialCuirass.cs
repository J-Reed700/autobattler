using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A breastplate on the standard rig whose front is a clock face: a curved plate over the chest and belly with a gilt
/// edge round the hem, and on the chest a raised dark dial in a gilt ring with two glowing needle hands on a raised
/// gilt hub, set at three o'clock so they make one lopsided L: a symmetric pair of hands reads as a second pair of eyes
/// at board size, and hour studs as speckle. <see cref="Collar"/> raises a plain gorget round the neck for the helm to
/// sink into, in its own metal: a dark one keeps a helm of the plate's colour from running into the chest. Neither
/// edges the neck in gilt: a gilt rim right under a helm closes the face into a jaw with a dark mouth between, and
/// shows past a sunk helm only as gold specks at the shoulders. Gilt cogs round the dial make it a sun or an eye as
/// wide as the helm. Bends with the spine.
/// </summary>
public sealed record DialCuirass : IPart
{
    private static string[] Torso => ["spine.003", "spine.002", "spine.001"];

    private static readonly Vector2 Plan = new(1f, 0.78f);

    /// <summary>The plate's fall as (radius, height), hem to neck.</summary>
    private static Vector2[] Fall => [V(0.188f, 0.98f), V(0.196f, 1.08f), V(0.212f, 1.2f), V(0.222f, 1.32f), V(0.205f,
        1.42f), V(0.16f, 1.47f)];

    /// <summary>The dial's centre on the chest, in bind space.</summary>
    private static readonly Vector3 Dial = new(0, 1.25f, 0.166f);

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The dial's face: dark by default, so the glowing hands stand out on it.</summary>
    public MaterialSlot Face { get; init; } = MaterialSlot.Cloth;

    /// <summary>The ring, the hour studs and the edges.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Hands { get; init; } = MaterialSlot.Energy;

    public float Radius { get; init; } = 0.125f;

    /// <summary>
    /// The width of each hand: two pixels on the board, and slim enough up close that the pair reads as hands, not a
    /// blob.
    /// </summary>
    public float HandWidth { get; init; } = 0.034f;

    public MaterialSlot? Collar { get; init; }

    public void Attach(UnitBuild u)
    {
        const float T = 0.02f, Sweep = 170f;
        u.Soft(Shell(Plate, Fall, T, Sweep, Plan, 90f, 16), Id, Torso);
        u.Soft(Shell(Trim, [V(Fall[0].X + 0.005f, 0.975f), V(Fall[0].X + 0.006f, 1.0f)], T + 0.006f, Sweep + 4f, Plan,
            90f, 16), Id, Torso);
        if (Collar is { } collar) u.Soft(Shell(collar, [V(0.17f, 1.45f), V(0.15f, 1.54f)], 0.02f, 360f, Plan, 90f, 16),
            Id, Torso);
        Clock(u);
    }

    /// <summary>
    /// The raised dial: the disc in its ring, and the two hands at three o'clock on a gilt hub standing proud of them.
    /// </summary>
    private void Clock(UnitBuild u)
    {
        Vector2[] round = Enumerable.Range(0, 24).Select(k => k * MathF.Tau / 24f).Select(a => V(Radius * MathF.Cos(a),
            Radius * MathF.Sin(a))).ToArray();
        u.Soft(Slab(Face, 0.02f, 0.004f, round).Moved(At(Dial)), Id, Torso);
        u.Soft(Tube(Trim, [.. round.Select(p => Dial + new Vector3(p.X, p.Y, 0.008f)), Dial + new Vector3(round[0].X,
            round[0].Y, 0.008f)], 0.013f, 6), Id, Torso);
        foreach (var (degrees, length) in new[] { (90f, 0.6f), (0f, 0.88f) })
        {
            Matrix4x4 hand = Matrix4x4.CreateRotationZ(-degrees * MathF.PI / 180f) * At(Dial + new Vector3(0, 0,
                0.016f));
            u.Soft(Clockwork.Needle(Hands, Radius * length, HandWidth, 0.012f).Moved(hand), Id, Torso);
        }
        u.Soft(Cyl(Trim, HandWidth * 0.8f, 0.03f, 12).Moved(Rot(90) * At(Dial + new Vector3(0, 0, 0.02f))), Id, Torso);
    }
}
