using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A cradle of prongs on a structure's top: a flared n-gon cup on the shaft, and straight flat blades springing from its
/// rim, leaning a little outward and tapering to a point, like tines holding up what the structure projects. The first
/// prong reaches along <see cref="Lead"/> and the rest follow evenly round. With <see cref="Emitter"/> each tine ends
/// blunt in a glowing knob instead, so what it holds reads as projected from the tips rather than resting on them, and
/// <see cref="Lens"/> sets an emitter face into the top of the cup, which lights it where the shadow of what it holds
/// would otherwise turn it into the dark mouth of a bucket.
/// </summary>
public sealed record ProngCradle : IPart
{
    private const string Bone = "crown";

    private const int Sides = 6;

    /// <summary>Which way one of the cup's faces looks across the ground (degrees from +X toward +Z).</summary>
    private static float Facing => Faceted.Viewer;

    public int Prongs { get; init; } = 3;

    /// <summary>Which way the first prong reaches across the ground; by default straight away from the viewer, so the others flank the front.</summary>
    public float Lead { get; init; } = Faceted.Viewer + 180f;

    /// <summary>The cup's foot: its circumradius where it meets the shaft, and its height.</summary>
    public required Vector2 Neck { get; init; }

    /// <summary>The cup's rim, where the prongs spring from: its circumradius and height.</summary>
    public required Vector2 Rim { get; init; }

    /// <summary>How far each prong's tip leans out past its root, and how high it rises above the rim.</summary>
    public required Vector2 Reach { get; init; }

    /// <summary>Each prong's width at its root; it tapers to a point.</summary>
    public float Width { get; init; } = 0.06f;

    /// <summary>Each prong's thickness, across its spoke.</summary>
    public float Depth { get; init; } = 0.04f;

    public MaterialSlot Cup { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The emitter face set into the top of the cup, or none.</summary>
    public MaterialSlot? Lens { get; init; }

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>The knob of light each tine ends in, or none (pointed tines).</summary>
    public MaterialSlot? Emitter { get; init; }

    public void Attach(UnitBuild u)
    {
        float lip = MathF.Min(0.05f, (Rim.Y - Neck.Y) * 0.4f);
        u.Rigid(Bone, Faceted.Solid(Cup, Sides, Facing, V(0, Neck.Y), V(Neck.X, Neck.Y), V(Rim.X, Rim.Y - lip), V(Rim.X, Rim.Y), V(0, Rim.Y)), Id);
        u.Rigid(Bone, Faceted.Band(Metal, Sides, Facing, Rim.X - 0.012f, Rim.X + 0.006f, Rim.Y - lip, Rim.Y), Id);
        if (Lens is MaterialSlot lens) u.Rigid(Bone, Faceted.Slab(lens, Sides, Facing, Rim.X - 0.03f, Rim.Y - 0.01f, Rim.Y + 0.006f), Id);
        float tip = Emitter is null ? 0.006f : Width * 0.55f;
        Shape prong = Slab(Metal, Depth, Depth * 0.3f, Outline([V(0, 0), Reach * 0.78f, Reach], [Width, Width * 0.8f, tip]));
        for (int k = 0; k < Prongs; k++)
        {
            float a = (Lead + (360f * k / Prongs)) * MathF.PI / 180f;
            Vector3 spoke = new(MathF.Cos(a), 0, MathF.Sin(a)), root = (spoke * (Rim.X - Width)) + new Vector3(0, Rim.Y - (Width * 0.5f), 0);
            u.Rigid(Bone, prong, Matrix4x4.CreateRotationY(MathF.Atan2(-spoke.Z, spoke.X)) * At(root));
            if (Emitter is MaterialSlot light) u.Rigid(Bone, Ball(light, Width * 0.5f, 8), At(root + (spoke * Reach.X) + new Vector3(0, Reach.Y, 0)));
        }
    }

    /// <summary>A polyline thickened into a closed outline, with mitred bends: <paramref name="width"/> gives its width at each point.</summary>
    private static Vector2[] Outline(Vector2[] line, float[] width)
    {
        int n = line.Length;
        var left = new Vector2[n];
        var right = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            Vector2 back = Vector2.Normalize(line[Math.Max(i, 1)] - line[Math.Max(i, 1) - 1]);
            Vector2 ahead = Vector2.Normalize(line[Math.Min(i + 1, n - 1)] - line[Math.Min(i + 1, n - 1) - 1]);
            Vector2 normal = Vector2.Normalize(new Vector2(-back.Y - ahead.Y, back.X + ahead.X));
            float reach = width[i] * 0.5f / Vector2.Dot(normal, new Vector2(-back.Y, back.X));
            left[i] = line[i] + (normal * reach);
            right[i] = line[i] - (normal * reach);
        }
        return [.. left, .. right.Reverse()];
    }
}
