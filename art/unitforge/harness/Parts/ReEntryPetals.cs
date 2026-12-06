using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Four ablative re-entry heat-shield petals laid out in a head-aligned viewer frame behind the shoulders like an
/// opened drop pod: two upper petals flaring up and out around an open central sky gap for the helm and crest, and
/// two lower petals flaring out clear of the pauldrons. Each petal shows a steel outer shell, an ablative glowing
/// leading edge, and optional inner crimson layering with a central structural rib for an elite.
/// </summary>
public sealed record ReEntryPetals : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>Height of the petal hub in bind space.</summary>
    public float MountY { get; init; } = 1.36f;

    /// <summary>Distance behind the head's centreline along the camera sightline.</summary>
    public float Behind { get; init; } = 0.24f;

    /// <summary>Length of each petal from the hub to its tip.</summary>
    public float Length { get; init; } = 0.64f;

    /// <summary>Half-width of each petal at its widest flare.</summary>
    public float Width { get; init; } = 0.145f;

    /// <summary>Adds a second inner crimson layer and structural rib to each petal, for an elite.</summary>
    public bool Layered { get; init; }

    public MaterialSlot Outer { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Inner { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Rib { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Edge { get; init; } = MaterialSlot.Lava;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 hub = CenteredFrame(u);
        u.Rigid(Bone, Cyl(MaterialSlot.Gunmetal, 0.055f, 0.06f, 12).Moved(Rot(90f, 0f, 0f)),
            At(0f, -0.04f, 0f) * hub);
        foreach (float side in new[] { -1f, 1f })
        {
            AttachPetal(u, hub, side, angle: side * 48f, yOff: 0.02f, len: Length, rootX: 0.21f);
            AttachPetal(u, hub, side, angle: side * 116f, yOff: -0.05f, len: Length * 0.88f, rootX: 0.22f);
        }
    }

    private Matrix4x4 CenteredFrame(UnitBuild u)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 head = StanceSpace.Posed(u, "head", new Vector3(0f, 1.7f, 0f));
        float y = StanceSpace.Posed(u, Bone, new Vector3(0f, MountY, 0f)).Y;
        Vector3 origin = new Vector3(head.X, y, head.Z) - (toward * Behind);
        var world = new Matrix4x4(across.X, across.Y, across.Z, 0, 0, 1, 0, 0,
            toward.X, toward.Y, toward.Z, 0, origin.X, origin.Y, origin.Z, 1);
        return StanceSpace.Unposed(u, Bone, world);
    }

    private void AttachPetal(UnitBuild u, Matrix4x4 hub, float side, float angle, float yOff, float len, float rootX)
    {
        float w = Width;
        Vector2[] shell = [V(-w * 0.42f, 0.06f), V(w * 0.42f, 0.06f), V(w, len * 0.68f), V(w * 0.58f, len),
            V(-w * 0.58f, len), V(-w, len * 0.68f)];
        Matrix4x4 pose = Rot(0f, 0f, -angle) * At(side * rootX, yOff, -0.02f) * hub;
        u.Rigid(Bone, Shape.BladeSlab(Outer, shell, 0.024f), pose);
        Vector2[] glow = [V(-w * 0.52f, len * 0.9f), V(w * 0.52f, len * 0.9f), V(w * 0.58f, len + 0.015f),
            V(-w * 0.58f, len + 0.015f)];
        u.Rigid(Bone, Shape.BladeSlab(Edge, glow, 0.026f), pose);
        if (!Layered) return;
        Vector2[] liner = [V(-w * 0.3f, 0.1f), V(w * 0.3f, 0.1f), V(w * 0.72f, len * 0.66f),
            V(w * 0.42f, len * 0.86f), V(-w * 0.42f, len * 0.86f), V(-w * 0.72f, len * 0.66f)];
        u.Rigid(Bone, Shape.Inlay(Inner, liner, 0.026f), pose);
        u.Rigid(Bone, Box(Rib, 0.032f, len * 0.72f, 0.022f, 0.004f), At(0f, len * 0.46f, 0.018f) * pose);
    }
}
