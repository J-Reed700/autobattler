using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A stubby Kinetic slug hand-cannon braced at the hip in two fists along <see cref="Aim"/>: distinct rear pistol
/// grip and trigger guard beneath a heavy gunmetal receiver and raised stock, underslung crimson drum magazine,
/// front support fist gripping an underslung forend handle from below, and a stacked muzzle brake of vented gunmetal
/// baffles with trim collars and glowing ports. <see cref="DrumArmour"/> armours the barrel shroud and drum cap.
/// </summary>
public sealed record RecoilCannon : IPart
{
    /// <summary>The rear grip fist.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>The front support fist.</summary>
    public string Fore { get; init; } = "hand.R";

    /// <summary>Direction the cannon muzzle points in the stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitX;

    /// <summary>Number of stacked muzzle brake baffles (3 standard, 4 elite/champion).</summary>
    public int Baffles { get; init; } = 3;

    /// <summary>Scale of the stacked muzzle brake baffles.</summary>
    public float BrakeScale { get; init; } = 1f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Material for the rear pistol grip, trigger guard and foregrip handle.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Drum { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Brake { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Armour shroud over the barrel and drum, when set (elite/champion upgrade).</summary>
    public MaterialSlot? DrumArmour { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 line = Vector3.Normalize(Aim);
        Matrix4x4 rear = Hands.Grip(u, Hand, Vector3.UnitY);
        Matrix4x4 at = GunFrame(u, Hand, rear, line);
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.085f, 0f), new(0f, 0.145f, 0f)], WeaponGrip.Haft, 8), rear);
        u.Rigid(Hand, Cyl(Grip, 0.025f, 0.022f, 8), At(0f, -0.088f, 0f) * rear);
        u.Rigid(Hand, Box(Grip, 0.022f, 0.065f, 0.044f, 0.005f), At(0f, 0.065f, -0.056f) * at);
        u.Rigid(Hand, Box(Body, 0.086f, 0.28f, 0.112f, 0.014f), At(0f, 0.09f, 0.005f) * at);
        u.Rigid(Hand, Box(Body, 0.064f, 0.12f, 0.082f, 0.01f), At(0f, -0.105f, -0.002f) * at);
        u.Rigid(Hand, Cyl(Body, 0.056f, 0.27f, 12), At(0f, 0.285f, 0.012f) * at);
        AttachDrum(u, at);
        AttachBrake(u, at);
        AttachForegrip(u, at, line);
    }

    private void AttachForegrip(UnitBuild u, Matrix4x4 at, Vector3 line)
    {
        Vector3 origin = StanceSpace.Posed(u, Hand, Vector3.Transform(new(0f, 0.37f, -0.015f), at));
        Matrix4x4 fist = Hands.Grip(u, Fore, Vector3.UnitY);
        Vector3 to = Reaching(u, fist, origin, line);
        fist = Hands.Grip(u, Fore, to);
        to = Reaching(u, fist, origin, line);
        float span = MathF.Max(0.05f, to.Length());
        u.Rigid(Fore, Tube(Grip, [new(0f, -0.068f, 0f), new(0f, span, 0f)], WeaponGrip.Haft, 8), fist);
        u.Rigid(Fore, Cyl(Grip, 0.024f, 0.02f, 8), At(0f, -0.068f, 0f) * fist);
        u.Rigid(Fore, Box(Body, 0.068f, 0.052f, 0.068f, 0.01f), At(0f, span, 0f) * fist);
    }

    private Vector3 Reaching(UnitBuild u, Matrix4x4 fist, Vector3 origin, Vector3 line)
    {
        Vector3 held = StanceSpace.Posed(u, Fore, fist.Translation), off = held - origin;
        return origin + (Vector3.Dot(off, line) * line) - held;
    }

    private void AttachDrum(UnitBuild u, Matrix4x4 at)
    {
        Matrix4x4 drumAt = Rot(0f, 0f, 90f) * At(0f, 0.155f, -0.062f) * at;
        u.Rigid(Hand, Cyl(Drum, 0.064f, 0.104f, 12), drumAt);
        u.Rigid(Hand, Cyl(Trim, 0.068f, 0.018f, 12), drumAt);
        if (DrumArmour is { } plate)
        {
            u.Rigid(Hand, Box(plate, 0.098f, 0.22f, 0.052f, 0.01f), At(0f, 0.25f, 0.052f) * at);
            u.Rigid(Hand, Cyl(Body, 0.066f, 0.012f, 12), At(0f, -0.046f, 0f) * drumAt);
            u.Rigid(Hand, Cyl(Body, 0.066f, 0.012f, 12), At(0f, 0.046f, 0f) * drumAt);
            u.Rigid(Hand, Cyl(Body, 0.032f, 0.112f, 10), drumAt);
        }
    }

    private void AttachBrake(UnitBuild u, Matrix4x4 at)
    {
        float start = 0.45f, step = 0.082f * BrakeScale;
        for (int k = 0; k < Baffles; k++)
        {
            float y = start + (k * step), r = (0.084f - (k * 0.005f)) * BrakeScale;
            u.Rigid(Hand, Cyl(Body, r, 0.052f, 8), At(0f, y, 0.012f) * at);
            u.Rigid(Hand, Cyl(Brake, r * 1.04f, 0.028f, 8), At(0f, y, 0.012f) * at);
            if (k < Baffles - 1)
            {
                u.Rigid(Hand, Cyl(Glow, 0.054f * BrakeScale, 0.036f * BrakeScale, 10),
                    At(0f, y + (step * 0.5f), 0.012f) * at);
            }
        }
        float tip = start + ((Baffles - 1) * step) + 0.032f;
        u.Rigid(Hand, Cyl(Glow, 0.05f * BrakeScale, 0.028f, 10), At(0f, tip, 0.012f) * at);
    }

    private static Matrix4x4 GunFrame(UnitBuild u, string hand, Matrix4x4 rear, Vector3 line)
    {
        Vector3 origin = StanceSpace.Posed(u, hand, rear.Translation) + new Vector3(0f, 0.145f, 0f);
        Vector3 z = Vector3.Normalize(Vector3.UnitY - (Vector3.Dot(Vector3.UnitY, line) * line));
        Vector3 x = Vector3.Cross(line, z);
        var posed = new Matrix4x4(x.X, x.Y, x.Z, 0f, line.X, line.Y, line.Z, 0f, z.X, z.Y, z.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
        return StanceSpace.Unposed(u, hand, posed);
    }
}
