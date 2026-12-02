using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tight stack of spore chimneys bursting from a mound of flesh on the left shoulder, out past the helm and leaning
/// away from it, rising like organ pipes of falling heights with gaps between them so they never fan like fingers:
/// each a bone stalk swelling from its root, rising upright and curving a little outward, waisted and flaring again
/// under a skirt of gills into a ring-lipped mouth that vents upward with a glowing core, tipped just enough toward the
/// viewer to show its rim. The stalks stand square in the unit's stance, so they rise upright however the torso is
/// bent and keep their size however thick it is, and the mound sits square over their roots and buries them.
/// <see cref="Girth"/> swells the roots and the mound without adding any; <see cref="Both"/> mirrors the cluster onto
/// the right shoulder.
/// </summary>
public sealed record SporeChimneys : IPart
{
    /// <summary>Toward the viewer, in the stance: the way the mouths tip a little.</summary>
    private static readonly Vector3 Viewer = Vector3.Normalize(new Vector3(0.433f, 0.25f, 0.866f));

    /// <summary>
    /// Where the cluster sits on the upper back, in bind space: the middle of the mound the stalks rise from.
    /// </summary>
    private static readonly Vector3 Seat = new(0.285f, 1.48f, 0f);

    /// <summary>
    /// Each chimney: its root's offset from <see cref="Seat"/> and the way it leans, both in the stance (x to the
    /// unit's left, y up, z forward), its length and its thickness against its length. The roots sit inside the mound
    /// however the torso is bent.
    /// </summary>
    private static (Vector3 Root, Vector3 Lean, float Length, float Girth)[] Stalks =>
    [
        (new(-0.075f, 0.01f, -0.1f), new(0.42f, 1f, -0.12f), 0.55f, 0.85f),
        (new(0.045f, 0f, -0.02f), new(0.28f, 1f, 0.1f), 0.4f, 0.9f),
        (new(0.065f, -0.01f, 0.06f), new(0.25f, 1f, 0.15f), 0.21f, 0.9f),
        (new(-0.035f, -0.01f, 0.05f), new(0.05f, 1f, 0.3f), 0.125f, 0.9f),
    ];

    /// <summary>
    /// The half-size of the flesh the stalks burst from, in the stance: wide enough to bury every root.
    /// </summary>
    private static readonly Vector3 Mound = new(0.15f, 0.075f, 0.14f);

    /// <summary>The stalk's radius from root to mouth, against its waist.</summary>
    private static float[] Taper => [1.7f, 1.2f, 0.95f, 0.85f, 0.9f, 1.15f];

    public MaterialSlot Stalk { get; init; } = MaterialSlot.Bone;

    /// <summary>The gills under each mouth and the ring of its lip.</summary>
    public MaterialSlot Gills { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Vent { get; init; } = MaterialSlot.Energy;

    public string Bone { get; init; } = "spine.003";

    /// <summary>The mound of flesh round the roots, when set.</summary>
    public MaterialSlot? Flesh { get; init; }

    /// <summary>Swells the roots, the lower stalks and the mound: above 1 for an elite.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Scales the chimneys' height and thickness as a cluster.</summary>
    public float Scale { get; init; } = 1f;

    /// <summary>
    /// Bursts a mirrored cluster from the right shoulder too, so the two stacks frame the helm like a crown.
    /// </summary>
    public bool Both { get; init; }

    public void Attach(UnitBuild u)
    {
        Cluster(u, Vector3.One);
        if (Both) Cluster(u, new Vector3(-1f, 1f, 1f));
    }

    /// <summary>
    /// One cluster and its mound, with every offset and lean multiplied by <paramref name="side"/>: (-1, 1, 1)
    /// mirrors it onto the right shoulder.
    /// </summary>
    private void Cluster(UnitBuild u, Vector3 side)
    {
        Matrix4x4 seat = LimbFrame.Square(u, Bone, Seat * side, Vector3.UnitZ, Vector3.UnitY);
        foreach (var (root, lean, length, girth) in Stalks)
        {
            Chimney(u, At(root * side) * seat, Vector3.Normalize(lean * side), length * Scale, girth);
        }
        if (Flesh is { } flesh)
        {
            u.Rigid(Bone, Ball(flesh, Mound.X * Girth, Mound.Y * Girth, Mound.Z * Girth, 12, 6),
                At(0, Mound.Y * 0.3f, 0) * seat);
        }
    }

    /// <summary>
    /// One chimney: a swollen root, a smooth stalk rising upright from it and curving over along its lean, and the
    /// mouth at its tip.
    /// </summary>
    private void Chimney(UnitBuild u, Matrix4x4 stance, Vector3 lean, float length, float girth)
    {
        float r = (0.031f + (0.048f * length)) * girth;
        Vector3 bend = length * 0.5f * Vector3.UnitY, tip = length * lean;
        Vector3[] path = Enumerable.Range(0, Taper.Length)
            .Select(k => Curve(bend, tip, k / (Taper.Length - 1f))).ToArray();
        u.Rigid(Bone, Ball(Stalk, r * 1.4f * Girth, r * 1.1f, r * 1.4f * Girth, 10, 6), stance);
        float[] radii = [.. Taper.Select((t, k) =>
            t * r * (1f + ((Girth - 1f) * (1f - (k / (Taper.Length - 1f))))))];
        u.Rigid(Bone, Tube(Stalk, path, radii, 9), stance);
        Vector3 aim = Vector3.Normalize(Vector3.Normalize(tip - bend) + (0.35f * Viewer));
        Matrix4x4 mouth = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, aim)) * At(tip) * stance;
        u.Rigid(Bone, Shell(Gills, [V(r * 0.8f, -0.05f), V(r * 1.4f, -0.018f), V(r * 2.1f, 0.002f)],
            0.012f, 360f, null, 90f, 14), mouth);
        u.Rigid(Bone, Shell(Gills, [V(r * 2.1f, 0f), V(r * 1.8f, 0.026f)], 0.024f, 360f, null, 90f, 14), mouth);
        u.Rigid(Bone, Dome(Vent, r * 1.4f, r * 0.5f, seg: 12), At(0, 0.008f, 0) * mouth);
    }

    /// <summary>
    /// A point along a stalk: a quadratic curve from the root through <paramref name="bend"/> to <paramref
    /// name="tip"/>.
    /// </summary>
    private static Vector3 Curve(Vector3 bend, Vector3 tip, float t) => (2 * (1 - t) * t * bend) + (t * t * tip);
}
