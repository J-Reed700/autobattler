using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long open twin-rail cannon carried at the hip, its barrel levelled along <see cref="Aim"/> in the stance: the rear
/// fist closes on a raked pistol grip under the receiver, a stock runs back from the breech to a butt plate, and the
/// barrel runs out to a muzzle yoke, a second rail standing over the first with a glowing channel between them, ringed
/// by coil windings spaced along it. The front fist closes on a short fore-grip post that rises to a clamp on the lower
/// rail, so both fists are plainly on the weapon. <see cref="Shroud"/> lays an armour plate over each rail's rear half;
/// <see cref="Coils"/> and <see cref="Length"/> make the cannon heavier. A rail gun, a coil rifle, a long-barrelled
/// field gun.
/// </summary>
public sealed record TwinRailCannon : IPart
{
    /// <summary>The fist on the rear of the cannon, which closes on the pistol grip.</summary>
    public string Hand { get; init; } = "hand.R";

    /// <summary>The fist on the front, which closes on the foregrip post.</summary>
    public string Fore { get; init; } = "hand.L";

    /// <summary>The way the barrel points, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitX;

    /// <summary>The barrel from the rear fist to the muzzle.</summary>
    public float Length { get; init; } = 1.6f;

    /// <summary>How far the breech stands behind the receiver.</summary>
    public float Rear { get; init; } = 0.26f;

    /// <summary>The gap from the lower rail's middle to the upper rail's.</summary>
    public float Gap { get; init; } = 0.1f;

    /// <summary>How far the pistol grip's top leans toward the muzzle.</summary>
    private const float Rake = 0.25f;

    /// <summary>The number of coil windings along the barrel.</summary>
    public int Coils { get; init; } = 4;

    /// <summary>An armour plate over each rail's rear half, when set.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>Flared muzzle accelerator fins at the barrel tip, when set.</summary>
    public bool Brake { get; init; }

    public MaterialSlot Rails { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The coil windings, the breech and the clamps.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing channel between the rails.</summary>
    public MaterialSlot Channel { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Vector3 along = Vector3.Normalize(Aim);
        Matrix4x4 fist = Hands.Grip(u, Hand, Vector3.Normalize(Vector3.UnitY + (Rake * along)));
        u.Rigid(Hand, Tube(Rails, [new(0, -0.1f, 0), new(0, 0.12f, 0)], 0.016f, 8), fist);
        u.Rigid(Hand, Box(Trim, 0.05f, 0.03f, 0.05f, 0.008f), At(0, -0.11f, 0) * fist);
        Matrix4x4 at = Barrel(u, fist, along);
        float mid = Gap / 2f;
        u.Rigid(Hand, Tube(Rails, [new(0, -Rear, 0), new(0, Length, 0)], 0.025f, 8), at);
        u.Rigid(Hand, Tube(Rails, [new(0, -Rear, Gap), new(0, Length, Gap)], 0.026f, 8), at);
        u.Rigid(Hand, Tube(Channel, [new(0, -Rear * 0.5f, mid), new(0, Length - 0.03f, mid)], 0.021f, 6), at);
        u.Rigid(Hand, Box(Trim, 0.075f, 0.085f, Gap + 0.095f, 0.012f), At(0, -Rear, mid) * at);
        u.Rigid(Hand, Box(Rails, 0.065f, 0.06f, Gap + 0.075f, 0.01f), At(0, Length - 0.02f, mid) * at);
        u.Rigid(Hand, Box(Rails, 0.075f, 0.22f, Gap + 0.04f, 0.01f), At(0, 0.0f, mid) * at);
        Stock(u, at, mid);
        for (int k = 0; k < Coils; k++)
        {
            float y = Length * (0.45f + (0.47f * k / Math.Max(1, Coils - 1)));
            u.Rigid(Hand, Torus.Of(Trim, mid + 0.034f, 0.021f, 14, 6), At(0, y, mid) * at);
        }
        if (Shroud is { } plate) Shrouded(u, at, plate);
        if (Brake) MuzzleBrake(u, at, mid);
        ForegripPost.Attach(u, new(Fore, Hand, at, Aim), Rails, Trim);
    }

    /// <summary>
    /// The barrel's frame: +Y along <paramref name="along"/> and +Z toward the stance's up, seated on the grip's top.
    /// </summary>
    private Matrix4x4 Barrel(UnitBuild u, Matrix4x4 fist, Vector3 along)
    {
        Vector3 y = Vector3.Normalize(LimbFrame.InFrame(u, Hand, fist, along)), up = LimbFrame.InFrame(u, Hand, fist,
            Vector3.UnitY);
        Vector3 z = Vector3.Normalize(up - (Vector3.Dot(up, y) * y)), x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0.12f, 0, 1) * fist;
    }

    /// <summary>The stock: a bar running back from the breech, with a butt plate across its end.</summary>
    private void Stock(UnitBuild u, Matrix4x4 at, float mid)
    {
        u.Rigid(Hand, Box(Rails, 0.06f, 0.3f, 0.07f, 0.01f), At(0, -Rear - 0.15f, mid * 0.6f) * at);
        u.Rigid(Hand, Box(Trim, 0.07f, 0.03f, 0.17f, 0.008f), At(0, -Rear - 0.3f, mid * 0.6f) * at);
    }

    /// <summary>A plate laid along the outside of each rail from the breech to before the first coil.</summary>
    private void Shrouded(UnitBuild u, Matrix4x4 at, MaterialSlot plate)
    {
        float span = (Length * 0.32f) + Rear;
        foreach (float z in new[] { -0.015f, Gap + 0.015f })
        {
            u.Rigid(Hand, Box(plate, 0.074f, span, 0.058f, 0.01f), At(0, (Length * 0.32f - Rear) / 2f, z) * at);
        }
    }

    /// <summary>Flared accelerator prongs flanking the muzzle top and bottom.</summary>
    private void MuzzleBrake(UnitBuild u, Matrix4x4 at, float mid)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            u.Rigid(Hand, Box(Rails, 0.07f, 0.14f, 0.05f, 0.008f),
                At(0, Length + 0.04f, mid + (side * (mid + 0.045f))) * at);
        }
    }
}
