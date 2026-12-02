using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An imposing Ossuary bone-and-chitin closed helm: a tapered carapace dome pulled down over the entire head with
/// flared chitin cheek-plates closing the lower face, a scowling brow ridge, and a deep dark visor recess across the
/// eyes. Contains no mouth, nose, or breathing holes; pair with <see cref="Faces.BoneVisor"/> pinned to
/// <see cref="Visor"/> for a crisp glowing visor line that renders identically at every tier.
/// </summary>
public sealed record BoneHelm : IPart
{
    private static readonly Vector2 Plan = new(0.98f, 1.16f);
    private const float Back = 0.003f;
    private const float EyeY = 1.692f;
    private const float JawY = 1.545f;

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Carapace { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Recess { get; init; } = MaterialSlot.Abyss;

    /// <summary>Outward flare of the lower cheek-plates below the visor.</summary>
    public float Flare { get; init; } = 0.14f;

    /// <summary>Whether a raised chitinous dorsal crest runs from the brow over the crown.</summary>
    public bool Crest { get; init; } = true;

    /// <summary>Bind-space centre of the dark visor recess where <see cref="Faces.BoneVisor"/> pins.</summary>
    public static Vector3 Visor => new(0, EyeY + 0.008f, Back + (0.102f * Plan.Y) + 0.004f);

    public void Attach(UnitBuild u)
    {
        Matrix4x4 axis = At(0, 0, Back);
        Vector2[] wall = Profile();
        Seat.Rigid(u, Shape.Lathe(Carapace, wall, 22, smoothProfile: true, radii: Plan), axis);
        Seat.Rigid(u, Tube(Trim, [new(0, 1.48f, -0.015f), new(0, 1.57f, -0.005f)], 0.072f, 10), Id);
        Seat.Rigid(u, Shell(Recess, [V(Radius(wall, EyeY - 0.014f) + 0.007f, EyeY - 0.014f), V(Radius(wall,
            EyeY + 0.030f) + 0.007f, EyeY + 0.030f)], 0.022f, 114f, Plan, 90f, 18), axis);
        Brow(u);
        if (Crest) DorsalCrest(u, wall);
    }

    /// <summary>Scowling V-dipped chitin brow ridge framing the top of the dark visor recess.</summary>
    private void Brow(UnitBuild u)
    {
        Vector3[] ridge =
        [
            new(-0.092f, EyeY + 0.044f, 0.042f),
            new(-0.048f, EyeY + 0.038f, 0.102f),
            new(0f, EyeY + 0.026f, 0.124f),
            new(0.048f, EyeY + 0.038f, 0.102f),
            new(0.092f, EyeY + 0.044f, 0.042f),
        ];
        Seat.Rigid(u, Tube(Trim, ridge, 0.015f, 6), Id);
    }

    /// <summary>Low chitinous dorsal ridge sweeping from the brow over the crown.</summary>
    private void DorsalCrest(UnitBuild u, Vector2[] wall)
    {
        float[] ys = [EyeY + 0.045f, 1.78f, 1.825f, 1.85f];
        Vector3[] path = [.. ys.Select(y => new Vector3(0, y, Back + (Radius(wall, y) * Plan.Y) + 0.004f))];
        Seat.Rigid(u, Tube(Trim, path, [0.014f, 0.013f, 0.011f, 0.008f], 6, 0.6f, Vector3.UnitZ), Id);
    }

    private Vector2[] Profile() =>
    [
        V(0.106f * (1f + Flare), JawY),
        V(0.104f * (1f + (Flare * 0.55f)), 1.595f),
        V(0.104f, 1.655f),
        V(0.104f, 1.725f),
        V(0.096f, 1.785f),
        V(0.078f, 1.825f),
        V(0.046f, 1.848f),
        V(0f, 1.856f),
    ];

    private static float Radius(Vector2[] wall, float y)
    {
        int k = Math.Clamp(Array.FindIndex(wall, p => p.Y > y), 1, wall.Length - 1);
        Vector2 a = wall[k - 1], b = wall[k];
        return float.Lerp(a.X, b.X, Math.Clamp((y - a.Y) / (b.Y - a.Y), 0f, 1f));
    }
}
