using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall polearm standard planted upright on the floor in <see cref="Hand"/> and topped by a sunrise half-disc with
/// radial rays: a dark shaft gripped inside the fist, rising to a gilded crossbar collar and a burning solar half-disc
/// framed by gold rays. Optional upgrades add shaft bands, an armoured sleeve, a spear finial above the sun, and a
/// twin-tailed banner hung under the crossbar.
/// </summary>
public sealed record SunriseStandard : IPart
{
    private const float Haft = 0.016f, Thick = 0.022f, Fist = 0.05f;

    public string Hand { get; init; } = "hand.R";

    /// <summary>Direction the pole runs up from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitY;

    /// <summary>Total height from the floor to the top of the sun-disc's centre.</summary>
    public float Length { get; init; } = 1.98f;

    /// <summary>Radius of the sunrise half-disc.</summary>
    public float SunRadius { get; init; } = 0.14f;

    /// <summary>Number of rays fanning around the upper arc.</summary>
    public int Rays { get; init; } = 7;

    /// <summary>Length of the sun rays past the disc rim.</summary>
    public float RayLength { get; init; } = 0.09f;

    public MaterialSlot Shaft { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Gilt { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Sun { get; init; } = MaterialSlot.Lava;

    /// <summary>Optional armoured sleeve below the head and gilded shaft bands.</summary>
    public MaterialSlot? Sleeve { get; init; }

    /// <summary>Optional spear spike rising from the crown of the sunrise disc.</summary>
    public MaterialSlot? Finial { get; init; }

    /// <summary>Optional swallowtail banner hung below the crossbar.</summary>
    public MaterialSlot? Banner { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, Hand, fist.Translation), foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, Hand, stance), toFist).Y;
        float below = Along(foot), top = Along(foot + (aim * Length));
        float[] along = [below, -Fist - 0.01f, -Fist, Fist, Fist + 0.01f, top];
        u.Rigid(Hand, Tube(Shaft, [.. along.Select(y => new Vector3(0f, y, 0f))], [Thick, Thick, Haft, Haft, Thick,
            Thick], 8), fist);
        if (Sleeve is { } sleeve)
        {
            u.Rigid(Hand, Cyl(sleeve, Thick + 0.01f, 0.28f, 10), At(0f, top - 0.18f, 0f) * fist);
            foreach (float k in new[] { 0.25f, 0.55f })
                u.Rigid(Hand, Cyl(Gilt, Thick + 0.006f, 0.045f, 8), At(0f, float.Lerp(below, top, k), 0f) * fist);
        }
        Matrix4x4 head = LimbFrame.Square(u, Hand, Vector3.Transform(new Vector3(0f, top, 0f), fist), new Vector3(0.42f,
            0f, 0.91f), aim);
        SunHead(u, head);
    }

    private void SunHead(UnitBuild u, Matrix4x4 head)
    {
        float r = SunRadius;
        u.Rigid(Hand, Box(Gilt, r * 2.2f, 0.03f, 0.034f, 0.008f), head);
        Vector2[] arc = HalfDisc(r, 12);
        u.Rigid(Hand, Slab(Gilt, 0.022f, 0.005f, arc), At(0f, 0.01f, 0f) * head);
        u.Rigid(Hand, Slab(Sun, 0.028f, 0.003f, HalfDisc(r * 0.72f, 10)), At(0f, 0.014f, 0f) * head);
        for (int k = 0; k < Rays; k++)
        {
            float a = MathF.PI * (0.08f + (0.84f * k / Math.Max(1, Rays - 1)));
            float len = k % 2 == 0 ? RayLength : RayLength * 0.65f;
            Shape ray = Slab(Gilt, 0.016f, 0.003f, V(-0.022f, 0f), V(0.022f, 0f), V(0f, len));
            u.Rigid(Hand, ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At(r * MathF.Cos(a),
                0.01f + (r * MathF.Sin(a)), 0f)), head);
        }
        if (Finial is { } finial)
        {
            Shape spike = Slab(finial, 0.018f, 0.004f, V(-0.036f, 0f), V(0.036f, 0f), V(0f, r * 1.25f));
            u.Rigid(Hand, spike, At(0f, r + 0.008f, 0f) * head);
        }
        if (Banner is { } cloth) Pennant(u, cloth, head, r);
    }

    private void Pennant(UnitBuild u, MaterialSlot cloth, Matrix4x4 head, float r)
    {
        float w = r * 0.85f, h = 0.36f, notch = 0.08f;
        Vector2[] flag = [V(-w, 0f), V(w, 0f), V(w, -h), V(0f, -h + notch), V(-w, -h)];
        u.Rigid(Hand, Slab(cloth, 0.012f, 0.003f, flag), At(0f, -0.015f, 0.004f) * head);
        Vector2[] hem = [V(-w, -h + notch * 0.4f), V(0f, -h + notch + 0.03f), V(w, -h + notch * 0.4f), V(w, -h), V(0f,
            -h + notch), V(-w, -h)];
        u.Rigid(Hand, Slab(Gilt, 0.015f, 0.002f, hem), At(0f, -0.015f, 0.005f) * head);
    }

    private static Vector2[] HalfDisc(float r, int steps)
    {
        var pts = new List<Vector2> { V(-r, 0f), V(r, 0f) };
        for (int k = 1; k < steps; k++)
        {
            float a = MathF.PI * k / steps;
            pts.Add(V(r * MathF.Cos(a), r * MathF.Sin(a)));
        }
        return [.. pts];
    }
}
