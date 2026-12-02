using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall faceted siphon tank carried upright on the back: white plate caps at top and bottom, a dark glass upper
/// chamber over a glowing crystal liquid column two-thirds full, and shoulder straps over the chest. Optional brass
/// cage bars and pressure manifold reinforce the tank on an elite unit.
/// </summary>
public sealed record SiphonTank : IPart
{
    private const int Sides = 12;

    public string Bone { get; init; } = "spine.003";

    /// <summary>Where the tank's back rests against the spine, in <see cref="Bone"/>'s bind space.</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.36f, -0.17f);

    /// <summary>The tank's radius and total height between caps.</summary>
    public float Radius { get; init; } = 0.14f;

    public float Height { get; init; } = 0.74f;

    /// <summary>How far the tank's foot sits below <see cref="Mount"/>.</summary>
    public float Drop { get; init; } = 0.21f;

    /// <summary>Degrees the tank leans forward with the wearer's hunch.</summary>
    public float Lean { get; init; } = 5f;

    public MaterialSlot Cap { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Glass { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot FrameSlot { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Fluid { get; init; } = MaterialSlot.Crystal;

    public MaterialSlot Straps { get; init; } = MaterialSlot.Hide;

    /// <summary>Four protruding vertical cage bars and collar ring when set, for an armored elite tank.</summary>
    public MaterialSlot? Cage { get; init; }

    /// <summary>Where the ribbed siphon hose leaves the lower-right side of the tank, in the unit's stance.</summary>
    public Vector3 Outlet(UnitBuild u) =>
        Vector3.Transform(new Vector3(-Radius * 0.96f, 0.08f, Radius * 0.25f), Frame(u));

    /// <summary>Top centre of the tank in the unit's stance, for crowning halos above the tank.</summary>
    public Vector3 Top(UnitBuild u) => Vector3.Transform(new Vector3(0f, Height + 0.06f, 0f), Frame(u));

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = Frame(u);
        Matrix4x4 at = StanceSpace.Unposed(u, Bone, frame);
        float capH = 0.08f, bodyH = Height - (2f * capH), fillH = bodyH * 0.66f, facing = Faceted.Viewer;
        u.Rigid(Bone, Prism(Cap, Radius * 1.12f, 0f, capH, 0.012f, facing), at);
        u.Rigid(Bone, CapLid(Cap, Radius * 1.12f, Height - capH, Height, facing), at);
        u.Rigid(Bone, Prism(FrameSlot, Radius * 0.44f, Height + 0.01f, Height + 0.055f, 0.008f, facing), at);
        u.Rigid(Bone, Prism(Fluid, Radius * 0.94f, capH, capH + fillH, 0.004f, facing), at);
        u.Rigid(Bone, Prism(Glass, Radius * 0.94f, capH + fillH, Height - capH, 0.004f, facing), at);
        u.Rigid(Bone, Faceted.Band(FrameSlot, Sides, facing, Radius * 0.92f, Radius * 1.04f, capH + fillH - 0.012f,
            capH + fillH + 0.012f), at);
        if (Cage is { } cage) AttachCage(u, at, cage, capH, facing);
        AttachStraps(u, at);
    }

    private static Shape Prism(MaterialSlot slot, float r, float y0, float y1, float b, float facing) =>
        Faceted.Solid(slot, Sides, facing, V(0, y0), V(r - b, y0), V(r, y0 + b), V(r, y1 - b), V(r - b, y1), V(0, y1));

    private static Shape CapLid(MaterialSlot slot, float r, float y0, float y1, float facing) =>
        Faceted.Solid(slot, Sides, facing, V(0, y0), V(r - 0.012f, y0), V(r, y0 + 0.012f), V(r, y1 - 0.014f),
            V(r - 0.014f, y1), V(r * 0.4f, y1 + 0.035f), V(0, y1 + 0.035f));

    private void AttachCage(UnitBuild u, Matrix4x4 at, MaterialSlot cage, float capH, float facing)
    {
        float barR = Radius * 1.14f;
        foreach (float deg in new[] { 30f, 150f, 210f, 330f })
        {
            float a = deg * MathF.PI / 180f;
            Vector3 p0 = new(barR * MathF.Cos(a), capH * 0.6f, barR * MathF.Sin(a));
            Vector3 p1 = p0 with { Y = Height - (capH * 0.6f) };
            u.Rigid(Bone, Tube(cage, [p0, p1], 0.02f, 6), at);
        }
        u.Rigid(Bone, Faceted.Band(cage, Sides, facing, Radius * 1.02f, Radius * 1.18f, (Height * 0.5f) - 0.02f,
            (Height * 0.5f) + 0.02f), at);
        u.Rigid(Bone, Prism(cage, Radius * 0.66f, Height + 0.01f, Height + 0.06f, 0.008f, facing), at);
    }

    private void AttachStraps(UnitBuild u, Matrix4x4 at)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] strap =
            [
                Vector3.Transform(new Vector3(s * 0.08f, Height * 0.34f, Radius * 0.85f), at),
                new(s * 0.085f, 1.4f, -0.05f),
                new(s * 0.09f, 1.38f, 0.04f),
                new(s * 0.09f, 1.31f, 0.12f),
            ];
            u.Rigid(Bone, Tube(Straps, strap, 0.014f, 6, 0.45f), Id);
        }
    }

    private Matrix4x4 Frame(UnitBuild u)
    {
        Matrix4x4 chest = StanceSpace.Of(u, Bone);
        Vector3 ahead = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, chest) with { Y = 0f });
        float tilt = Lean * MathF.PI / 180f;
        Vector3 up = (Vector3.UnitY * MathF.Cos(tilt)) + (ahead * MathF.Sin(tilt));
        Vector3 front = Vector3.Normalize(ahead - (up * Vector3.Dot(ahead, up)));
        Vector3 side = Vector3.Cross(up, front);
        Vector3 foot = Vector3.Transform(Mount, chest) - (front * (Radius + 0.04f)) - (up * Drop);
        return new Matrix4x4(
            side.X, side.Y, side.Z, 0f,
            up.X, up.Y, up.Z, 0f,
            front.X, front.Y, front.Z, 0f,
            foot.X, foot.Y, foot.Z, 1f);
    }
}
