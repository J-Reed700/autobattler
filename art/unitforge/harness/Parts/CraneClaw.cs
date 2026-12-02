using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy 3-finger mechanical salvage crane claw mounted at <see cref="Side"/> (".L" or ".R"): a piston-braced
/// forearm housing, a narrow gunmetal wrist neck separating the forearm from the claw body, and three chunky
/// articulated pincer jaws curving forward. Optional <see cref="Armour"/> adds heavy side shields and a trim collar
/// for elite and champion tiers.
/// </summary>
public sealed record CraneClaw : IPart
{
    /// <summary>Side to attach to: ".L" or ".R".</summary>
    public string Side { get; init; } = ".R";

    /// <summary>Overall scale multiplier for the claw assembly.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Mechanical claw prongs and wrist cuff material.</summary>
    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Claw drum housing material.</summary>
    public MaterialSlot Housing { get; init; } = MaterialSlot.Plate;

    /// <summary>Optional outer claw armour and trim material (elite/champion upgrade).</summary>
    public MaterialSlot? Armour { get; init; }

    /// <summary>Trim accents on the claw housing.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        string forearm = $"forearm{Side}", hand = $"hand{Side}";
        float s = Size, sx = Side == ".L" ? 1f : -1f;
        Vector3 elbow = u.Rig.Head[u.Rig[forearm]], wrist = u.Rig.Tail[u.Rig[forearm]];
        Matrix4x4 armFrame = BindFrame(elbow, Vector3.Normalize(wrist - elbow));
        float len = Vector3.Distance(elbow, wrist);

        u.Rigid(forearm, Ball(Metal, 0.052f, 10), At(elbow));
        u.Rigid(forearm, Cyl(Housing, 0.068f, len * 0.5f, 10), At(0f, len * 0.34f, 0f) * armFrame);
        u.Rigid(forearm, Cyl(Metal, 0.022f, len * 0.78f, 8), At(sx * 0.068f, len * 0.44f, 0f) * armFrame);
        u.Rigid(forearm, Cyl(Metal, 0.036f, len * 0.24f, 8), At(0f, len * 0.82f, 0f) * armFrame);

        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig[hand]], u.Rig.Tail[u.Rig[hand]], 0.6f);
        Vector3 handAlong = Vector3.Normalize(u.Rig.Tail[u.Rig[hand]] - u.Rig.Head[u.Rig[hand]]);
        Matrix4x4 claw = BindFrame(palm, handAlong);
        u.Rigid(hand, Cyl(Metal, 0.044f * s, 0.055f * s, 10), At(0f, -0.07f * s, 0f) * claw);
        u.Rigid(hand, Box(Housing, 0.135f * s, 0.115f * s, 0.135f * s, 0.018f), At(0f, 0.015f * s, 0f) * claw);
        u.Rigid(hand, Box(Trim, 0.142f * s, 0.032f * s, 0.142f * s, 0.006f), At(0f, 0.02f * s, 0f) * claw);
        if (Armour is { } plate)
        {
            u.Rigid(hand, Box(plate, 0.158f * s, 0.078f * s, 0.148f * s, 0.012f), At(0f, 0.035f * s, 0f) * claw);
        }

        // Three chunky articulated crane pincer fingers (two outer front-facing, one opposed thumb claw).
        Vector3[] outer = [new(0.048f * s, 0.06f * s, 0f), new(0.075f * s, 0.14f * s, 0.018f * s),
            new(0.032f * s, 0.22f * s, 0.026f * s)];
        Vector3[] inner = [new(-0.048f * s, 0.06f * s, 0f), new(-0.075f * s, 0.14f * s, 0.018f * s),
            new(-0.032f * s, 0.22f * s, 0.026f * s)];
        Vector3[] thumb = [new(0f, 0.06f * s, -0.042f * s), new(0f, 0.135f * s, -0.072f * s),
            new(0f, 0.205f * s, -0.022f * s)];
        foreach (var finger in new[] { outer, inner, thumb })
        {
            u.Rigid(hand, Tube(Metal, finger, [0.028f * s, 0.025f * s, 0.015f * s], 7), claw);
        }
    }

    private static Matrix4x4 BindFrame(Vector3 origin, Vector3 along)
    {
        Vector3 refZ = MathF.Abs(along.Z) > 0.85f ? Vector3.UnitX : Vector3.UnitZ;
        Vector3 front = Vector3.Normalize(refZ - (Vector3.Dot(refZ, along) * along));
        Vector3 side = Vector3.Cross(along, front);
        return new Matrix4x4(
            side.X, side.Y, side.Z, 0f,
            along.X, along.Y, along.Z, 0f,
            front.X, front.Y, front.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
    }
}
