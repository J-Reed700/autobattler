using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>
/// Where a figure puts its fists and feet, authored for a figure two units tall standing on y = 0, facing +Z with
/// its right side toward +X. Targets scale with <see cref="BodyBuild.Height"/>; out-of-reach targets straighten
/// the limb toward them. <see cref="Crouch"/> in [0, 1] sinks the hips and bends the knees to keep the feet planted;
/// <see cref="TwistDegrees"/> turns the upper body about the waist, <see cref="LeanDegrees"/>
/// tips it forward, and <see cref="HeadTurnDegrees"/> turns the head on top of that. The elbow and knee directions
/// say which way each joint bends: elbows in the torso's frame, knees (and so the toes) in the pelvis's.
/// </summary>
public sealed record HumanPose(Vector3 RightHand, Vector3 LeftHand, Vector3 RightFoot, Vector3 LeftFoot)
{
    /// <summary>Relaxed and upright, fists at the sides.</summary>
    public static HumanPose Standing { get; } = new(
        new Vector3(0.27f, 0.92f, 0.05f),
        new Vector3(-0.27f, 0.92f, 0.05f),
        new Vector3(0.13f, 0f, 0.02f),
        new Vector3(-0.13f, 0f, -0.02f));

    public float Crouch { get; init; }

    public float TwistDegrees { get; init; }

    public float LeanDegrees { get; init; }

    public float HeadTurnDegrees { get; init; }

    /// <summary>Which way the right elbow points as the arm bends: out and back unless a pose says otherwise.</summary>
    public Vector3 RightElbow { get; init; } = new(0.6f, -0.3f, -0.6f);

    public Vector3 LeftElbow { get; init; } = new(-0.6f, -0.3f, -0.6f);

    /// <summary>Which way the right knee points, and the right foot with it: forward and a little out by default.</summary>
    public Vector3 RightKnee { get; init; } = new(0.1f, 0f, 1f);

    public Vector3 LeftKnee { get; init; } = new(-0.1f, 0f, 1f);
}
