using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A tall coral crozier staff gripped in <see cref="Hand"/> and planted on the floor, its curved coral crook cradling a
/// glowing spore pod. Options add barnacle encrustations along the shaft for an elite rank and a counter-curling coral
/// fork with glowing tips for a champion.
/// </summary>
public sealed record CoralCrozier : IPart
{
    private const float FistR = 0.016f;
    private const float ShaftR = 0.024f;
    private const float FistSpan = 0.055f;

    public string Hand { get; init; } = "hand.L";

    /// <summary>Direction the staff rises from the fist, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.1f, 1f, 0.08f);

    /// <summary>Total height from the floor to the top of the crook, in design metres.</summary>
    public float Length { get; init; } = 2.05f;

    /// <summary>Radius of the glowing spore pod cradled inside the crook.</summary>
    public float Pod { get; init; } = 0.085f;

    public MaterialSlot Coral { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Crust { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Spore { get; init; } = MaterialSlot.Energy;

    /// <summary>Adds barnacle/shell nodules along the upper shaft and crook (elite upgrade).</summary>
    public bool Barnacles { get; init; }

    /// <summary>Adds a counter-curling coral spur and spore tips on the crook (champion upgrade).</summary>
    public bool Crowned { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, Hand, fist.Translation), foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, Hand, stance), toFist).Y;
        float below = Along(foot), top = Along(foot + (aim * (Length - 0.24f)));
        float[] ys = [below, -FistSpan - 0.01f, -FistSpan, FistSpan, FistSpan + 0.01f, top];
        float[] rs = [ShaftR * 0.9f, ShaftR, FistR, FistR, ShaftR, ShaftR * 1.15f];
        u.Rigid(Hand, Tube(Coral, [.. ys.Select(y => new Vector3(0, y, 0))], rs, 8), fist);
        if (Barnacles) AddBarnacles(u, fist, top);
        Matrix4x4 head = LimbFrame.Square(u, Hand, Vector3.Transform(new Vector3(0, top, 0), fist),
            ScreenPlane.Toward(u), aim);
        Crook(u, head);
    }

    /// <summary>The curved coral crook and the glowing spore pod cradled inside it.</summary>
    private void Crook(UnitBuild u, Matrix4x4 head)
    {
        float s = 1f + (Crowned ? 0.14f : 0f);
        Vector3[] arc =
        [
            new(0, -0.02f, 0), new(-0.04f * s, 0.08f * s, 0), new(-0.11f * s, 0.19f * s, 0),
            new(-0.08f * s, 0.30f * s, 0), new(0.04f * s, 0.33f * s, 0), new(0.13f * s, 0.24f * s, 0),
            new(0.1f * s, 0.14f * s, 0),
        ];
        float[] rs = [0.028f, 0.029f, 0.027f, 0.025f, 0.022f, 0.018f, 0.013f];
        u.Rigid(Hand, Tube(Coral, arc, rs, 8), head);
        u.Rigid(Hand, Ball(Spore, Pod * 0.85f, Pod * 1.15f, Pod * 0.85f, 12, 8), At(0.015f * s, 0.18f * s, 0) * head);
        u.Rigid(Hand, Tube(Coral, [new(-0.03f, 0.04f, 0), new(0.015f * s, 0.1f * s, 0)], [0.02f, 0.015f], 6), head);
        if (Barnacles) u.Rigid(Hand, Ball(Crust, 0.038f, 0.032f, 0.038f, 8, 5), At(-0.105f * s, 0.2f * s,
            0.015f) * head);
        if (!Crowned) return;
        Vector3[] spur = [new(-0.07f * s, 0.27f * s, 0), new(-0.15f * s, 0.37f * s, 0), new(-0.12f * s, 0.45f * s, 0)];
        u.Rigid(Hand, Tube(Coral, spur, [0.02f, 0.016f, 0.011f], 7), head);
        u.Rigid(Hand, Ball(Spore, 0.024f, 8), At(spur[^1]) * head);
        u.Rigid(Hand, Ball(Spore, 0.02f, 8), At(arc[^1]) * head);
    }

    /// <summary>Barnacle/shell nodules encrusted along the upper shaft below the crook.</summary>
    private void AddBarnacles(UnitBuild u, Matrix4x4 fist, float top)
    {
        (float Y, float X, float Z, float R)[] bumps =
        [
            (top - 0.14f, 0.038f, 0.012f, 0.046f),
            (top - 0.34f, -0.035f, 0.014f, 0.042f),
        ];
        foreach (var (y, x, z, r) in bumps) u.Rigid(Hand, Ball(Crust, r, r * 1.3f, r, 8, 5), At(x, y, z) * fist);
    }
}
