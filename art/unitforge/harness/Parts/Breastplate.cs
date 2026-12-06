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

    /// <summary>A ridge down the middle of the chest, when set; null by default to avoid sub-pixel chest clutter.</summary>
    public MaterialSlot? Keel { get; init; }

    /// <summary>A plackart over the belly, when set: the elite's added layer.</summary>
    public MaterialSlot? Plackart { get; init; }

    /// <summary>The plate's width scale across the chest: raise above 1 for broad-shouldered frames.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>Whether the plackart's upper edge carries a trim band.</summary>
    public bool PlackartTrim { get; init; } = true;

    /// <summary>When true, widens and raises the collar trim proud of the plate into one unbroken shoulder-collar band.</summary>
    public bool BoldCollar { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector2 plan = new(Plan.X * Width, Plan.Y);
        Matrix4x4 axis = At(0, 0, Back);
        u.Soft(Shell(Plate, Fall, 0.016f, 360f, plan, 90f, 24), axis, Torso);
        float waistOff = Plackart is not null ? Layer + Proud : Proud;
        u.Soft(Shell(Trim, [Over(0.99f, waistOff), Over(1.036f, waistOff)], 0.014f, 360f, plan, 90f, 24), axis, Torso);
        if (BoldCollar)
        {
            u.Soft(Shell(Trim, [Over(1.448f, 0.018f), Over(1.474f, 0.018f), Over(1.496f, 0.018f)], 0.018f, 200f, plan, 90f, 24), axis, Torso);
            u.Soft(Shell(Plate, [V(0.112f, 1.508f), V(0.1f, 1.545f), V(0.094f, 1.57f)], 0.012f, 360f, new(1f, 0.92f), 90f,
                18), At(0, 0, 0.0f), "spine.003", "neck");
        }
        else
        {
            u.Soft(Shell(Trim, [Over(1.482f, Proud), Over(1.522f, Proud)], 0.014f, 360f, plan, 90f, 24), axis, Torso);
            u.Soft(Shell(Plate, [V(0.118f, 1.5f), V(0.1f, 1.545f), V(0.094f, 1.57f)], 0.012f, 360f, new(1f, 0.92f), 90f,
                18), At(0, 0, 0.0f), "spine.003", "neck");
        }
        if (Keel is { } keel)
        {
            float keelBottom = Plackart is not null ? 1.24f : 1.04f;
            u.Soft(Tube(keel, [Front(keelBottom, 0.006f), Front(1.32f, 0.006f), Front(1.42f, 0.006f),
                Front(1.48f, 0.004f)], 0.014f, 6, 0.55f, Vector3.UnitZ), Id, "spine.003");
        }
        if (Plackart is { } plackart)
        {
            u.Soft(Shell(plackart, [Over(1.03f, Layer), Over(1.1f, Layer), Over(1.2f, Layer), Over(1.242f, Layer)],
                0.018f, 360f, plan, 90f, 24), axis, Torso);
            if (PlackartTrim) u.Soft(Shell(Trim, [Over(1.222f, Layer + Proud), Over(1.254f, Layer + Proud)], 0.014f,
                360f, plan, 90f, 24), axis, Torso);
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
