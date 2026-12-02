using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A jib crane worn on the back: a housing against the shoulder blades, a mast rising from a hub low on the housing's side
/// to a knee hub beside the head, a jib reaching out from there to a pulley wheel, a diagonal brace strut from the mast to the
/// jib that closes the corner into a truss triangle, and a chain from the pulley down to a hook block at <see cref="Hook"/>.
/// Every piece is a broad plain bar, wheel or link: rivets, caps and hose loops break into specks at token size. It is laid
/// out in the stance (see <see cref="StanceSpace"/>), so the housing stands upright on the back and the chain hangs plumb
/// whatever the clip does to the chest; the mast rises on whichever side of the housing <see cref="Knee"/> is.
/// </summary>
public sealed record CraneArm : IPart
{
    /// <summary>The housing's width, height and depth.</summary>
    private static readonly Vector3 Housing = new(0.3f, 0.36f, 0.14f);

    public string Bone { get; init; } = "spine.003";

    /// <summary>The middle of the back the housing rests against, in the bone's bind space.</summary>
    public Vector3 Back { get; init; } = new(0, 1.3f, -0.17f);

    /// <summary>The knee hub's centre, where the mast meets the jib, in the stance.</summary>
    public Vector3 Knee { get; init; }

    /// <summary>The tip hub's centre at the jib's end, in the stance.</summary>
    public Vector3 Tip { get; init; }

    /// <summary>How far the cable drops from the tip to the hook.</summary>
    public float Drop { get; init; } = 0.12f;

    /// <summary>How far from the knee, along each boom, the brace strut is pinned.</summary>
    public float Brace { get; init; } = 0.26f;

    /// <summary>Where the hook hangs, plumb under the tip: hang the load from here.</summary>
    public Vector3 Hook => Tip - new Vector3(0, Drop, 0);

    /// <summary>Thickens the booms, brace, pulley and chain, for a heavier crane.</summary>
    public float Girth { get; init; } = 1f;

    public MaterialSlot Frame { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Booms { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The chain and the hook block.</summary>
    public MaterialSlot Iron { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The brace strut, the joint hubs and the pulley wheel.</summary>
    public MaterialSlot Bright { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 pack = PackFrame(u);
        Vector3 side = new(pack.M11, pack.M12, pack.M13);
        float s = MathF.Sign(Vector3.Dot(Knee - pack.Translation, side));
        HousingOn(u, pack);
        Vector3 foot = Vector3.Transform(new Vector3(s * ((Housing.X / 2f) + 0.035f), -0.07f, 0), pack);
        Vector3 normal = Vector3.Normalize(Vector3.Cross(Knee - foot, Tip - Knee));
        BoomOn(u, foot, Knee, normal);
        BoomOn(u, Knee, Tip, normal);
        Vector3 low = Knee + (Vector3.Normalize(foot - Knee) * Brace), high = Knee + (Vector3.Normalize(Tip - Knee) * Brace);
        BraceOn(u, low, high, normal);
        foreach (Vector3 hub in new[] { foot, Knee }) HubOn(u, hub, normal, 1f);
        HubOn(u, Tip, normal, 1.3f);
        Vector3 block = Hook + new Vector3(0, 0.03f, 0);
        Place(u, Tube(Iron, [Tip, block], 0.016f * Girth, 6), Id);
        Place(u, Box(Iron, 0.08f, 0.07f, 0.06f, 0.01f), At(block));
    }

    /// <summary>The housing's frame in the stance: upright, its front toward the chest's front, its front face on the back.</summary>
    private Matrix4x4 PackFrame(UnitBuild u)
    {
        Matrix4x4 chest = StanceSpace.Of(u, Bone);
        Vector3 ahead = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, chest) with { Y = 0 });
        Vector3 centre = Vector3.Transform(Back, chest) - (ahead * Housing.Z / 2f);
        return Axes(Vector3.Cross(Vector3.UnitY, ahead), Vector3.UnitY, ahead, centre);
    }

    /// <summary>The housing: a box capped in iron.</summary>
    private void HousingOn(UnitBuild u, Matrix4x4 pack)
    {
        Place(u, Box(Frame, Housing.X, Housing.Y, Housing.Z, 0.02f), pack);
        Place(u, Box(Iron, Housing.X + 0.02f, 0.035f, Housing.Z + 0.02f, 0.008f), At(0, Housing.Y / 2f, 0) * pack);
    }

    /// <summary>A square boom from <paramref name="a"/> to <paramref name="b"/>.</summary>
    private void BoomOn(UnitBuild u, Vector3 a, Vector3 b, Vector3 normal)
    {
        Vector3 dir = Vector3.Normalize(b - a), across = Vector3.Cross(dir, normal);
        Place(u, Box(Booms, 0.085f * Girth, Vector3.Distance(a, b) + (0.085f * Girth), 0.08f * Girth, 0.014f), Axes(across, dir, normal, (a + b) / 2f));
    }

    /// <summary>The brace: one plain strut across the knee's inside corner, pinned at both ends.</summary>
    private void BraceOn(UnitBuild u, Vector3 from, Vector3 to, Vector3 normal)
    {
        Vector3 dir = Vector3.Normalize(to - from), across = Vector3.Cross(dir, normal);
        Place(u, Box(Bright, 0.05f * Girth, Vector3.Distance(from, to), 0.06f * Girth, 0.01f), Axes(across, dir, normal, (from + to) / 2f));
    }

    /// <summary>A round hub or wheel across the crane's plane, <paramref name="size"/> times a joint's.</summary>
    private void HubOn(UnitBuild u, Vector3 at, Vector3 normal, float size)
    {
        Vector3 x = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, normal));
        Place(u, Cyl(Bright, 0.05f * Girth * size, 0.1f * Girth, 16), Axes(x, normal, Vector3.Cross(x, normal), at));
    }

    /// <summary>Draws a shape placed in the stance onto the bone.</summary>
    private void Place(UnitBuild u, Shape shape, Matrix4x4 posed) => u.Rigid(Bone, shape, StanceSpace.Unposed(u, Bone, posed));

    private static Matrix4x4 Axes(Vector3 x, Vector3 y, Vector3 z, Vector3 origin) =>
        new(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, origin.X, origin.Y, origin.Z, 1);
}
