using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A smith's forging hammer gripped in <see cref="Hand"/> and raised along <see cref="Aim"/>: a wooden haft with a knob below
/// the fist, and an iron cross-peen head set across its top, a square striking face on one end and a wedge peen on the
/// other, or a second face for a sledge (<see cref="Peen"/>). The head's broad cheek turns to <see cref="Facing"/>, the viewer by default, so its profile reads as a hammer
/// rather than a block seen end-on. <see cref="Bands"/> caps the striking faces and collars the haft under the head, for a
/// veteran's heavier hammer; <see cref="Star"/> mounts a four-point star on the cheek toward the viewer, its points past the head, for a signature hammer. Also a
/// dwarf's or a farrier's hammer, by size and metal.
/// </summary>
public sealed record SmithHammer : IPart
{
    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the haft runs from the fist toward the head, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    /// <summary>The way the head's cheek faces, in the unit's stance.</summary>
    public Vector3 Facing { get; init; } = new(0.43f, 0.25f, 0.87f);

    /// <summary>The haft's length from the middle of the fist to the head's centre.</summary>
    public float Haft { get; init; } = 0.4f;

    /// <summary>The head's length from the striking face to the peen's edge.</summary>
    public float Head { get; init; } = 0.2f;

    /// <summary>The head's square section at the striking face.</summary>
    public float Block { get; init; } = 0.075f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Wood { get; init; } = MaterialSlot.Wood;

    /// <summary>False squares the peen off into a second striking face, for a sledge.</summary>
    public bool Peen { get; init; } = true;

    /// <summary>A sledge head's height at its middle, as a share of its striking faces': lower pinches it into an hourglass.</summary>
    public float Waist { get; init; } = 0.86f;

    /// <summary>When set, a cap on each striking face and a collar on the haft under the head.</summary>
    public MaterialSlot? Bands { get; init; }

    /// <summary>
    /// When set, a four-point star of this slot mounted on the cheek that faces <see cref="Facing"/>, its points standing
    /// out past the head above and below, so the signature hammer changes shape and not just colour.
    /// </summary>
    public MaterialSlot? Star { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Facing);
        u.Rigid(Hand, Tube(Wood, [new(0, -0.1f, 0), new(0, Haft, 0)], [0.016f, 0.015f], 7), fist);
        u.Rigid(Hand, Ball(Wood, 0.022f, 0.02f, 0.022f, 8, 4), At(0, -0.11f, 0) * fist);
        Matrix4x4 head = At(0, Haft, 0) * fist;
        float b = Block / 2f, face = Peen ? Head * 0.42f : Head / 2f;
        u.Rigid(Hand, Slab(Metal, Block, 0.008f, Profile(b, face)), head);
        if (Bands is { } bands)
        {
            foreach (float end in Peen ? new[] { face } : new[] { face, -face })
            {
                u.Rigid(Hand, Box(bands, 0.024f, Block * 1.14f, Block * 1.14f, 0.006f), At(end - (MathF.Sign(end) * 0.006f), 0, 0) * head);
            }
            u.Rigid(Hand, Cyl(bands, 0.024f, 0.03f, 10), At(0, -b - 0.022f, 0) * head);
        }
        if (Star is { } star) u.Rigid(Hand, Stars.FourPoint(star, Block, 0.014f, 0.3f), At(Peen ? face * 0.2f : 0f, 0, b) * head);
    }

    /// <summary>The head's outline in the cheek's plane: the striking face at +X, then the wedge peen or a second face.</summary>
    private Vector2[] Profile(float b, float face)
    {
        if (!Peen) return [V(face, -b), V(face, b), V(0, b * Waist), V(-face, b), V(-face, -b), V(0, -b * Waist)];
        float neck = -Head * 0.18f, peen = face - Head;
        return [V(face, -b), V(face, b), V(neck, b), V(peen, b * 0.22f), V(peen, -b * 0.22f), V(neck, -b)];
    }
}
