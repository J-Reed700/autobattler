using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long over-under rifle held level in two fists along <see cref="Aim"/> in the unit's stance: two barrels stacked
/// one over the other (the upper ringed in glowing coils), a stock sloping back from a blocky receiver, a slim forend
/// the front fist closes round, and an hourglass scope on top with a glowing lens at each end. The rear hand grips
/// under the receiver, the front hand under the forend; both close round slim rods, and the barrels stand clear above
/// them, so pose the wrists on the line of <see cref="Aim"/>. <see cref="Plating"/> armours the stock. The hands grip
/// it (<see cref="Hands.Grip"/>).
/// </summary>
public sealed record OverUnderRifle : IPart
{
    /// <summary>The rod radius inside a fist, thin enough to stay within the wrapped fingers.</summary>
    private const float Haft = 0.016f;

    /// <summary>The barrels' radius and their heights above the fists' axis.</summary>
    private const float Bore = 0.021f, Lower = 0.034f, Upper = 0.1f;

    /// <summary>The rear fist, under the receiver, and the front fist, under the forend.</summary>
    public string Hand { get; init; } = "hand.R";

    public string Fore { get; init; } = "hand.L";

    /// <summary>The way the barrels point, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitX;

    /// <summary>
    /// The barrels' length from the rear fist to the muzzle, and the stock's from the rear fist back to the butt.
    /// </summary>
    public float Length { get; init; } = 1f;

    public float Butt { get; init; } = 0.4f;

    /// <summary>How many glowing coils ring the upper barrel.</summary>
    public int Coils { get; init; } = 3;

    public MaterialSlot Barrel { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The scope's frame and the receiver's trim.</summary>
    public MaterialSlot Fittings { get; init; } = MaterialSlot.Trim;

    /// <summary>The stock; the gun's own colour unless set.</summary>
    public MaterialSlot Stock { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>An armour plate over the stock's cheek and butt, when set.</summary>
    public MaterialSlot? Plating { get; init; }

    /// <summary>The scope's size: above 1 swells the hourglass and its mount.</summary>
    public float Scope { get; init; } = 1f;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Lens { get; init; } = MaterialSlot.Crystal;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 rear = Hands.Grip(u, Hand, Aim), fore = Hands.Grip(u, Fore, Aim);
        Matrix4x4 level = Level(u, Hand, rear), slab = Slabbed(level), foreLevel = Level(u, Fore, fore);
        u.Rigid(Hand, Tube(Barrel, [new(0, -0.06f, 0), new(0, 0.06f, 0)], Haft, 7), rear);
        u.Rigid(Fore, Tube(Barrel, [new(0, -0.06f, 0), new(0, 0.06f, 0)], Haft, 7), fore);
        Receiver(u, slab, level, rear);
        Barrels(u, level, rear);
        Sight(u, level, rear);
        u.Rigid(Fore, Box(Barrel, 0.03f, 0.3f, 0.045f, 0.005f), At(0, 0.05f, 0.03f) * foreLevel * fore);
    }

    /// <summary>
    /// A frame in the fist's space with +Y along the barrels and +Z straight up in the stance, so shapes stack over
    /// each other.
    /// </summary>
    private static Matrix4x4 Level(UnitBuild u, string hand, Matrix4x4 fist)
    {
        Vector3 up = LimbFrame.InFrame(u, hand, fist, Vector3.UnitY), y = Vector3.UnitY;
        Vector3 z = Vector3.Normalize(up - (Vector3.Dot(up, y) * y)), x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1);
    }

    /// <summary>
    /// The same frame turned so a flat shape's X runs along the barrels and its Y up: slabs drawn side-on.
    /// </summary>
    private static Matrix4x4 Slabbed(Matrix4x4 level) =>
        new(level.M21, level.M22, level.M23, 0, level.M31, level.M32, level.M33, 0, level.M11, level.M12, level.M13, 0,
            0, 0, 0, 1);

    /// <summary>
    /// The stock sloping back from the receiver to a butt pad, the receiver block over the fist and a trim band at its
    /// front.
    /// </summary>
    private void Receiver(UnitBuild u, Matrix4x4 slab, Matrix4x4 level, Matrix4x4 fist)
    {
        float b = -Butt;
        u.Rigid(Hand, Slab(Stock, 0.036f, 0.008f, V(b, -0.11f), V(b, 0.05f), V(-0.12f, 0.07f), V(0.02f, 0.07f), V(0.02f,
            0.02f), V(-0.04f, -0.03f), V(-0.12f, -0.05f)), slab * fist);
        if (Plating is { } plate) u.Rigid(Hand, Slab(plate, 0.044f, 0.006f, V(b - 0.005f, -0.12f), V(b - 0.005f, 0.06f),
            V(b + 0.1f, 0.06f), V(b + 0.1f, -0.12f)), slab * fist);
        u.Rigid(Hand, Box(Barrel, 0.06f, 0.22f, 0.08f, 0.01f), At(0, 0.06f, 0.05f) * level * fist);
        u.Rigid(Hand, Box(Fittings, 0.066f, 0.03f, 0.086f, 0.006f), At(0, 0.18f, 0.05f) * level * fist);
    }

    /// <summary>The two barrels, the upper ringed in coils, and a thicker muzzle on each.</summary>
    private void Barrels(UnitBuild u, Matrix4x4 level, Matrix4x4 fist)
    {
        foreach (float z in new[] { Lower, Upper })
        {
            u.Rigid(Hand, Tube(Barrel, [new(0, 0.1f, z), new(0, Length, z)], Bore, 8), level * fist);
            u.Rigid(Hand, Cyl(Barrel, Bore * 1.35f, 0.06f, 8), At(0, Length, z) * level * fist);
        }
        for (int k = 0; k < Coils; k++)
        {
            float y = 0.34f + ((Length - 0.5f) * k / Math.Max(1, Coils - 1));
            u.Rigid(Hand, Torus.Of(Glow, Bore * 1.2f, 0.007f, 12, 5), At(0, y, Upper) * level * fist);
        }
    }

    /// <summary>
    /// The hourglass scope: a lathed glass, wide at each end and pinched at the waist, on a gilt mount, a lens glowing
    /// at each end.
    /// </summary>
    private void Sight(UnitBuild u, Matrix4x4 level, Matrix4x4 fist)
    {
        Vector2[] glass = [new(0f, -0.1f), new(0.04f, -0.1f), new(0.044f, -0.07f), new(0.014f, 0f), new(0.044f, 0.07f),
            new(0.04f, 0.1f), new(0f, 0.1f)];
        float z = Upper + (0.07f * Scope) + 0.012f;
        Matrix4x4 sight = Matrix4x4.CreateScale(Scope) * At(0, 0.46f, z);
        u.Rigid(Hand, Shape.Lathe(Lens, glass, 12, smoothProfile: true), sight * level * fist);
        foreach (float y in new[] { -0.1f, 0.1f }) u.Rigid(Hand, Cyl(Fittings, 0.047f, 0.02f, 10), At(0, y,
            0) * sight * level * fist);
        u.Rigid(Hand, Box(Fittings, 0.02f, 0.06f, 0.05f, 0.004f), At(0, 0.46f, Upper + 0.03f) * level * fist);
    }
}
