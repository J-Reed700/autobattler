using System.Numerics;

namespace PixelForge.Rendering;

/// <summary>
/// An orthographic camera looking at <see cref="Target"/> from <see cref="YawDegrees"/> around +Y and
/// <see cref="PitchDegrees"/> down from the horizon. Orthographic projection keeps parallel edges
/// parallel, which is what makes 2.5D pixel art read as drawn rather than rendered.
/// <see cref="PixelWorldSize"/> is how many world units one output pixel covers.
/// </summary>
public sealed record OrthoCamera
{
    private const float BackOff = 40f;
    private readonly float _yawDegrees;
    private readonly float _pitchDegrees;
    private Vector3 _forward;
    private Vector3 _right;
    private Vector3 _up;

    public OrthoCamera(Vector3 target, float yawDegrees, float pitchDegrees, float pixelWorldSize, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pixelWorldSize);
        if (!float.IsFinite(pixelWorldSize))
        {
            throw new ArgumentOutOfRangeException(nameof(pixelWorldSize), pixelWorldSize, "Pixel world size must be finite.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Target = target;
        _yawDegrees = yawDegrees;
        _pitchDegrees = pitchDegrees;
        PixelWorldSize = pixelWorldSize;
        Width = width;
        Height = height;
        RefreshBasis();
    }

    public Vector3 Target { get; init; }

    public float YawDegrees
    {
        get => _yawDegrees;
        init
        {
            _yawDegrees = value;
            RefreshBasis();
        }
    }

    public float PitchDegrees
    {
        get => _pitchDegrees;
        init
        {
            _pitchDegrees = value;
            RefreshBasis();
        }
    }

    public float PixelWorldSize { get; init; }

    public int Width { get; init; }

    public int Height { get; init; }

    public Vector3 Forward => _forward;

    public Vector3 Right => _right;

    public Vector3 Up => _up;

    public static float MaxDistance => BackOff * 2f;

    /// <summary>The ray through the centre of pixel (<paramref name="x"/>, <paramref name="y"/>); y grows downward.</summary>
    public (Vector3 Origin, Vector3 Direction) RayFor(int x, int y) => RayForOffset(x + 0.5f, y + 0.5f);

    /// <summary>Projects a world-space point into continuous pixel coordinates and ray depth.</summary>
    public (float X, float Y, float Depth) Project(Vector3 worldPoint)
    {
        Vector3 rel = worldPoint - Target;
        float x = (Vector3.Dot(rel, _right) / PixelWorldSize) + (Width * 0.5f);
        float y = (Height * 0.5f) - (Vector3.Dot(rel, _up) / PixelWorldSize);
        float depth = Vector3.Dot(rel, _forward) + BackOff;
        return (x, y, depth);
    }

    internal (Vector3 Origin, Vector3 Direction) RayForOffset(float sampleX, float sampleY)
    {
        float u = (sampleX - (Width * 0.5f)) * PixelWorldSize;
        float v = ((Height * 0.5f) - sampleY) * PixelWorldSize;
        Vector3 origin = Target + (_right * u) + (_up * v) - (_forward * BackOff);
        return (origin, _forward);
    }

    private void RefreshBasis()
    {
        float yaw = _yawDegrees * (MathF.PI / 180f);
        float pitch = _pitchDegrees * (MathF.PI / 180f);
        _forward = Vector3.Normalize(new Vector3(-MathF.Sin(yaw) * MathF.Cos(pitch), -MathF.Sin(pitch), -MathF.Cos(yaw) * MathF.Cos(pitch)));
        Vector3 cross = Vector3.Cross(_forward, Vector3.UnitY);
        _right = cross.LengthSquared() < 1e-8f
            ? new Vector3(MathF.Cos(yaw), 0f, -MathF.Sin(yaw))
            : Vector3.Normalize(cross);
        _up = Vector3.Cross(_right, _forward);
    }
}
