using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A broad gilt cuff round each forearm near the wrist, the same on both arms; <see cref="Bracer"/> adds a plate bracer from
/// each cuff up the forearm. One solid band reads as gold at board size, where ticks or teeth round a bracelet break into
/// specks.
/// </summary>
public sealed record GiltCuffs : IPart
{
    /// <summary>How far along the forearm the cuff sits, from the elbow (0) to the wrist (1).</summary>
    public float Along { get; init; } = 0.86f;

    /// <summary>The cuff's radius and its length along the arm.</summary>
    public Vector2 Size { get; init; } = new(0.056f, 0.05f);

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>When set, a bracer of this material runs from each cuff up the forearm.</summary>
    public MaterialSlot? Bracer { get; init; }

    public void Attach(UnitBuild u)
    {
        const string Fore = "forearm.L";
        Matrix4x4 ring = u.Rig.Place(Fore, Along, Vector3.Zero);
        u.Pair(Fore, Cyl(Metal, Size.X, Size.Y, 12), ring);
        if (Bracer is { } plate)
        {
            float reach = 0.6f * u.Rig.Length(u.Rig[Fore]) * Along;
            u.Pair(Fore, Tube(plate, [new(0, 0.02f, 0), new(0, -reach, 0)], [Size.X - 0.002f, Size.X - 0.012f], 8), ring);
        }
    }
}
