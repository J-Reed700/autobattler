using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy vented shockwave ring generator hovering level across the screen in <see cref="ViewerFrame.On"/>, tilted
/// toward the viewer so its ring silhouette surrounds the torso cleanly: a thick gunmetal torus carried on symmetric
/// twin rear shoulder struts, six glowing vent ports protruding cleanly outside the rim, and an outer trim collar.
/// <see cref="Cowls"/> armours the six vents for elite tiers; <see cref="OuterRail"/> adds a glowing outer shockwave
/// rail for champion tiers.
/// </summary>
public sealed record ShockwaveRing : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The ring's centre in the spine's bind space (Z sets behind-torso offset).</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.38f, 0f);

    /// <summary>Major radius of the ring in metres (clear of the arms on both sides).</summary>
    public float Radius { get; init; } = 0.72f;

    /// <summary>Cross-section radius of the torus tube, in metres.</summary>
    public float TubeRadius { get; init; } = 0.052f;

    /// <summary>Forward pitch toward the viewer in degrees, so the ring reads open and level horizontally.</summary>
    public float Tilt { get; init; } = 20f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Armoured vent cowls bolted over the six ports (elite/champion upgrade), when set.</summary>
    public MaterialSlot? Cowls { get; init; }

    /// <summary>Outer glowing energy conduit ring (champion upgrade), when set.</summary>
    public MaterialSlot? OuterRail { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = Rot(Tilt, 0f, 0f) * ViewerFrame.On(u, Bone, Centre with { Z = 0f }, -Centre.Z);
        float rBody = Radius - 0.032f;
        float tBody = TubeRadius;
        u.Rigid(Bone, Torus.Of(Body, rBody, tBody, 48, 12), frame);
        if (OuterRail is { } rail)
        {
            u.Rigid(Bone, Torus.Of(Trim, rBody + tBody + 0.010f, 0.036f, 48, 10), At(0f, 0.008f, 0f) * frame);
            u.Rigid(Bone, Torus.Of(rail, rBody + tBody + 0.064f, 0.036f, 48, 10), frame);
        }
        else if (Cowls is { } cowl)
        {
            u.Rigid(Bone, Torus.Of(cowl, rBody + tBody + 0.016f, 0.038f, 48, 10), frame);
            u.Rigid(Bone, Torus.Of(Trim, rBody + tBody + 0.060f, 0.030f, 48, 10), frame);
        }
        else
        {
            u.Rigid(Bone, Torus.Of(Trim, rBody + tBody + 0.014f, 0.034f, 48, 10), frame);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 anchor = new(side * 0.14f, -0.02f, -0.18f);
            Vector3 ringHit = new(side * rBody * 0.46f, -tBody * 0.45f, -rBody * 0.88f);
            u.Rigid(Bone, Tube(Body, [anchor, ringHit], [0.046f, 0.038f], 8), frame);
        }
    }
}
