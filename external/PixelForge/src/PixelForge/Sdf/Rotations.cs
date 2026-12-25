using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>Degree-based rotation helpers (Y up, Z toward the viewer).</summary>
public static class Rotations
{
    public static Quaternion Euler(float pitchXDegrees, float yawYDegrees, float rollZDegrees) =>
        Quaternion.CreateFromYawPitchRoll(Radians(yawYDegrees), Radians(pitchXDegrees), Radians(rollZDegrees));

    public static Quaternion AboutX(float degrees) => Quaternion.CreateFromAxisAngle(Vector3.UnitX, Radians(degrees));

    public static Quaternion AboutY(float degrees) => Quaternion.CreateFromAxisAngle(Vector3.UnitY, Radians(degrees));

    public static Quaternion AboutZ(float degrees) => Quaternion.CreateFromAxisAngle(Vector3.UnitZ, Radians(degrees));

    /// <summary>Reflects an orientation across the YZ plane (matching <see cref="ISdfShape.MirroredX"/>).</summary>
    public static Quaternion MirrorX(Quaternion rotation) => new(rotation.X, -rotation.Y, -rotation.Z, rotation.W);

    /// <summary>The rotation that turns local +Y onto <paramref name="direction"/>: how long parts are aimed.</summary>
    public static Quaternion AimY(Vector3 direction)
    {
        if (direction.LengthSquared() < 1e-12f)
        {
            return Quaternion.Identity;
        }

        Vector3 to = Vector3.Normalize(direction);
        float cosine = Vector3.Dot(Vector3.UnitY, to);
        if (cosine > 0.9999f)
        {
            return Quaternion.Identity;
        }

        if (cosine < -0.9999f)
        {
            return Quaternion.CreateFromAxisAngle(Vector3.UnitX, MathF.PI);
        }

        Vector3 axis = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, to));
        return Quaternion.CreateFromAxisAngle(axis, MathF.Acos(cosine));
    }

    /// <summary>The turn about +Y that points local +Z along <paramref name="direction"/>'s footprint on the ground: a foot, a boot.</summary>
    public static Quaternion Heading(Vector3 direction) => AboutY(MathF.Atan2(direction.X, direction.Z) * (180f / MathF.PI));

    /// <summary>
    /// The rotation that turns local +Y onto <paramref name="along"/> and local +Z as close to <paramref name="facing"/>
    /// as that allows: a blade or a gun stock aimed along its length but shown flat to the viewer instead of edge-on.
    /// </summary>
    public static Quaternion Broadside(Vector3 along, Vector3 facing)
    {
        Vector3 y = Vector3.Normalize(along);
        Vector3 z = facing - (Vector3.Dot(facing, y) * y);
        if (z.LengthSquared() < 1e-8f)
        {
            return AimY(along);
        }

        z = Vector3.Normalize(z);
        Vector3 x = Vector3.Cross(y, z);
        var basis = new Matrix4x4(x.X, x.Y, x.Z, 0f, y.X, y.Y, y.Z, 0f, z.X, z.Y, z.Z, 0f, 0f, 0f, 0f, 1f);
        return Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(basis));
    }

    private static float Radians(float degrees) => degrees * (MathF.PI / 180f);
}
