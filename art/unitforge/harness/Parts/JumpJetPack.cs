using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A jump-jet pack clamped low on the back: a broad casing standing upright in the unit's stance, and a bell nozzle
/// angled down and out from each end of it, a glowing core in each mouth. A <see cref="Rise"/> stands each nozzle's pod
/// up over the shoulder, so the pair shows from the front. The pair is mirrored, so the pack reads level from the
/// front. <see cref="Housing"/> sleeves each nozzle in a plate and <see cref="Flare"/> lights a burst of flame under
/// it.
/// </summary>
public sealed record JumpJetPack : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The middle of the casing, in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.27f, -0.2f);

    /// <summary>The casing's width, height and depth.</summary>
    public Vector3 Size { get; init; } = new(0.34f, 0.2f, 0.1f);

    /// <summary>How far each nozzle bows out from straight down, in degrees.</summary>
    public float Splay { get; init; } = 24f;

    /// <summary>
    /// How far each nozzle's housing stands up above the casing, so the pods show over the shoulders.
    /// </summary>
    public float Rise { get; init; }

    /// <summary>The nozzle's length from the casing to its mouth.</summary>
    public float Length { get; init; } = 0.24f;

    public MaterialSlot Casing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Nozzle { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>A plate sleeved over each nozzle's neck, when set.</summary>
    public MaterialSlot? Housing { get; init; }

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>A burst of flame of this length under each mouth, when set.</summary>
    public float Flare { get; init; }

    /// <summary>Squares the pack in the viewer's picture plane so twin pods project symmetrically on screen.</summary>
    public bool SquareToViewer { get; init; }

    /// <summary>
    /// Replaces the top thruster intake caps with a non-emissive or muted slot when set (default uses Core).
    /// </summary>
    public MaterialSlot? Cap { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = SquareToViewer
            ? ViewerFrame.On(u, Bone, Mount with { Z = 0f }, -Mount.Z)
            : LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Vector3.UnitY);
        u.Rigid(Bone, Box(Casing, Size.X, Size.Y, Size.Z, 0.014f), frame);
        u.Rigid(Bone, Box(Nozzle, Size.X * 0.7f, 0.04f, Size.Z * 1.2f, 0.006f), At(0, Size.Y * 0.5f, 0) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 jet = Rot(0, 0, side * Splay) * At(side * Size.X * 0.34f, -Size.Y * 0.4f, -0.015f) * frame;
            u.Rigid(Bone, Tube(Nozzle, [new(0, Rise, 0), new(0, 0.04f, 0), new(0, -Length * 0.5f, 0), new(0, -Length,
                0)], [0.05f, 0.04f, 0.036f, 0.062f], 10), jet);
            u.Rigid(Bone, Cyl(Core, 0.044f, 0.012f, 10), At(0, -Length - 0.004f, 0) * jet);
            if (Rise > 0f) u.Rigid(Bone, Cyl(Cap ?? Core, 0.04f, 0.014f, 10), At(0, Rise + 0.004f, 0) * jet);
            if (Housing is { } plate) u.Rigid(Bone, Cyl(plate, 0.056f, 0.09f, 8), At(0, -0.05f, 0) * jet);
            if (Flare > 0f) u.Rigid(Bone, Spike(Core, 0.04f, Flare, 8), Rot(0, 0, 180) * At(0, -Length - 0.01f,
                0) * jet);
        }
    }
}
