using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A structured, symmetric multi-segment lightning arch spanning between two stance-space emitter points: straight
/// energy beams meet at glowing junction nodes, rising to a central apex node with a vertical discharge spire.
/// </summary>
public sealed record ArcBridge : IPart
{
    public string Bone { get; init; } = "spine.003";

    public required Vector3 From { get; init; }

    public required Vector3 To { get; init; }

    /// <summary>Peak height of the central apex above the chord midpoint.</summary>
    public float Rise { get; init; } = 0.22f;

    /// <summary>Beam radius and node radius.</summary>
    public float Beam { get; init; } = 0.019f;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Vector3 mid = Vector3.Lerp(From, To, 0.5f), across = To - From;
        Vector3 left = mid - (across * 0.24f) + new Vector3(0f, Rise * 0.68f, 0.02f);
        Vector3 apex = mid + new Vector3(0f, Rise, 0.04f);
        Vector3 right = mid + (across * 0.24f) + new Vector3(0f, Rise * 0.68f, 0.02f);
        Vector3 spire = apex + new Vector3(0f, Rise * 0.42f, 0f);
        Vector3[] pts = StanceSpace.Unposed(u, Bone, [From, left, apex, right, To, spire]);
        for (int i = 0; i < 4; i++) u.Rigid(Bone, Tube(Glow, [pts[i], pts[i + 1]], Beam, 6), Id);
        u.Rigid(Bone, Tube(Glow, [pts[2], pts[5]], [Beam * 1.1f, Beam * 0.45f], 6), Id);
        u.Rigid(Bone, Ball(Glow, Beam * 1.65f, 8), At(pts[1]));
        u.Rigid(Bone, Ball(Glow, Beam * 2.0f, 10), At(pts[2]));
        u.Rigid(Bone, Ball(Glow, Beam * 1.65f, 8), At(pts[3]));
    }
}
