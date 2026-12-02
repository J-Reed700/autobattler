using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy piston-driven pile-driver ram horn projecting forward along +Z from a beast or mech brow/snout:
/// an armoured mounting collar, an exposed hydraulic cylinder and twin side piston rods, and a flared steel striker
/// hammer head with a glowing impact face. <see cref="Sleeved"/> adds an armoured barrel sleeve for elite ranks;
/// <see cref="Gilded"/> adds an orange-gold hazard trim band and reinforced striker cap for champion ranks.
/// </summary>
public sealed record PileDriverHorn : IPart
{
    /// <summary>Head bone the ram horn mounts onto.</summary>
    public string Bone { get; init; } = "head";

    /// <summary>Mounting root on the brow/snout in <see cref="Bone"/>'s bind space.</summary>
    public Vector3 Root { get; init; } = new(0f, 0.99f, 0.84f);

    /// <summary>
    /// Forward pitch angle in degrees (positive pitches slightly downward/forward, negative lifts up).
    /// </summary>
    public float Pitch { get; init; } = -14f;

    /// <summary>Total ram projection length from <see cref="Root"/> to the striker face, in metres.</summary>
    public float Length { get; init; } = 0.48f;

    /// <summary>Overall scale multiplier for the striker head.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Steel ram barrel and striker head material.</summary>
    public MaterialSlot Steel { get; init; } = MaterialSlot.Plate;

    /// <summary>Hydraulic piston rods and rear cylinder housing.</summary>
    public MaterialSlot Piston { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Optional armoured barrel sleeve (elite/champion upgrade).</summary>
    public MaterialSlot? Sleeved { get; init; }

    /// <summary>Glowing impact striker face material.</summary>
    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional trim stripe / collar accent (champion upgrade).</summary>
    public MaterialSlot? Gilded { get; init; }

    public void Attach(UnitBuild u)
    {
        float s = Size, len = Length;
        Matrix4x4 frame = Rot(90f + Pitch, 0f, 0f) * At(Root);

        // Mounting collar + hydraulic rear cylinder + central ram shaft.
        u.Rigid(Bone, Cyl(Piston, 0.088f * s, 0.14f, 12), At(0f, 0.03f, 0f) * frame);
        u.Rigid(Bone, Cyl(Steel, 0.048f * s, len * 0.85f, 10), At(0f, len * 0.45f, 0f) * frame);

        // Twin exposed side piston rods flanking the central ram shaft.
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Bone, Cyl(Piston, 0.018f * s, len * 0.72f, 8),
                At(side * 0.068f * s, len * 0.38f, 0f) * frame);
        }

        if (Sleeved is { } sleeve)
        {
            u.Rigid(Bone, Cyl(sleeve, 0.092f * s, len * 0.48f, 12, 0.012f), At(0f, len * 0.34f, 0f) * frame);
        }

        // Heavy striker hammer head + glowing impact face.
        Matrix4x4 head = At(0f, len, 0f) * frame;
        u.Rigid(Bone, Cyl(Steel, 0.118f * s, 0.13f * s, 12, 0.016f), head);
        u.Rigid(Bone, Cyl(Glow, 0.095f * s, 0.028f * s, 12), At(0f, 0.068f * s, 0f) * head);
        if (Gilded is { } trim)
        {
            u.Rigid(Bone, Cyl(trim, 0.126f * s, 0.04f * s, 12), At(0f, -0.02f * s, 0f) * head);
        }
    }
}
