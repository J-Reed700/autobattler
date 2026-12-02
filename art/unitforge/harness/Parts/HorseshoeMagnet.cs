using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A giant horseshoe electromagnet laid out in a head-aligned viewer frame behind the upper back and arching over the
/// shoulders so its steel poles frame the head symmetrically and aim toward the viewer. Solid coil drums wrap the arms
/// behind the pole tips; options add armoured coil collars for an elite and a centred vertical vector crest fin rising
/// from the arch crown for a champion.
/// </summary>
public sealed record HorseshoeMagnet : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>Height of the back pylon base in bind space.</summary>
    public float MountY { get; init; } = 1.4f;

    /// <summary>Distance behind the head's centreline along the camera sightline.</summary>
    public float Behind { get; init; } = 0.22f;

    /// <summary>Half-width between the two magnet arms, in metres.</summary>
    public float HalfWidth { get; init; } = 0.37f;

    /// <summary>Height of the arch crown above the mount point.</summary>
    public float ArchHeight { get; init; } = 0.54f;

    /// <summary>Radius of the magnet bar's cross-section.</summary>
    public float BarRadius { get; init; } = 0.062f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Pole { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Coil { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional armoured coil collars behind the orange windings, for an elite.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>Height of the swept vector crest fin rising from the top of the arch, when > 0.</summary>
    public float Crest { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = CenteredFrame(u);
        u.Rigid(Bone, Box(MaterialSlot.Gunmetal, 0.18f, 0.22f, 0.1f, 0.014f), At(0f, -0.02f, 0.03f) * frame);
        foreach (float s in new[] { -1f, 1f })
        {
            u.Rigid(Bone, Tube(MaterialSlot.Gunmetal, [new(s * 0.06f, 0.04f, 0.02f),
                new(s * HalfWidth * 0.72f, ArchHeight * 0.82f, -0.03f)], 0.042f, 8), frame);
        }
        u.Rigid(Bone, Tube(Body, BuildArchPoints(), BarRadius, 12), frame);
        foreach (float side in new[] { -1f, 1f }) AttachPoleAndCoil(u, frame, side);
        if (Crest > 0f) AttachCrest(u, frame);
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

    private Vector3[] BuildArchPoints()
    {
        float w = HalfWidth, h = ArchHeight;
        return
        [
            new(-w, 0.3f, 0.11f), new(-w, 0.39f, 0.04f), new(-w * 0.86f, h * 0.82f, -0.02f),
            new(-w * 0.45f, h * 0.98f, -0.04f), new(0f, h, -0.04f),
            new(w * 0.45f, h * 0.98f, -0.04f), new(w * 0.86f, h * 0.82f, -0.02f),
            new(w, 0.39f, 0.04f), new(w, 0.3f, 0.11f),
        ];
    }

    private void AttachPoleAndCoil(UnitBuild u, Matrix4x4 frame, float side)
    {
        float w = HalfWidth;
        Matrix4x4 arm = Rot(24f, 0f, 0f) * At(side * w, 0.35f, 0.08f) * frame;
        u.Rigid(Bone, Cyl(Coil, BarRadius * 1.24f, 0.09f, 12), Rot(90f, 0f, 0f) * At(0f, 0.03f, -0.01f) * arm);
        if (Shroud is { } shroud)
        {
            u.Rigid(Bone, Cyl(shroud, BarRadius * 1.38f, 0.06f, 12), Rot(90f, 0f, 0f) * At(0f, 0.06f, -0.08f) * arm);
        }
        Matrix4x4 pole = At(0f, -0.01f, 0.1f) * arm;
        u.Rigid(Bone, Box(Pole, BarRadius * 2.02f, BarRadius * 2.02f, 0.13f, 0.014f), pole);
        u.Rigid(Bone, Box(Glow, BarRadius * 1.42f, BarRadius * 1.42f, 0.026f, 0.004f), At(0f, 0f, 0.062f) * pole);
    }

    private void AttachCrest(UnitBuild u, Matrix4x4 frame)
    {
        float c = Crest;
        Vector2[] fin = [V(-0.095f, -0.03f), V(0.095f, -0.03f), V(0.05f, c), V(0f, c + 0.04f), V(-0.05f, c)];
        Vector2[] stripe = [V(-0.035f, 0.01f), V(0.035f, 0.01f), V(0.02f, c - 0.02f), V(0f, c + 0.015f), V(-0.02f,
            c - 0.02f)];
        Matrix4x4 pose = At(0f, ArchHeight + 0.04f, -0.04f) * frame;
        u.Rigid(Bone, Slab(Body, 0.042f, 0.008f, fin), pose);
        u.Rigid(Bone, Slab(Coil, 0.046f, 0.005f, stripe), pose);
    }
}
