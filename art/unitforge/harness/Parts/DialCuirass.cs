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

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The dial's face: dark by default, so the glowing hands stand out on it.</summary>
    public MaterialSlot Face { get; init; } = MaterialSlot.Cloth;

    /// <summary>The ring, the hour studs and the edges.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Hands { get; init; } = MaterialSlot.Energy;

    public float Radius { get; init; } = 0.118f;

    /// <summary>
    /// The width of each hand: wide enough (~1 full pixel) that both vertical and horizontal hands always hit pixel centers reliably without blooming into a blob.
    /// </summary>
    public float HandWidth { get; init; } = 0.022f;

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
    /// The precision circular dial anchored in <see cref="ViewerFrame"/> on <c>spine.003</c> at the chest centerline
    /// pushed forward along the sightline so torso rotation never shifts it off-center.
    /// </summary>
    private void Clock(UnitBuild u)
    {
        Matrix4x4 place = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.24f, 0f), behind: -0.222f);
        u.Rigid("spine.003", Cyl(Trim, Radius + 0.024f, 0.018f, 32, bevel: 0.002f).Moved(Rot(90)),
            At(0, 0, -0.002f) * place);
        Vector2[] faceDisc = Enumerable.Range(0, 32).Select(k => k * MathF.Tau / 32f)
            .Select(a => V(Radius * MathF.Cos(a), Radius * MathF.Sin(a))).ToArray();
        u.Rigid("spine.003", Shape.Inlay(Face, faceDisc, 0.004f), At(0, 0, 0.011f) * place);
        float hw = HandWidth * 0.5f, tw = HandWidth * 0.42f;
        foreach (var (degrees, len) in new[] { (0f, Radius * 0.72f), (90f, Radius * 0.54f) })
        {
            Matrix4x4 hand = Matrix4x4.CreateRotationZ(-degrees * MathF.PI / 180f) * At(0, 0, 0.015f) * place;
            u.Rigid("spine.003", Shape.Inlay(Hands, [V(-hw, 0f), V(hw, 0f), V(tw, len), V(-tw, len)], 0.004f), hand);
        }
        u.Rigid("spine.003", Cyl(Trim, 0.020f, 0.008f, 12, bevel: 0.002f).Moved(Rot(90)), At(0, 0, 0.018f) * place);
    }
}
