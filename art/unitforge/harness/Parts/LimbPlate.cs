using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A plate round a limb, on both sides: a greave on the shin, a vambrace on the forearm, a cuisse on the thigh. It runs
/// between two fractions of the bone's length, tapering between two radii, and closes all the way round, so a bent knee
/// or elbow never shows the limb through an open back and both sides read the same. It can carry a rim band at its top.
/// The Aegis batch owns the dedicated greaves and vambraces; this is a plain, general plate for any limb.
/// </summary>
public sealed record LimbPlate : IPart
{
    /// <summary>The left side's bone; the right side mirrors it.</summary>
    public string Bone { get; init; } = "shin.L";

    /// <summary>Where the plate starts and stops along the bone, as fractions of its length from the bone's head.</summary>
    public Vector2 Span { get; init; } = new(0.1f, 0.9f);

    /// <summary>The plate's radius at its start and at its end.</summary>
    public Vector2 Radii { get; init; } = new(0.07f, 0.058f);

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>A band round the plate's top edge, when set.</summary>
    public MaterialSlot? Rim { get; init; }

    public void Attach(UnitBuild u)
    {
        int k = u.Rig[Bone];
        Vector3 head = u.Rig.Head[k], axis = Vector3.Normalize(u.Rig.Tail[k] - head);
        float length = Vector3.Distance(head, u.Rig.Tail[k]), a = Span.X * length, r = Radii.X;
        Vector3 front = Vector3.Normalize(Vector3.UnitZ - (axis * axis.Z)), side = Vector3.Cross(axis, front);
        var along = new Matrix4x4(side.X, side.Y, side.Z, 0, axis.X, axis.Y, axis.Z, 0, front.X, front.Y, front.Z, 0, head.X, head.Y, head.Z, 1);
        u.Pair(Bone, Shell(Plate, [V(r, a), V(Radii.Y, a + ((Span.Y - Span.X) * length))], 0.012f, 360f, null, 90f, 14), along);
        if (Rim is { } rim) u.Pair(Bone, Shell(rim, [V(r + 0.004f, a - 0.006f), V(r + 0.003f, a + 0.022f)], 0.012f, 360f, null, 90f, 14), along);
    }
}
