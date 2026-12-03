using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A compact Kinetic assault carbine gripped in one fist via <see cref="Hands.Grip"/> and aimed along <see
/// cref="Aim"/>: distinct pistol grip and trigger guard inside the fist, chunky receiver raised clearly above the
/// hand, forward magazine, stubby stock and heavy barrel. <see cref="Shroud"/> adds a contrasting upper barrel jacket
/// and <see cref="MuzzleGlow"/> adds a heavy muzzle brake with a glowing port.
/// </summary>
public sealed record AssaultCarbine : IPart
{
    private const float Haft = 0.016f;

    public string Hand { get; init; } = "hand.L";

    /// <summary>Direction the carbine muzzle points in the stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.84f, 0.08f, 0.54f);

    public float Length { get; init; } = 0.32f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Material for the pistol grip, pommel and trigger guard held in the fist.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Accent { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Contrasting upper barrel jacket added at elite/champion tiers, when set.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>Heavy muzzle brake with glowing port added at champion tier, when set.</summary>
    public MaterialSlot? MuzzleGlow { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 line = Vector3.Normalize(Aim);
        Matrix4x4 rear = Hands.Grip(u, Hand, Vector3.UnitY);
        Matrix4x4 gun = GunFrame(u, Hand, rear, line);
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.07f, 0f), new(0f, 0.1f, 0f)], Haft, 8), rear);
        u.Rigid(Hand, Cyl(Grip, 0.024f, 0.022f, 8), At(0f, -0.072f, 0f) * rear);
        u.Rigid(Hand, Box(Grip, 0.02f, 0.055f, 0.044f, 0.005f), At(0f, 0.045f, 0.048f) * gun);
        u.Rigid(Hand, Box(Body, 0.058f, 0.24f, 0.084f, 0.01f), At(0f, 0.06f, 0.024f) * gun);
        u.Rigid(Hand, Box(Accent, 0.042f, 0.06f, 0.095f, 0.008f), Rot(-14f, 0f, 0f) * At(0f, 0.135f, -0.048f) * gun);
        u.Rigid(Hand, Box(Body, 0.046f, 0.095f, 0.07f, 0.008f), At(0f, -0.095f, 0.018f) * gun);
        u.Rigid(Hand, Cyl(Body, 0.028f, Length * 0.54f, 8), At(0f, 0.175f + (Length * 0.27f), 0.03f) * gun);
        u.Rigid(Hand, Box(Trim, 0.064f, 0.055f, 0.028f, 0.005f), At(0f, 0.08f, 0.068f) * gun);
        if (Shroud is { } shroud)
        {
            u.Rigid(Hand, Box(shroud, 0.06f, Length * 0.46f, 0.058f, 0.008f), At(0f, 0.17f + (Length * 0.23f),
                0.048f) * gun);
        }
        if (MuzzleGlow is { } glow)
        {
            float muzzleY = 0.19f + (Length * 0.54f);
            u.Rigid(Hand, Box(Body, 0.078f, 0.105f, 0.098f, 0.01f), At(0f, muzzleY, 0.032f) * gun);
            u.Rigid(Hand, Box(Accent, 0.082f, 0.028f, 0.102f, 0.006f), At(0f, muzzleY - 0.032f, 0.032f) * gun);
            u.Rigid(Hand, Box(glow, 0.088f, 0.048f, 0.052f, 0.006f), At(0f, muzzleY + 0.014f, 0.032f) * gun);
            u.Rigid(Hand, Cyl(glow, 0.04f, 0.038f, 8), At(0f, muzzleY + 0.062f, 0.032f) * gun);
        }
    }

    private static Matrix4x4 GunFrame(UnitBuild u, string hand, Matrix4x4 rear, Vector3 line)
    {
        Vector3 origin = StanceSpace.Posed(u, hand, rear.Translation) + new Vector3(0f, 0.095f, 0f);
        Vector3 z = Vector3.Normalize(Vector3.UnitY - (Vector3.Dot(Vector3.UnitY, line) * line));
        Vector3 x = Vector3.Cross(line, z);
        var posed = new Matrix4x4(x.X, x.Y, x.Z, 0f, line.X, line.Y, line.Z, 0f, z.X, z.Y, z.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
        return StanceSpace.Unposed(u, hand, posed);
    }
}
