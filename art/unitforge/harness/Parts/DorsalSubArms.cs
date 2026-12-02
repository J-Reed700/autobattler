using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of symmetric mechanical dorsal sub-arms mounted behind the shoulders in <see
/// cref="ViewerFrame"/>: segmented articulated struts with elbow joints and mechanical pincer claws each
/// firmly gripping a brass astrolabe caliper arc so nothing floats.
/// </summary>
public sealed record DorsalSubArms : IPart
{
    /// <summary>The spine bone carrying the dorsal mount.</summary>
    public string Bone { get; init; } = "spine.003";

    /// <summary>Mount height and depth in bind space (Z negative sits behind the back).</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.44f, -0.11f);

    /// <summary>Horizontal spread of the mechanical claws from the midline.</summary>
    public float Spread { get; init; } = 0.38f;

    /// <summary>Vertical rise of the mechanical claws above the mount.</summary>
    public float Lift { get; init; } = 0.15f;

    /// <summary>Scales limb thickness for higher tiers.</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Adds a glowing calibration node at each gripped caliper tip when set.</summary>
    public MaterialSlot? TipGlow { get; init; }

    /// <summary>The mechanical arm segments.</summary>
    public MaterialSlot Arm { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The shoulder sockets, elbow balls, and gripped brass calipers.</summary>
    public MaterialSlot Brass { get; init; } = MaterialSlot.Trim;

    /// <summary>The armoured claw pincers.</summary>
    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, Mount with { Z = 0f }, -Mount.Z);
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3 root = new(side * 0.14f, -0.01f, 0f);
            Vector3 elbow = new(side * (Spread * 0.72f), Lift + 0.14f, -0.02f);
            Vector3 wrist = new(side * Spread, Lift, 0.06f);
            u.Rigid(Bone, Ball(Brass, 0.042f * Girth, 10), At(root) * frame);
            u.Rigid(Bone, Tube(Arm, [root, elbow], [0.03f * Girth, 0.025f * Girth], 8), frame);
            u.Rigid(Bone, Ball(Brass, 0.036f * Girth, 10), At(elbow) * frame);
            u.Rigid(Bone, Tube(Plate, [elbow, wrist], [0.028f * Girth, 0.022f * Girth], 8), frame);
            AttachClawAndCaliper(u, frame, wrist, side);
        }
    }

    private void AttachClawAndCaliper(UnitBuild u, Matrix4x4 frame, Vector3 wrist, float side)
    {
        Matrix4x4 grip = At(wrist) * frame;
        u.Rigid(Bone, Box(Arm, 0.048f * Girth, 0.048f * Girth, 0.044f * Girth, 0.008f), grip);
        Vector3 stemBot = new(0f, -0.08f, 0f), stemTop = new(0f, 0.075f, 0f);
        u.Rigid(Bone, Tube(Arm, [stemBot, stemTop], 0.015f * Girth, 6), grip);
        foreach (float dy in new[] { 0.024f, -0.024f })
        {
            u.Rigid(Bone, Box(Plate, 0.046f * Girth, 0.018f * Girth, 0.036f * Girth, 0.004f),
                At(-side * 0.02f, dy, 0.008f) * grip);
        }
        Vector3 outerTip = new(side * 0.085f, 0.17f, 0.02f);
        Vector3 innerTip = new(-side * 0.065f, 0.16f, 0.02f);
        u.Rigid(Bone, Tube(Brass, [stemTop, new(side * 0.055f, 0.125f, 0.01f), outerTip],
            [0.019f, 0.015f, 0.009f], 6), grip);
        u.Rigid(Bone, Tube(Brass, [stemTop, new(-side * 0.045f, 0.12f, 0.01f), innerTip],
            [0.017f, 0.014f, 0.008f], 6), grip);
        if (TipGlow is { } glow)
        {
            u.Rigid(Bone, Ball(glow, 0.016f, 8), At(outerTip) * grip);
            u.Rigid(Bone, Ball(glow, 0.016f, 8), At(innerTip) * grip);
        }
    }
}
