using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy pneumatic scrap-maul gripped in <see cref="Hand"/> along <see cref="Aim"/>: a distinct leather-wrapped
/// handle held in the fist, a thickened steel shaft rising through a glowing hydraulic piston collar into an oversized
/// scrap-iron maul head banded with hazard stripes and flanked by exposed hydraulic rams. <see cref="Heavy"/> adds a
/// larger head, thicker twin rams and a ram shield for an elite tier; <see cref="Gilt"/> caps the strike face in gold
/// and adds twin exhaust stacks for a champion tier.
/// </summary>
public sealed record ScrapMaul : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the haft runs from the fist, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.35f, 0.92f, 0.15f);

    /// <summary>Roll about the haft in degrees so the maul's strike face leads left.</summary>
    public float Roll { get; init; }

    /// <summary>Total haft length from the fist centre to the maul head.</summary>
    public float Haft { get; init; } = 0.56f;

    /// <summary>Overall scale of the maul head.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Leather grip around the fist.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>Steel haft and hydraulic rams.</summary>
    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Main maul housing body.</summary>
    public MaterialSlot Head { get; init; } = MaterialSlot.Armor;

    /// <summary>Impact strike plate and ram caps.</summary>
    public MaterialSlot Face { get; init; } = MaterialSlot.Plate;

    /// <summary>Hazard stripe bands on the maul head.</summary>
    public MaterialSlot Hazard { get; init; } = MaterialSlot.Trim;

    /// <summary>Hot piston collar and champion exhaust glow.</summary>
    public MaterialSlot Glow { get; init; } = MaterialSlot.Lava;

    /// <summary>Enlarges the maul head and adds an armoured ram shield for an elite rank.</summary>
    public bool Heavy { get; init; }

    /// <summary>Caps the strike face in this slot and adds twin exhaust pipes for a champion rank.</summary>
    public MaterialSlot? Gilt { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Aim, Roll);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.14f, 0), new(0, 0.11f, 0)], 0.016f, 7), fist);
        u.Rigid(Hand, Ball(Face, 0.028f, 8), At(0, -0.155f, 0) * fist);
        u.Rigid(Hand, Tube(Shaft, [new(0, 0.11f, 0), new(0, Haft, 0)], [0.022f, 0.026f], 8), fist);
        u.Rigid(Hand, Cyl(Glow, 0.044f, 0.05f, 10), At(0, Haft - 0.03f, 0) * fist);
        AttachHead(u, fist);
    }

    private void AttachHead(UnitBuild u, Matrix4x4 fist)
    {
        float s = Size * (Heavy ? 1.14f : 1f);
        Matrix4x4 head = Matrix4x4.CreateScale(s) * At(0, Haft + (0.09f * s), 0) * fist;
        u.Rigid(Hand, Box(Head, 0.25f, 0.175f, 0.165f, 0.022f), head);
        u.Rigid(Hand, Box(Hazard, 0.046f, 0.184f, 0.174f, 0.01f), At(0.03f * s, 0, 0) * head);
        u.Rigid(Hand, Box(Gilt ?? Face, 0.056f, 0.195f, 0.184f, 0.014f), At(0.125f * s, 0, 0) * head);
        u.Rigid(Hand, Box(Shaft, 0.048f, 0.168f, 0.16f, 0.012f), At(-0.125f * s, 0, 0) * head);
        foreach (float z in new[] { -0.095f, 0.095f })
        {
            Vector3[] ram = [new(-0.08f * s, 0, z * s), new(0.11f * s, 0, z * s)];
            u.Rigid(Hand, Tube(Shaft, ram, 0.018f * s, 8), head);
            u.Rigid(Hand, Cyl(Face, 0.024f * s, 0.032f * s, 8).Moved(Rot(0, 0, 90)),
                At(-0.06f * s, 0, z * s) * head);
        }
        if (Heavy)
        {
            u.Rigid(Hand, Box(Face, 0.16f, 0.046f, 0.195f, 0.01f), At(0, 0.095f * s, 0) * head);
        }
        if (Gilt is { } gilt)
        {
            u.Rigid(Hand, Box(gilt, 0.05f, 0.21f, 0.196f, 0.014f), At(0.135f * s, 0, 0) * head);
            foreach (float z in new[] { -0.052f, 0.052f })
            {
                Vector3[] pipe = [new(-0.09f * s, 0.05f * s, z * s), new(-0.17f * s, 0.16f * s, z * s)];
                u.Rigid(Hand, Tube(Shaft, pipe, 0.018f * s, 8), head);
                u.Rigid(Hand, Cyl(Glow, 0.02f * s, 0.022f * s, 8), At(-0.174f * s, 0.166f * s, z * s) * head);
            }
        }
    }
}
