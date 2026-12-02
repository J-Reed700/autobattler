using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall conduit staff planted on the floor: a plain dark shaft gripped in the fist, thinned only inside it, reaching
/// down to the floor however high the fist is held, capped by a pylon of three brass prongs bowing out round a glowing
/// octahedral core and curling in over it, two framing the core toward the viewer and one behind it. An armoured
/// sleeve, when set, plates the shaft under the pylon, and a thin hex ring can float round the core.
/// </summary>
public sealed record ConduitStaff : IPart
{
    /// <summary>The house camera's bearing round the unit, in degrees from straight ahead toward the unit's left.</summary>
    private const float Viewer = 26.565f;

    /// <summary>The shaft's radius inside the fist, thin enough to stay within the wrapped fingers.</summary>
    private const float Haft = 0.016f;

    /// <summary>The shaft's radius outside the fist, thick enough to hold one value at board size.</summary>
    private const float Thick = 0.022f;

    /// <summary>How far the thin grip runs either side of the fist's centre.</summary>
    private const float Fist = 0.05f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the shaft runs up from the fist, in the stance: upright by default.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    /// <summary>The staff's length from the floor to the tips of the prongs.</summary>
    public float Length { get; init; } = 2.2f;

    /// <summary>The core's height, point to point; the pylon is built round it.</summary>
    public float Core { get; init; } = 0.13f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The prongs and the collar they rise from.</summary>
    public MaterialSlot Prongs { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>An armoured sleeve round the shaft under the pylon, when set: the elite's added layer.</summary>
    public MaterialSlot? Sleeve { get; init; }

    /// <summary>A thin flat hex ring floating round the core and turned to the viewer, when set: the champion's.</summary>
    public MaterialSlot? Ring { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, Hand, fist.Translation), foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, Hand, stance), toFist).Y;
        float below = Along(foot), top = Along(foot + (aim * (Length - (Core * 1.3f))));
        float[] along = [below, -Fist - 0.01f, -Fist, Fist, Fist + 0.01f, top];
        u.Rigid(Hand, Tube(Shaft, [.. along.Select(y => new Vector3(0, y, 0))], [Thick, Thick, Haft, Haft, Thick, Thick], 8), fist);
        if (Sleeve is { } sleeve) u.Rigid(Hand, Cyl(sleeve, Thick + 0.01f, 0.32f, 10), At(0, top - 0.2f, 0) * fist);
        Pylon(u, LimbFrame.Square(u, Hand, Vector3.Transform(new Vector3(0, top, 0), fist), Vector3.UnitZ, aim));
    }

    /// <summary>The pylon, in a frame square in the stance at the top of the shaft: the collar, the core, the three prongs and the ring.</summary>
    private void Pylon(UnitBuild u, Matrix4x4 top)
    {
        float c = Core;
        u.Rigid(Hand, Cyl(Prongs, 0.03f, 0.05f, 10), top);
        u.Rigid(Hand, Ball(Glow, c * 0.32f, c * 0.5f, c * 0.32f, 4, 2), Rot(0, 45f) * At(0, c * 0.72f, 0) * top);
        for (int k = 0; k < 3; k++)
        {
            float a = (Viewer + 180f + (k * 120f)) * MathF.PI / 180f;
            Vector3 way = new(MathF.Sin(a), 0f, MathF.Cos(a)), up = Vector3.UnitY * c;
            Vector3[] prong = [way * 0.02f, (way * c * 0.5f) + (up * 0.25f), (way * c * 0.56f) + (up * 0.75f), (way * c * 0.22f) + (up * 1.3f)];
            u.Rigid(Hand, Tube(Prongs, prong, [0.014f, 0.012f, 0.01f, 0.007f], 6), top);
        }
        if (Ring is { } ring)
        {
            Matrix4x4 face = Rot(0, Viewer) * At(0, c * 0.72f, 0) * top;
            foreach (Vector2[] quad in Polygons.Band(Polygons.Regular(6, c * 0.9f), c * 0.12f)) u.Rigid(Hand, Slab(ring, 0.014f, 0.003f, quad), face);
        }
    }
}
