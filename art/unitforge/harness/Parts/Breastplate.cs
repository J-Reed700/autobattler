using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A knight's breastplate closed round the whole torso, swelling over the chest and drawn in at the waist, edged at the
/// waist and the collar, with a gorget rising round the neck. It bends with the standard rig's spine. Options add a
/// keel ridge down the middle and a plackart (a second plate over the belly) for an elite. It carries no inlays or
/// cracks: thin lines across a chest read as clutter at board size.
/// </summary>
public sealed record Breastplate : IPart
{
    private static string[] Torso => ["spine.001", "spine.002", "spine.003"];

    /// <summary>The plate's fall as (radius, height), waist to collar.</summary>
    private static Vector2[] Fall => [V(0.17f, 1.0f), V(0.18f, 1.1f), V(0.19f, 1.2f), V(0.2f, 1.3f), V(0.205f, 1.38f),
        V(0.198f, 1.44f), V(0.172f, 1.49f), V(0.125f, 1.525f)];

    private static readonly Vector2 Plan = new(1f, 0.9f);

    /// <summary>How far the plate's axis sits behind the spine.</summary>
    private const float Back = -0.015f;

    /// <summary>
    /// How far an edge stands off the surface under it, so it draws as one unbroken line instead of fighting it for
    /// pixels.
    /// </summary>
    private const float Proud = 0.005f;

    /// <summary>How far the plackart stands off the plate, so it reads as a second layer.</summary>
    private const float Layer = 0.016f;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The waist and collar edges and the gorget's rim.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>A ridge down the middle of the chest, when set.</summary>
    public MaterialSlot? Keel { get; init; } = MaterialSlot.Trim;

    /// <summary>A plackart over the belly, when set: the elite's added layer.</summary>
    public MaterialSlot? Plackart { get; init; }

    /// <summary>Whether the plackart's upper edge carries a trim band.</summary>
    public bool PlackartTrim { get; init; } = true;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 axis = At(0, 0, Back);
        u.Soft(Shell(Plate, Fall, 0.016f, 360f, Plan, 90f, 22), axis, Torso);
        u.Soft(Shell(Trim, [V(0.161f, 0.99f), V(0.164f, 1.02f)], 0.012f, 360f, Plan, 90f, 22), axis, Torso);
        u.Soft(Shell(Trim, [Over(1.485f, Proud), Over(1.522f, Proud)], 0.012f, 360f, Plan, 90f, 22), axis, Torso);
        u.Soft(Shell(Plate, [V(0.118f, 1.5f), V(0.1f, 1.545f), V(0.094f, 1.57f)], 0.012f, 360f, new(1f, 0.92f), 90f,
            18), At(0, 0, 0.0f), "spine.003", "neck");
        if (Keel is { } keel) u.Soft(Tube(keel, [Front(1.02f, 0.004f), Front(1.2f, 0.004f), Front(1.32f, 0.004f),
            Front(1.44f, 0.004f), Front(1.49f, 0.002f)], 0.011f, 6, 0.55f, Vector3.UnitZ), Id, Torso);
        if (Plackart is { } plackart)
        {
            u.Soft(Shell(plackart, [Over(1.0f, Layer), Over(1.1f, Layer), Over(1.2f, Layer), Over(1.235f, Layer)],
                0.02f, 200f, Plan, 90f, 18), axis, Torso);
            if (PlackartTrim) u.Soft(Shell(Trim, [Over(1.215f, Layer + Proud), Over(1.245f, Layer + Proud)], 0.012f,
                200f, Plan, 90f, 18), axis, Torso);
        }
    }

    /// <summary>
    /// A profile point at height <paramref name="y"/>, standing <paramref name="off"/> out from the plate's surface.
    /// </summary>
    private static Vector2 Over(float y, float off) => V(Radius(y) + off, y);

    /// <summary>
    /// The front of the plate at height <paramref name="y"/>, standing <paramref name="proud"/> off it.
    /// </summary>
    private static Vector3 Front(float y, float proud) => new(0, y, Back + (Radius(y) * Plan.Y) + proud);

    private static float Radius(float y)
    {
        int k = Math.Clamp(Array.FindIndex(Fall, p => p.Y > y), 1, Fall.Length - 1);
        Vector2 a = Fall[k - 1], b = Fall[k];
        return float.Lerp(a.X, b.X, Math.Clamp((y - a.Y) / (b.Y - a.Y), 0f, 1f));
    }
}
