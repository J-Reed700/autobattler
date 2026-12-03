using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy hydraulic piston fist and forearm assembly on <see cref="Side"/> (".L" or ".R"): a slim mechanical forearm
/// frame with an exposed outer hydraulic piston rod, a clearly recessed wrist neck separating the forearm from a
/// massive bevelled mech piston fist block, and optional arc shield coils and heavy gauntlet armour for elite and
/// champion ranks.
/// </summary>
public sealed record PistonFist : IPart
{
    /// <summary>Side to attach to: ".L" or ".R".</summary>
    public string Side { get; init; } = ".L";

    /// <summary>Overall scale multiplier for the fist housing.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Primary fist housing material.</summary>
    public MaterialSlot Fist { get; init; } = MaterialSlot.Plate;

    /// <summary>Hydraulic piston rods and wrist collar material.</summary>
    public MaterialSlot Piston { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Forearm armour casing material.</summary>
    public MaterialSlot Casing { get; init; } = MaterialSlot.Armor;

    /// <summary>Trim accents and knuckle bands.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional arc shield coil bands along the forearm (elite/champion upgrade).</summary>
    public MaterialSlot? Coils { get; init; }

    /// <summary>Adds heavy reinforced gauntlet side shields and knuckle guards for a champion rank.</summary>
    public bool HeavyGauntlet { get; init; }

    public void Attach(UnitBuild u)
    {
        string forearm = $"forearm{Side}", hand = $"hand{Side}";
        float sx = Side == ".L" ? 1f : -1f;
        Vector3 elbow = u.Rig.Head[u.Rig[forearm]];
        Vector3 wrist = u.Rig.Tail[u.Rig[forearm]];
        Vector3 along = Vector3.Normalize(wrist - elbow);
        Vector3 outward = Vector3.Normalize(new Vector3(sx, 0.1f, 0.2f));
        Vector3 side = Vector3.Normalize(outward - (Vector3.Dot(outward, along) * along));
        Vector3 front = Vector3.Cross(side, along);
        var frame = new Matrix4x4(
            side.X, side.Y, side.Z, 0,
            along.X, along.Y, along.Z, 0,
            front.X, front.Y, front.Z, 0,
            elbow.X, elbow.Y, elbow.Z, 1);
        float len = Vector3.Distance(elbow, wrist);

        u.Rigid(forearm, Ball(Piston, 0.05f, 10), At(elbow));
        u.Rigid(forearm, Cyl(Casing, 0.064f, len * 0.44f, 10), At(0f, len * 0.3f, 0f) * frame);
        u.Rigid(forearm, Cyl(Piston, 0.02f, len * 0.72f, 8), At(0.068f, len * 0.4f, 0f) * frame);
        u.Rigid(forearm, Cyl(Piston, 0.036f, len * 0.26f, 8), At(0f, len * 0.8f, 0f) * frame);

        if (Coils is { } coil)
        {
            u.Rigid(forearm, Box(coil, 0.064f, len * 0.48f, 0.098f, 0.012f),
                At(0.068f, len * 0.38f, 0f) * frame);
            u.Rigid(forearm, Box(Trim, 0.072f, 0.042f, 0.108f, 0.008f),
                At(0.068f, len * 0.38f, 0f) * frame);
        }

        AttachFistBlock(u, hand, sx);
    }

    private void AttachFistBlock(UnitBuild u, string hand, float sx)
    {
        float s = Size;
        Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig[hand]], u.Rig.Tail[u.Rig[hand]], 0.62f);
        Vector3 along = Vector3.Normalize(u.Rig.Tail[u.Rig[hand]] - u.Rig.Head[u.Rig[hand]]);
        Vector3 front = Vector3.Normalize(Vector3.UnitZ - (Vector3.Dot(Vector3.UnitZ, along) * along));
        Vector3 side = Vector3.Cross(along, front);
        var fist = new Matrix4x4(
            side.X, side.Y, side.Z, 0,
            along.X, along.Y, along.Z, 0,
            front.X, front.Y, front.Z, 0,
            palm.X, palm.Y, palm.Z, 1);

        u.Rigid(hand, Cyl(Piston, 0.044f * s, 0.055f * s, 10), At(0f, -0.075f * s, 0f) * fist);
        u.Rigid(hand, Box(Fist, 0.15f * s, 0.175f * s, 0.15f * s, 0.022f), At(0f, 0.02f * s, 0.008f * s) * fist);
        u.Rigid(hand, Box(Trim, 0.156f * s, 0.034f * s, 0.156f * s, 0.006f), At(0f, 0.025f * s, 0.01f * s) * fist);
        u.Rigid(hand, Box(Piston, 0.138f * s, 0.052f * s, 0.138f * s, 0.014f), At(0f, 0.1f * s, 0.01f * s) * fist);

        if (HeavyGauntlet)
        {
            u.Rigid(hand, Box(Casing, 0.048f * s, 0.19f * s, 0.165f * s, 0.014f),
                At(sx * 0.078f * s, 0.025f * s, 0.008f * s) * fist);
            u.Rigid(hand, Box(Trim, 0.165f * s, 0.054f * s, 0.055f * s, 0.01f),
                At(0f, 0.078f * s, 0.072f * s) * fist);
        }
    }
}
