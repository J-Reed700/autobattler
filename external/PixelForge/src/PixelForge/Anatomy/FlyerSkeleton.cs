using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>Coordinate frame and typed wing/nose/tail sockets for aerial rigs.</summary>
public sealed record FlyerSkeleton(Vector3 Core, Quaternion Attitude)
{
    public static FlyerSkeleton Solve(FlyerPose pose)
    {
        ArgumentNullException.ThrowIfNull(pose);
        Quaternion rot = Rotations.Euler(pose.PitchDegrees, pose.YawDegrees, pose.RollDegrees);
        return new FlyerSkeleton(new Vector3(0f, pose.HoverHeight, 0f), rot);
    }

    public Vector3 NoseSocket => CoreFrameToWorld(new Vector3(0f, 0.06f, 0.38f));

    public Vector3 RightWingRoot => CoreFrameToWorld(new Vector3(0.20f, 0.02f, 0f));

    public Vector3 LeftWingRoot => CoreFrameToWorld(new Vector3(-0.20f, 0.02f, 0f));

    public Vector3 TailSocket => CoreFrameToWorld(new Vector3(0f, 0.05f, -0.30f));

    public SculptBuilder CoreFrame(ModelBuilder model) => new(model, Core, Attitude);

    private Vector3 CoreFrameToWorld(Vector3 local) => Core + Vector3.Transform(local, Attitude);
}
