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
        Matrix4x4 rear = Hands.Grip(u, Hand, Aim);
        Matrix4x4 at = StanceSpace.TurnedToward(u, Hand, rear, Vector3.UnitY);
        u.Rigid(Hand, Tube(Grip, [new(0f, -0.055f, -0.01f), new(0f, 0.045f, 0.09f)], WeaponGrip.Haft, 7), at);
        u.Rigid(Hand, Cyl(Grip, 0.025f, 0.022f, 8), At(0f, -0.052f, -0.012f) * at);
        u.Rigid(Hand, Box(Grip, 0.022f, 0.07f, 0.044f, 0.005f), At(0f, 0.065f, 0.048f) * at);
        u.Rigid(Hand, Box(Body, 0.086f, 0.28f, 0.112f, 0.014f), At(0f, 0.09f, 0.105f) * at);
        u.Rigid(Hand, Box(Body, 0.064f, 0.12f, 0.082f, 0.01f), At(0f, -0.105f, 0.098f) * at);
        u.Rigid(Hand, Cyl(Body, 0.056f, 0.24f, 12), At(0f, 0.27f, 0.112f) * at);
        AttachDrum(u, at);
        AttachBrake(u, at);
        Vector3 origin = StanceSpace.Posed(u, Hand, Vector3.Transform(new(0f, 0.27f, 0.085f), at));
        WeaponGrip.AttachAnchorGrip(u, origin, Fore, Aim, Grip, tail: 0.01f);
    }

    private void AttachDrum(UnitBuild u, Matrix4x4 at)
    {
        Matrix4x4 drumAt = Rot(0f, 0f, 90f) * At(0f, 0.135f, 0.01f) * at;
        u.Rigid(Hand, Cyl(Drum, 0.076f, 0.1f, 12), drumAt);
        u.Rigid(Hand, Cyl(Trim, 0.08f, 0.026f, 12), drumAt);
        if (DrumArmour is { } plate)
        {
            u.Rigid(Hand, Box(plate, 0.098f, 0.22f, 0.052f, 0.01f), At(0f, 0.25f, 0.152f) * at);
            u.Rigid(Hand, Cyl(Body, 0.082f, 0.03f, 12), At(0f, -0.045f, 0f) * drumAt);
            u.Rigid(Hand, Cyl(Body, 0.082f, 0.03f, 12), At(0f, 0.045f, 0f) * drumAt);
            u.Rigid(Hand, Cyl(Body, 0.042f, 0.114f, 10), drumAt);
        }
    }

    private void AttachBrake(UnitBuild u, Matrix4x4 at)
    {
        float start = 0.4f, step = 0.078f * BrakeScale;
        for (int k = 0; k < Baffles; k++)
        {
            float y = start + (k * step), r = (0.082f - (k * 0.005f)) * BrakeScale;
            u.Rigid(Hand, Cyl(Body, r, 0.048f, 8), At(0f, y, 0.112f) * at);
            u.Rigid(Hand, Cyl(Brake, r * 1.04f, 0.024f, 8), At(0f, y, 0.112f) * at);
            if (k < Baffles - 1)
            {
                u.Rigid(Hand, Cyl(Glow, 0.052f * BrakeScale, 0.036f * BrakeScale, 10),
                    At(0f, y + (step * 0.5f), 0.112f) * at);
            }
        }
        float tip = start + ((Baffles - 1) * step) + 0.03f;
        u.Rigid(Hand, Cyl(Glow, 0.048f * BrakeScale, 0.026f, 10), At(0f, tip, 0.112f) * at);
    }
}
