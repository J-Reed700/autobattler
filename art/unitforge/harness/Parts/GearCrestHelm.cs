using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A rounded close helm crested front to back with a toothed half-gear: one smooth shell flared over the throat at the
/// chin and closing to the crown, and a brow ridge over a dark visor band. Covers the whole head; pin <see
/// cref="Faces.Visor"/> to the same seat for the glowing eyes. No keel down the face: a gilt line between the eyes
/// reads as a nose under two dots, and a shell that stops at the jaw leaves a dark curve under the chin that reads as a
/// grin.
/// </summary>
public sealed record GearCrestHelm : IPart
{
    /// <summary>The visor band's height and the helm's face depth there, in the head's bind space.</summary>
    public static readonly Vector3 Slit = new(0, 1.705f, 0.112f);

    /// <summary>
    /// The shell's cross-sections as (height, centre depth, half-width, half-depth), throat to crown.
    /// </summary>
    private static (float Y, float Z, float W, float D)[] Sections =>
    [
        (1.5f, 0.03f, 0.1f, 0.1f), (1.552f, 0.022f, 0.08f, 0.086f), (1.58f, 0.016f, 0.09f, 0.1f), (1.64f, 0.01f, 0.098f,
            0.108f), (1.7f, 0.004f, 0.102f, 0.11f),
        (1.76f, -0.002f, 0.099f, 0.107f), (1.81f, -0.008f, 0.084f, 0.094f), (1.843f, -0.012f, 0.055f, 0.064f), (1.86f,
            -0.014f, 0.014f, 0.018f),
    ];

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The crest and the brow ridge.</summary>
    public MaterialSlot Crest { get; init; } = MaterialSlot.Trim;

    /// <summary>The dark band behind the eye slits.</summary>
    public MaterialSlot Visor { get; init; } = MaterialSlot.Abyss;

    /// <summary>Scales the crest; zero leaves the helm bare.</summary>
    public float CrestSize { get; init; } = 1f;

    /// <summary>
    /// Turns the crest to run ear to ear, its teeth fanned toward the viewer, instead of front to back.
    /// </summary>
    public bool Across { get; init; }

    /// <summary>How far round from the front centre line the dark visor band wraps (0–1).</summary>
    public float VisorReach { get; init; } = 0.78f;

    /// <summary>Scales the crown height above the brow ridge; below 1 flattens the dome under a crown.</summary>
    public float Dome { get; init; } = 1f;

    /// <summary>Draws the brow ridge above the visor band.</summary>
    public bool Brow { get; init; } = true;

    public void Attach(UnitBuild u)
    {
        const float brow = 1.738f;
        var scaled = Dome == 1f
            ? Sections
            : Sections.Select(s => s.Y > brow ? (Y: brow + ((s.Y - brow) * Dome), s.Z, s.W, s.D) : s).ToArray();
        Vector3[] spine = scaled.Select(s => new Vector3(0, s.Y, s.Z)).ToArray();
        Seat.Rigid(u, Shape.Sweep(Metal, spine, scaled.Select(s => s.W).ToArray(),
            scaled.Select(s => s.D).ToArray(), 18, Vector3.UnitZ), Id);
        Seat.Rigid(u, Front(Visor, 1.703f, 0.03f, VisorReach, 0.004f), Id);
        if (Brow) Seat.Rigid(u, Front(Crest, 1.731f, 0.014f, MathF.Min(0.86f, VisorReach + 0.08f), 0.012f), Id);
        if (CrestSize > 0f)
        {
            Shape gear = Clockwork.Gear(Crest, 0.085f * CrestSize, 7, 0.03f * CrestSize, 0.026f, 180f);
            Seat.Rigid(u, Across ? gear : gear.Moved(Rot(0, 90)), At(0, 1.79f, Across ? -0.03f : -0.012f));
        }
    }

    /// <summary>
    /// A band hugging the front of the shell at <paramref name="y"/>, <paramref name="tall"/> high and standing
    /// <paramref name="proud"/> out of it, wrapping <paramref name="reach"/> of the way round from the centre line to
    /// the side.
    /// </summary>
    private static Shape Front(MaterialSlot slot, float y, float tall, float reach, float proud)
    {
        int i = Array.FindIndex(Sections, s => s.Y > y) - 1;
        var (a, b) = (Sections[i], Sections[i + 1]);
        float t = (y - a.Y) / (b.Y - a.Y), w = float.Lerp(a.W, b.W, t) + proud, d = float.Lerp(a.D, b.D, t) + proud,
            z = float.Lerp(a.Z, b.Z, t);
        float sweep = 180f * reach;
        return Shell(slot, [V(1f, y - (tall / 2)), V(1f, y + (tall / 2))], 0.4f, sweep, new Vector2(w, d), 90f,
            16).Moved(At(0, 0, z));
    }
}
