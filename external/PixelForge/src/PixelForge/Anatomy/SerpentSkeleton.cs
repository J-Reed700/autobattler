using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Solved rising spiral spine for serpents and wyrms, with tangent/normal frames along the body and a head frame.
/// </summary>
public sealed record SerpentSkeleton(
    float Scale,
    Quaternion Facing,
    ImmutableArray<SpineStation> Stations,
    Vector3 HeadPosition,
    Quaternion HeadRotation)
{
    public static SerpentSkeleton Solve(float scale, SerpentPose pose)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(scale);
        ArgumentNullException.ThrowIfNull(pose);
        Quaternion facing = Rotations.AboutY(pose.YawDegrees);
        int count = Math.Max(6, pose.Segments);
        var builder = ImmutableArray.CreateBuilder<SpineStation>(count + 1);
        for (int i = 0; i <= count; i++)
        {
            float t = i / (float)count;
            float prevT = MathF.Max(0f, t - 0.04f);
            float nextT = MathF.Min(1f, t + 0.04f);
            Vector3 pos = Vector3.Transform(SpinePoint(t, scale, pose), facing);
            Vector3 pPrev = Vector3.Transform(SpinePoint(prevT, scale, pose), facing);
            Vector3 pNext = Vector3.Transform(SpinePoint(nextT, scale, pose), facing);
            Vector3 tangent = Vector3.Normalize(pNext - pPrev);
            Vector3 cross = Vector3.Cross(tangent, Vector3.UnitY);
            Vector3 up = cross.LengthSquared() > 1e-6f ? Vector3.Normalize(Vector3.Cross(cross, tangent)) : Vector3.UnitZ;
            builder.Add(new SpineStation(pos, tangent, up, scale * Girth(t)));
        }

        ImmutableArray<SpineStation> stations = builder.MoveToImmutable();
        Vector3 neck = stations[^1].Position;
        Vector3 head = neck + Vector3.Transform(new Vector3(0.04f, 0.1f, 0.2f) * scale, facing);
        return new SerpentSkeleton(scale, facing, stations, head, facing);
    }

    public Vector3 MawSocket => HeadPosition + Vector3.Transform(new Vector3(0.02f, -0.10f, 0.18f) * Scale, HeadRotation);

    public SculptBuilder BodyFrame(ModelBuilder model) => new(model, Vector3.Zero, Facing);

    public SculptBuilder HeadFrame(ModelBuilder model) => new(model, HeadPosition, HeadRotation);

    private static float Girth(float t) => 0.08f + (0.12f * MathF.Sin(MathF.PI * MathF.Min(1f, 0.15f + (t * 0.95f))));

    private static Vector3 SpinePoint(float t, float s, SerpentPose pose)
    {
        float angle = (t * MathF.PI * 2.1f) - 1.2f;
        float radius = 0.5f * (1f - (pose.CoilTightness * t));
        float height = 0.14f + (MathF.Pow(MathF.Max(0f, t - 0.35f) / 0.65f, 1.4f) * pose.RiseHeight);
        return new Vector3(MathF.Cos(angle) * radius, height, MathF.Sin(angle) * radius) * s;
    }
}
