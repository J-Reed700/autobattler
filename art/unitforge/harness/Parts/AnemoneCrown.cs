using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A splayed radial crown of barbed purple venom tentacles with glowing lime stinger tips, framing an open central
/// gap toward the viewer so a central maw stays unobstructed. Reusable on any anemone, polyp, or sea-creature crown
/// via <see cref="Seat"/>.
/// </summary>
public sealed record AnemoneCrown : IPart
{
    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>Bind-space centre of the tentacle ring.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.30f, 0f);

    /// <summary>Radius of the tentacle ring at its roots.</summary>
    public float Radius { get; init; } = 0.21f;

    /// <summary>Length of the upward-splaying tentacles.</summary>
    public float Reach { get; init; } = 0.48f;

    /// <summary>Number of tentacles around the ring (more for elite upgrades).</summary>
    public int Count { get; init; } = 10;

    /// <summary>Scales tentacle thickness.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Whether tentacles carry bone barbs along their flanks.</summary>
    public bool Barbed { get; init; } = true;

    public MaterialSlot Flesh { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Barb { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Tip { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        float front = Faceted.Viewer * MathF.PI / 180f;
        for (int k = 0; k < Count; k++)
        {
            float span = 260f * MathF.PI / 180f;
            float a = front + (50f * MathF.PI / 180f) + (span * k / Math.Max(1, Count - 1));
            float sway = (k % 2 == 0 ? 1f : 0.85f) * Reach;
            Tentacle(u, a, sway, Barbed && k % 2 == 0);
        }
    }

    private void Tentacle(UnitBuild u, float angle, float len, bool barbed)
    {
        Vector3 dir = new(MathF.Cos(angle), 0f, MathF.Sin(angle));
        Vector3 p0 = Centre + (dir * Radius * 0.92f);
        Vector3 p1 = p0 + (dir * len * 0.38f) + new Vector3(0f, len * 0.36f, 0f);
        Vector3 p2 = p0 + (dir * len * 0.72f) + new Vector3(0f, len * 0.76f, 0f);
        Vector3 p3 = p0 + (dir * len * 0.56f) + new Vector3(0f, len * 1.06f, 0f);
        Vector3[] path = new Curve(p0, p1, p2, p3).Path(8);
        float baseR = 0.040f * Girth, tipR = 0.018f * Girth;
        float[] radii = [.. Enumerable.Range(0, path.Length).Select(i => float.Lerp(baseR, tipR,
            i / (path.Length - 1f)))];
        Seat.Rigid(u, Tube(Flesh, path, radii, 7), Id);
        Seat.Rigid(u, Ball(Tip, tipR * 1.35f, 8), At(p3));
        if (!barbed) return;
        Vector3 barbAt = path[4];
        Matrix4x4 rot = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY,
            Vector3.Normalize(dir + (Vector3.UnitY * 0.4f))));
        Seat.Rigid(u, Spike(Barb, 0.014f * Girth, 0.068f * Girth, 4).Moved(rot), At(barbAt));
    }
}
