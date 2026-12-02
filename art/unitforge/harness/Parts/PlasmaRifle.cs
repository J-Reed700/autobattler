using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A long plasma rifle held level along <see cref="Aim"/> in two hands: the rear fist (<see cref="Hand"/>) grips a
/// vertical pistol grip below the receiver, and the front fist (<see cref="Fore"/>) grips a vertical foregrip post
/// beneath the barrel, keeping both arms and fists clearly visible below the weapon. Features a receiver, compact
/// stock, glowing coolant core, one or more heat-sink torus collars near the muzzle, and a superheated muzzle tip.
/// </summary>
public sealed record PlasmaRifle : IPart
{
    private const float Haft = 0.016f;

    public string Hand { get; init; } = "hand.L";

    public string Fore { get; init; } = "hand.R";

    /// <summary>The way the barrel points, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = -Vector3.UnitX;

    /// <summary>Barrel length from the rear grip line to the muzzle.</summary>
    public float Length { get; init; } = 1.06f;

    /// <summary>Stock length behind the rear grip line.</summary>
    public float Butt { get; init; } = 0.22f;

    /// <summary>Number of heat-sink torus rings near the muzzle.</summary>
    public int Rings { get; init; } = 1;

    /// <summary>Receiver and stock housing material.</summary>
    public MaterialSlot Receiver { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Barrel and foregrip clamp material.</summary>
    public MaterialSlot Barrel { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Pistol grip and foregrip post material.</summary>
    public MaterialSlot Grip { get; init; } = MaterialSlot.Hide;

    /// <summary>Heat-sink torus ring(s) near the muzzle.</summary>
    public MaterialSlot HeatSink { get; init; } = MaterialSlot.Plate;

    /// <summary>Glowing coolant core along the receiver.</summary>
    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>Superheated muzzle tip material.</summary>
    public MaterialSlot Muzzle { get; init; } = MaterialSlot.Lava;

    /// <summary>Armored shroud over the upper barrel and receiver, for elite variants.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>Trim collar on the receiver and heat-sink hub, for champion variants.</summary>
    public MaterialSlot? Trim { get; init; }

    public void Attach(UnitBuild u)
    {
        Vector3 line = Vector3.Normalize(Aim);
        Matrix4x4 rear = Hands.Grip(u, Hand, Vector3.UnitY);
        Matrix4x4 gun = GunFrame(u, Hand, rear, line);
        u.Rigid(Hand, Tube(Grip, [new(0, -0.075f, 0), new(0, 0.1f, 0)], Haft, 8), rear);
        u.Rigid(Hand, Ball(Grip, 0.022f, 8), At(0, -0.082f, 0) * rear);
        AttachReceiver(u, gun);
        AttachBarrel(u, gun);
        AttachForegrip(u, gun, line);
    }

    private void AttachReceiver(UnitBuild u, Matrix4x4 gun)
    {
        float b = -Butt;
        Matrix4x4 slab = new(gun.M21, gun.M22, gun.M23, 0, gun.M31, gun.M32, gun.M33, 0,
            gun.M11, gun.M12, gun.M13, 0, gun.M41, gun.M42, gun.M43, 1);
        u.Rigid(Hand, Slab(Receiver, 0.042f, 0.008f, V(b, -0.045f), V(b, 0.05f), V(-0.08f, 0.068f),
            V(0.04f, 0.068f), V(0.04f, 0.005f), V(-0.06f, -0.015f)), slab);
        u.Rigid(Hand, Box(Receiver, 0.074f, 0.3f, 0.095f, 0.014f), At(0, 0.1f, 0.025f) * gun);
        u.Rigid(Hand, Cyl(Core, 0.023f, 0.15f, 10), At(-0.045f, 0.13f, 0.035f) * gun);
        if (Shroud is { } shroud)
        {
            u.Rigid(Hand, Box(shroud, 0.068f, 0.44f, 0.056f, 0.01f), At(0, 0.4f, 0.044f) * gun);
        }
        if (Trim is { } trim)
        {
            u.Rigid(Hand, Box(trim, 0.084f, 0.048f, 0.106f, 0.008f), At(0, 0.25f, 0.022f) * gun);
        }
    }

    private void AttachBarrel(UnitBuild u, Matrix4x4 gun)
    {
        const float barrelZ = 0.026f;
        u.Rigid(Hand, Box(Barrel, 0.046f, Length - 0.16f, 0.054f, 0.012f),
            At(0, (Length + 0.16f) / 2f, barrelZ) * gun);
        for (int k = 0; k < Rings; k++)
        {
            float y = Length - 0.21f - (k * 0.115f);
            u.Rigid(Hand, Torus.Of(HeatSink, 0.078f, 0.02f, 16, 8), At(0, y, barrelZ) * gun);
            if (Trim is { } trim)
            {
                u.Rigid(Hand, Cyl(trim, 0.042f, 0.038f, 10), At(0, y, barrelZ) * gun);
            }
        }
        u.Rigid(Hand, Cyl(Barrel, 0.038f, 0.046f, 10), At(0, Length - 0.045f, barrelZ) * gun);
        u.Rigid(Hand, Cyl(Muzzle, 0.026f, 0.06f, 10), At(0, Length - 0.005f, barrelZ) * gun);
    }

    private void AttachForegrip(UnitBuild u, Matrix4x4 gun, Vector3 line)
    {
        Vector3 origin = StanceSpace.Posed(u, Hand, gun.Translation);
        Matrix4x4 fist = Hands.Grip(u, Fore, Vector3.UnitY);
        Vector3 to = Reaching(u, fist, origin, line);
        fist = Hands.Grip(u, Fore, to);
        to = Reaching(u, fist, origin, line);
        float span = to.Length();
        u.Rigid(Fore, Tube(Grip, [new(0, -0.07f, 0), new(0, span, 0)], Haft, 8), fist);
        u.Rigid(Fore, Box(Barrel, 0.064f, 0.056f, 0.068f, 0.01f), At(0, span, 0) * fist);
    }

    private Vector3 Reaching(UnitBuild u, Matrix4x4 fist, Vector3 origin, Vector3 line)
    {
        Vector3 held = StanceSpace.Posed(u, Fore, fist.Translation), off = held - origin;
        return origin + (Vector3.Dot(off, line) * line) - held;
    }

    private static Matrix4x4 GunFrame(UnitBuild u, string hand, Matrix4x4 rear, Vector3 line)
    {
        Vector3 origin = StanceSpace.Posed(u, hand, rear.Translation) + new Vector3(0, 0.095f, 0);
        Vector3 z = Vector3.Normalize(Vector3.UnitY - (Vector3.Dot(Vector3.UnitY, line) * line));
        Vector3 x = Vector3.Cross(line, z);
        var posed = new Matrix4x4(x.X, x.Y, x.Z, 0, line.X, line.Y, line.Z, 0, z.X, z.Y, z.Z, 0,
            origin.X, origin.Y, origin.Z, 1);
        return StanceSpace.Unposed(u, hand, posed);
    }
}
