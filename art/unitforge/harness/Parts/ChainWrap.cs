using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Heavy iron chains wrapped around a curled fist and wrist, with a clean dangling link at the wrist so the hand reads
/// as a chain-bound brawler's fist at board size. Optional knuckle bar reinforces the strike face for higher tiers.
/// </summary>
public sealed record ChainWrap : IPart
{
    /// <summary>The hand bone the chain wraps around.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>The chain metal.</summary>
    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Optional highlight slot for alternate rings and knuckle guard.</summary>
    public MaterialSlot? Trim { get; init; }

    /// <summary>Adds a heavy knuckle bar across the front of the fingers.</summary>
    public bool Reinforced { get; init; }

    public void Attach(UnitBuild u)
    {
        Hands.Curl(u, Hand, 85f);
        string side = Hand[^2..], forearm = $"forearm{side}";
        Vector3 head = u.Rig.Head[u.Rig[Hand]], tail = u.Rig.Tail[u.Rig[Hand]];
        Vector3 along = Vector3.Normalize(tail - head);
        Vector3 right = Vector3.Normalize(Vector3.Cross(along, Vector3.UnitZ));
        Vector3 front = Vector3.Cross(right, along);
        var frame = new Matrix4x4(right.X, right.Y, right.Z, 0, along.X, along.Y, along.Z, 0, front.X, front.Y, front.Z,
            0, head.X, head.Y, head.Z, 1);

        for (int k = 0; k < 2; k++)
        {
            float y = 0.02f + (k * 0.04f);
            MaterialSlot slot = k == 1 && Trim is { } t ? t : Metal;
            u.Rigid(Hand, Torus.Of(slot, 0.056f, 0.017f, 12, 8), Rot(k == 1 ? 10f : -8f, 0, 8f) * At(0, y,
                0.008f) * frame);
        }
        if (Reinforced)
        {
            u.Rigid(Hand, Box(Trim ?? Metal, 0.1f, 0.044f, 0.048f, 0.01f), At(0, 0.052f, 0.058f) * frame);
        }
        Vector3 wrist = u.Rig.Tail[u.Rig[forearm]];
        u.Rigid(forearm, Torus.Of(Metal, 0.054f, 0.016f, 12, 8), Rot(90f, 0, 0) * At(wrist));
    }
}
