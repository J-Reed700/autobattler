using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pepperbox hand cannon gripped in <see cref="Hand"/> and levelled along <see cref="Aim"/>: the fist closes on a short
/// grip, and in front of it an eight-sided armoured receiver, a drum with one band round it, and a ring of barrels, each
/// with a glowing muzzle. The fist and the forearm behind it stay bare, so it reads as a gun held in a hand: a housing
/// closed over the forearm made the arm itself the barrel. The receiver is plain, as rings or rivets on it stripe it at
/// board size, and it is turned about its grip with its top kept up, so the barrels' ring stands upright however it is
/// aimed. <see cref="Shroud"/> lays an armour plate along the receiver's top and <see cref="Count"/> rings more barrels
/// round the drum; <see cref="Badge"/> sets a four-point star on the receiver's flank toward the viewer and flares a bell
/// of the same metal round the muzzles, changing the gun's outline and not just its colour.
/// </summary>
public sealed record SalvoCannon : IPart
{
    /// <summary>The receiver's profile as (radius, length) from the front of the fist toward the drum.</summary>
    private static Vector2[] Receiver => [V(0f, 0.05f), V(0.058f, 0.05f), V(0.082f, 0.08f), V(0.094f, 0.17f), V(0.1f, 0.23f), V(0f, 0.23f)];

    /// <summary>Where the drum sits, where the barrels start and end, and how far they sit off the gun's axis.</summary>
    private const float Drum = 0.25f, Breech = 0.27f, Muzzle = 0.45f, Spread = 0.062f;

    /// <summary>The viewer, in the unit's stance.</summary>
    private static readonly Vector3 Viewer = new(0.43f, 0.25f, 0.87f);

    public string Hand { get; init; } = "hand.R";

    /// <summary>The way the barrels point, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = Vector3.UnitZ;

    public MaterialSlot Housing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Barrels { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The band round the drum.</summary>
    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Muzzles { get; init; } = MaterialSlot.Lava;

    /// <summary>A plate curved over the top of the receiver, when set.</summary>
    public MaterialSlot? Shroud { get; init; }

    /// <summary>How many barrels ring the gun's axis.</summary>
    public int Count { get; init; } = 3;

    /// <summary>A four-point star on the receiver's flank and a bell flared round the muzzles, when set.</summary>
    public MaterialSlot? Badge { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = StanceSpace.TurnedToward(u, Hand, Hands.Grip(u, Hand, Aim), Vector3.UnitY);
        u.Rigid(Hand, Cyl(Barrels, 0.02f, 0.15f, 8), At(0, -0.02f, 0) * at);
        u.Rigid(Hand, Ball(Barrels, 0.026f, 0.022f, 0.026f, 8, 4), At(0, -0.1f, 0) * at);
        u.Rigid(Hand, Shape.Lathe(Housing, Receiver, 8, faceted: true, startDegrees: 22.5f), at);
        u.Rigid(Hand, Cyl(Barrels, 0.105f, 0.05f, 12), At(0, Drum, 0) * at);
        u.Rigid(Hand, Cyl(Bands, 0.11f, 0.016f, 12), At(0, Drum + 0.023f, 0) * at);
        for (int k = 0; k < Count; k++) BarrelOn(u, at, Around(k));
        if (Shroud is { } plate) u.Rigid(Hand, Shell(plate, [V(0.112f, 0.08f), V(0.118f, 0.22f)], 0.014f, 150f, null, 90f, 12), at);
        if (Badge is { } badge) BadgeOn(u, at, badge);
    }

    /// <summary>A four-point star wrapped on the receiver's flank toward the viewer, and a flared bell round the muzzles.</summary>
    private void BadgeOn(UnitBuild u, Matrix4x4 at, MaterialSlot badge)
    {
        Vector3 across = Vector3.TransformNormal(Vector3.UnitX, at * StanceSpace.Of(u, Hand));
        float flank = Vector3.Dot(across, Viewer) >= 0 ? 1f : -1f;
        Shape star = Wrap.Around(Stars.FourPoint(badge, 0.064f, 0.014f, 0.34f), 0.104f);
        u.Rigid(Hand, star, At(0, 0, 0.104f) * Matrix4x4.CreateRotationY(flank * MathF.PI / 2f) * At(0, 0.15f, 0) * at);
        u.Rigid(Hand, Shell(badge, [V(Ring + 0.034f, -0.05f), V(Ring + 0.05f, 0f), V(Ring + 0.062f, 0.018f)], 0.012f, 360f, null, 90f, 16), At(0, Muzzle, 0) * at);
    }

    /// <summary>The angle round the gun's axis of barrel <paramref name="k"/>, the first on top.</summary>
    private float Around(int k) => (90f + (k * 360f / Count)) * MathF.PI / 180f;

    /// <summary>How far the barrels sit off the gun's axis: wider for more barrels, so neighbours don't fuse.</summary>
    private float Ring => Count > 3 ? 0.072f : Spread;

    /// <summary>One barrel round the gun's axis at <paramref name="angle"/> (0 is the gun's right, a quarter turn its top).</summary>
    private void BarrelOn(UnitBuild u, Matrix4x4 at, float angle)
    {
        Matrix4x4 off = At(Ring * MathF.Cos(angle), 0, Ring * MathF.Sin(angle)) * at;
        u.Rigid(Hand, Cyl(Barrels, 0.03f, Muzzle - Breech, 10), At(0, (Breech + Muzzle) / 2f, 0) * off);
        u.Rigid(Hand, Cyl(Barrels, 0.035f, 0.03f, 10), At(0, Muzzle - 0.015f, 0) * off);
        u.Rigid(Hand, Cyl(Muzzles, 0.023f, 0.012f, 8), At(0, Muzzle + 0.003f, 0) * off);
    }
}
