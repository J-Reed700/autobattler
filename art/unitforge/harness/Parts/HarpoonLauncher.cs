using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long grav-harpoon launcher held level at the hip in two fists along <see cref="Aim"/>: a blocky receiver over
/// the rear fist, a long gunmetal barrel supported from below by the front fist, a three-pronged magnetic harpoon at
/// the muzzle with glowing prong tips, and a coiled tether hanging in clean loops beneath the receiver.
/// <see cref="Shroud"/> sleeves the barrel in steel armour; <see cref="Bands"/> adds solid barrel accelerator collars.
/// </summary>
public sealed record HarpoonLauncher : IPart
{
    /// <summary>The rear trigger fist under the receiver.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>The front support fist under the forend.</summary>
    public string Fore { get; init; } = "hand.R";

    /// <summary>Direction the harpoon muzzle points in the stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitX;

    /// <summary>Length from the rear fist to the muzzle, in metres.</summary>
    public float Length { get; init; } = 0.88f;

    /// <summary>Number of hanging tether loops under the receiver.</summary>
    public int Loops { get; init; } = 2;

    /// <summary>Length and spread of the three-prong magnetic harpoon claw.</summary>
    public float Harpoon { get; init; } = 0.16f;

    public MaterialSlot Body { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Accent { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Claw { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>Material for the hanging tether coil loops (muted glow or trim so it never blows out white).</summary>
    public MaterialSlot Tether { get; init; } = MaterialSlot.Lava;

    /// <summary>Armoured barrel shroud added at elite/champion tiers, when set.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>Solid barrel accelerator bands added at champion tier.</summary>
    public int Bands { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 rear = Hands.Grip(u, Hand, Aim);
        Matrix4x4 at = StanceSpace.TurnedToward(u, Hand, rear, Vector3.UnitY);
        u.Rigid(Hand, Tube(Body, [new(0f, -0.06f, 0f), new(0f, 0.06f, 0f)], WeaponGrip.Haft, 7), at);
        u.Rigid(Hand, Box(Body, 0.062f, 0.28f, 0.095f, 0.012f), At(0f, 0.06f, 0.06f) * at);
        u.Rigid(Hand, Box(Accent, 0.068f, 0.22f, 0.032f, 0.006f), At(0f, 0.08f, 0.105f) * at);
        u.Rigid(Hand, Box(Body, 0.048f, 0.14f, 0.075f, 0.008f), At(0f, -0.14f, 0.045f) * at);
        u.Rigid(Hand, Cyl(Body, 0.032f, Length - 0.14f, 10), At(0f, 0.16f + ((Length - 0.14f) * 0.5f), 0.072f) * at);
        if (Shroud is { } shroud)
        {
            u.Rigid(Hand, Box(shroud, 0.072f, Length * 0.52f, 0.082f, 0.01f), At(0f, 0.2f + (Length * 0.24f),
                0.076f) * at);
        }
        AttachTetherAndClaw(u, at);
        WeaponGrip.AttachForegrip(u, Hand, at, new(0f, 0f, 0.065f), Fore, Aim, Body);
    }

    private void AttachTetherAndClaw(UnitBuild u, Matrix4x4 at)
    {
        float bracketY = 0.36f;
        u.Rigid(Hand, Box(Body, 0.042f, 0.18f, 0.065f, 0.008f), At(0f, bracketY, 0.01f) * at);
        for (int k = 0; k < Loops; k++)
        {
            float y = bracketY - 0.055f + (k * 0.052f);
            Matrix4x4 ringAt = Rot(0f, 10f, 90f) * At(0f, y, -0.062f) * at;
            u.Rigid(Hand, Torus.Of(Tether, 0.062f, 0.011f, 14, 6), ringAt);
        }
        for (int c = 0; c < Bands; c++)
        {
            float cy = Length * (0.46f + (0.36f * c / Math.Max(1, Bands)));
            u.Rigid(Hand, Cyl(Accent, 0.052f, 0.042f, 10), At(0f, cy, 0.074f) * at);
            u.Rigid(Hand, Cyl(Tether, 0.056f, 0.024f, 10), At(0f, cy, 0.074f) * at);
        }
        Matrix4x4 muzzle = At(0f, Length + 0.02f, 0.072f) * at;
        u.Rigid(Hand, Cyl(Claw, 0.046f, 0.06f, 10), muzzle);
        for (int p = 0; p < 3; p++)
        {
            float a = ((p * 120f) + 90f) * MathF.PI / 180f;
            Vector3 root = new(0.035f * MathF.Cos(a), 0f, 0.035f * MathF.Sin(a));
            Vector3 mid = new(0.082f * MathF.Cos(a), Harpoon * 0.55f, 0.082f * MathF.Sin(a));
            Vector3 tip = new(0.058f * MathF.Cos(a), Harpoon, 0.058f * MathF.Sin(a));
            u.Rigid(Hand, Tube(Claw, [root, mid, tip], [0.018f, 0.015f, 0.008f], 6), muzzle);
            u.Rigid(Hand, Ball(Glow, 0.019f, 8), At(tip) * muzzle);
        }
        u.Rigid(Hand, Spike(Claw, 0.024f, Harpoon * 0.85f, 6), At(0f, 0.02f, 0f) * muzzle);
    }
}
