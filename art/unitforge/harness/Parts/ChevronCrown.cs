using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A Kinetic commander's chevron crown: a metal circlet seated round the brow of a helm or bare head, topped by a
/// forward-swept central chevron blade. Setting <see cref="Blades"/> to 3 expands it into a tall champion crest of
/// three swept chevron blades fanning symmetrically across the crown.
/// </summary>
public sealed record ChevronCrown : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public Vector3 Centre { get; init; } = new(0f, 1.76f, 0f);

    public float Radius { get; init; } = 0.105f;

    public Vector2 Plan { get; init; } = new(1f, 1.08f);

    /// <summary>Height of the central chevron blade above the circlet.</summary>
    public float Height { get; init; } = 0.13f;

    /// <summary>
    /// Number of chevron blades: 1 for a commander's circlet, 3 for the champion's triple swept crest.
    /// </summary>
    public int Blades { get; init; } = 1;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Trim;

    /// <summary>Optional accent inlay/core slot for the central blade.</summary>
    public MaterialSlot? Accent { get; init; }

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shell(Metal, [V(Radius, -0.008f), V(Radius, 0.022f)], 0.012f, 360f, Plan, 90f, 20), At(Centre));
        float h = Height;
        Vector2[] centre = [V(-0.042f, 0f), V(0.042f, 0f), V(0.028f, h * 0.65f), V(0f, h), V(-0.028f, h * 0.65f)];
        Matrix4x4 front = At(Centre + new Vector3(0f, 0.016f, Radius * Plan.Y * 0.72f));
        Seat.Rigid(u, Slab(Metal, 0.022f, 0.005f, centre), front);
        if (Accent is { } accent)
        {
            Vector2[] inlay = [V(-0.02f, 0.02f), V(0.02f, 0.02f), V(0.014f, h * 0.6f), V(0f, h * 0.85f), V(-0.014f,
                h * 0.6f)];
            Seat.Rigid(u, Slab(accent, 0.026f, 0.003f, inlay), front);
        }
        if (Blades >= 3)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float sh = h * 0.76f;
                Vector2[] wing = [V(-0.026f, 0f), V(0.026f, 0f), V(0.02f, sh * 0.65f), V(0f, sh), V(-0.02f,
                    sh * 0.65f)];
                Matrix4x4 wingPose = Rot(0f, 0f, -side * 34f) * At(Centre + new Vector3(side * 0.055f, 0.012f,
                    Radius * Plan.Y * 0.55f));
                Seat.Rigid(u, Slab(Metal, 0.02f, 0.004f, wing), wingPose);
            }
        }
    }
}
