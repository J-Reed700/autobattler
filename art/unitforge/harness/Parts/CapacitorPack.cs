using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A finned capacitor pack strapped across the back: a bevelled casing standing upright in the unit's stance, a stack
/// of vent fins sticking out to either side of it like heat sinks, a glowing seam down its middle and an armoured cap.
/// The fins are mirrored, so the pack reads level from the front. <see cref="Armour"/> bolts a plate over each flank
/// and a second tier of fins on, for a bigger pack.
/// </summary>
public sealed record CapacitorPack : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>The middle of the casing, in the bone's bind space.</summary>
    public Vector3 Mount { get; init; } = new(0f, 1.38f, -0.19f);

    /// <summary>The casing's width, height and depth.</summary>
    public Vector3 Size { get; init; } = new(0.3f, 0.34f, 0.12f);

    /// <summary>The vent fins on each side.</summary>
    public int Fins { get; init; } = 3;

    public MaterialSlot Casing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Fin { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Seam { get; init; } = MaterialSlot.Energy;

    /// <summary>A plate bolted over each flank, when set.</summary>
    public MaterialSlot? Armour { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Vector3.UnitY);
        u.Rigid(Bone, Box(Casing, Size.X, Size.Y, Size.Z, 0.016f), frame);
        u.Rigid(Bone, Box(Fin, Size.X * 0.85f, 0.042f, Size.Z * 1.15f, 0.008f), At(0, Size.Y * 0.5f, 0) * frame);
        u.Rigid(Bone, Box(Seam, 0.04f, Size.Y * 0.78f, 0.014f, 0.004f), At(0, 0, Size.Z * 0.5f) * frame);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < Fins; k++)
            {
                float y = Size.Y * (0.36f - (0.72f * k / Math.Max(1, Fins - 1)));
                u.Rigid(Bone, Box(Fin, 0.075f, 0.048f, Size.Z * 1.1f, 0.008f), At(side * ((Size.X / 2f) + 0.025f), y,
                    0) * frame);
            }
            if (Armour is { } plate) u.Rigid(Bone, Box(plate, 0.036f, Size.Y * 1.05f, Size.Z * 1.2f, 0.01f),
                At(side * ((Size.X / 2f) + 0.012f), 0, 0) * frame);
        }
    }
}
