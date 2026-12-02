using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long work coat: a body open down the front over whatever is worn under it, a standing collar, sleeves to the elbow,
/// and skirts to the knees split up the back into two tails that kick out behind as if blown back. Each tail bends with
/// its own leg. A scorched coat's hem is burnt black and ragged. It takes no armour plates: a pair over the breasts and
/// tails showed one of each once the arms and the turn hid the others, and read as lopsided patch pockets.
/// </summary>
public sealed record LongCoat : IPart
{
    private static string[] Torso => ["spine.003", "spine.002", "spine.001"];

    /// <summary>The body's fall as (radius, height), waist to collarbone.</summary>
    private static Vector2[] Body => [V(0.172f, 1.0f), V(0.19f, 1.14f), V(0.2f, 1.27f), V(0.206f, 1.38f), V(0.18f, 1.46f), V(0.13f, 1.5f)];

    private static readonly Vector2 Plan = new(1f, 0.84f);

    /// <summary>The skirt's fall as (radius, height), waist to hem.</summary>
    private static Vector2[] Skirt => [V(0.172f, 1.03f), V(0.19f, 0.92f), V(0.225f, 0.74f), V(0.262f, 0.56f)];

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The burnt hem, when set; a clean hem otherwise.</summary>
    public MaterialSlot? Char { get; init; } = MaterialSlot.Abyss;

    /// <summary>Degrees the coat stands open at the front.</summary>
    public float Opening { get; init; } = 70f;

    /// <summary>Degrees the tails kick out behind, swinging about the waist.</summary>
    public float Kick { get; init; } = 22f;

    /// <summary>A belt cinching the coat at the waist, with a square buckle, when set.</summary>
    public MaterialSlot? Belt { get; init; }

    public MaterialSlot Buckle { get; init; } = MaterialSlot.Trim;

    /// <summary>Widens the body, collar and skirts round the spine, for a thickened torso.</summary>
    public float Girth { get; init; } = 1f;

    private Matrix4x4 Wide => Matrix4x4.CreateScale(Girth, 1f, Girth);

    public void Attach(UnitBuild u)
    {
        u.Soft(Shell(Cloth, Body, 0.014f, 360f - Opening, Plan, 270f, 20), Wide, Torso);
        u.Rigid("spine.003", Shell(Cloth, [V(0.112f, 1.47f), V(0.118f, 1.53f), V(0.13f, 1.585f)], 0.012f, 230f, new(1f, 0.92f), 270f, 14), Wide);
        Matrix4x4 sleeve = Rot(0, 0, -90) * At(0.2f, 1.441f, -0.065f);
        u.Pair("upper_arm.L", Shell(Cloth, [V(0.074f, 0f), V(0.068f, 0.14f), V(0.066f, 0.25f)], 0.012f, 360f, null, 90f, 12), sleeve);
        float split = Opening - 24f, tail = (360f - split - 10f) / 2f, front = split / 2f;
        TailOn(u, ".L", 90f - front - (tail / 2f), tail);
        TailOn(u, ".R", 90f + front + (tail / 2f), tail);
        if (Belt is { } belt) BeltOn(u, belt);
    }

    /// <summary>The belt round the coat's waist and its buckle at the front.</summary>
    private void BeltOn(UnitBuild u, MaterialSlot belt)
    {
        u.Rigid("hips", Shell(belt, [V(0.186f, 0.985f), V(0.184f, 1.05f)], 0.02f, 360f, Plan, 90f, 18), Wide);
        u.Rigid("hips", Box(Buckle, 0.06f, 0.056f, 0.02f, 0.006f), At(0, 1.017f, 0.162f) * Wide);
    }

    /// <summary>One tail of the skirt, <paramref name="sweep"/> degrees round the waist about <paramref name="centre"/>, kicked out behind.</summary>
    private void TailOn(UnitBuild u, string side, float centre, float sweep)
    {
        string[] hang = ["hips", "thigh" + side];
        Matrix4x4 kick = At(0, -Skirt[0].Y, 0) * Rot(Kick, 0, 0) * At(0, Skirt[0].Y, 0) * Wide;
        u.Soft(Shell(Cloth, Skirt, 0.012f, sweep, Plan, centre, 10), kick, hang);
        if (Char is not { } burnt) return;
        float hem = Skirt[^1].X, y = Skirt[^1].Y;
        u.Soft(Shell(burnt, [V(hem + 0.002f, y), V(hem - 0.004f, y + 0.05f)], 0.012f, sweep, Plan, centre, 10), kick, hang);
        for (int k = 0; k < 6; k++)
        {
            float a = (centre - (sweep / 2f) + ((k + 0.5f) * sweep / 6f)) * MathF.PI / 180f, len = 0.035f + (0.025f * ((k * 7) % 3));
            var tooth = Slab(burnt, 0.01f, 0.002f, V(-0.04f, 0.01f), V(0.04f, 0.01f), V(0.012f, -len), V(-0.006f, -len * 0.6f), V(-0.02f, -len - 0.01f));
            Matrix4x4 at = Matrix4x4.CreateRotationY((MathF.PI / 2f) - a) * At(hem * MathF.Cos(a), y, hem * Plan.Y * MathF.Sin(a));
            u.Soft(tooth, at * kick, hang);
        }
    }
}
