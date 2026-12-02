using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A banner hung on a pole like a back standard: a crossbar standing out square from the pole at <see cref="Hang"/>
/// toward the unit's left, capped with a ball finial, and a tall cloth hanging from it a little out from the pole, its foot cut into
/// a swallowtail so it reads as cloth rather than a board, a hex charge on its face. It leans with the pole and faces the
/// unit's front, so the viewer sees its face. A war banner on a back mast, a standard on a spear, a pennant on a tent pole.
/// </summary>
public sealed record PoleBanner : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>Where the crossbar meets the pole, in the bone's bind space.</summary>
    public Vector3 Hang { get; init; }

    /// <summary>The pole's direction in the unit's stance; the banner hangs down along it.</summary>
    public Vector3 Lean { get; init; } = Vector3.UnitY;

    /// <summary>How far out along the crossbar the cloth starts: clear of the rings and collars round the pole.</summary>
    public float Clear { get; init; } = 0.1f;

    /// <summary>The cloth's width, from <see cref="Clear"/> out.</summary>
    public float Width { get; init; } = 0.2f;

    public float Height { get; init; } = 0.34f;

    public MaterialSlot Cloth { get; init; } = MaterialSlot.Cloth;

    /// <summary>The crossbar, its finial and the cloth's hem.</summary>
    public MaterialSlot Bar { get; init; } = MaterialSlot.Trim;

    /// <summary>The hex charge on the cloth, when set.</summary>
    public MaterialSlot? Charge { get; init; } = MaterialSlot.Plate;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Hang, Vector3.UnitZ, Lean);
        float a = Clear, b = Clear + Width, h = Height, notch = h * 0.16f;
        Vector2[] cloth = [V(a, 0f), V(b, 0f), V(b, -h), V((a + b) / 2, -h + notch), V(a, -h)];
        u.Rigid(Bone, Slab(Cloth, 0.012f, 0.004f, cloth), At(0, -0.012f, 0) * frame);
        u.Rigid(Bone, Tube(Bar, [new(0f, 0f, 0f), new(b + 0.02f, 0f, 0f)], 0.012f, 8), frame);
        u.Rigid(Bone, Ball(Bar, 0.02f, 8), At(b + 0.03f, 0f, 0f) * frame);
        if (Charge is { } charge) u.Rigid(Bone, Slab(charge, 0.006f, 0.002f, Polygons.Regular(6, Width * 0.3f)), At((a + b) / 2, -h * 0.42f, 0.008f) * frame);
    }
}
