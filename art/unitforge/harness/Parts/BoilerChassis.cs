using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy iron boiler drum for a radial walker: a cylindrical hull with brass top and bottom collars, a
/// domed top cap, three glowing vertical heat vents on the viewer-facing flank, and optional bolted side
/// armour plates for higher tiers.
/// </summary>
public sealed record BoilerChassis : IPart
{
    /// <summary>The chassis bone on the walker rig.</summary>
    public string Bone { get; init; } = "body";

    /// <summary>Bottom height of the boiler drum.</summary>
    public float From { get; init; } = 0.48f;

    /// <summary>Top height of the boiler drum.</summary>
    public float To { get; init; } = 1.06f;

    /// <summary>Outer radius of the boiler cylinder.</summary>
    public float Radius { get; init; } = 0.27f;

    /// <summary>Optional curved side armour plates bolted to the hull for elite tiers.</summary>
    public MaterialSlot? ArmorPlates { get; init; }

    /// <summary>The main boiler hull.</summary>
    public MaterialSlot Hull { get; init; } = MaterialSlot.Plate;

    /// <summary>The top/bottom bands and rivet collars.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing heat vents.</summary>
    public MaterialSlot Vents { get; init; } = MaterialSlot.Lava;

    /// <summary>The dark vent recesses.</summary>
    public MaterialSlot Recess { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        float h = To - From, mid = (From + To) * 0.5f;
        u.Rigid(Bone, Cyl(Hull, Radius, h, 20), At(0f, mid, 0f));
        u.Rigid(Bone, Cyl(Trim, Radius * 1.06f, 0.055f, 20), At(0f, From + 0.04f, 0f));
        u.Rigid(Bone, Cyl(Trim, Radius * 1.06f, 0.055f, 20), At(0f, To - 0.03f, 0f));
        u.Rigid(Bone, Dome(Hull, Radius * 0.98f, 0.09f, seg: 20), At(0f, To - 0.015f, 0f));
        AttachVents(u, mid, h);
        if (ArmorPlates is not { } plate) return;
        float front = Faceted.Viewer;
        foreach (float angle in new[] { front + 65f, front - 65f })
        {
            u.Rigid(Bone, Shell(plate, [V(Radius + 0.014f, From + 0.08f), V(Radius + 0.02f, To - 0.08f)],
                0.022f, 75f, null, angle, 12), Id);
        }
    }

    private void AttachVents(UnitBuild u, float mid, float h)
    {
        float front = Faceted.Viewer * MathF.PI / 180f;
        float ventH = h * 0.42f;
        foreach (float delta in new[] { -0.34f, 0f, 0.34f })
        {
            float a = front + delta;
            Vector3 dir = new(MathF.Cos(a), 0f, MathF.Sin(a));
            Matrix4x4 at = Matrix4x4.CreateRotationY(MathF.Atan2(dir.X, dir.Z))
                * At(dir * (Radius + 0.004f) + new Vector3(0f, mid, 0f));
            u.Rigid(Bone, Box(Recess, 0.046f, ventH + 0.024f, 0.022f, 0.005f), at);
            u.Rigid(Bone, Box(Vents, 0.026f, ventH, 0.028f, 0.004f), At(0f, 0f, 0.004f) * at);
        }
    }
}
