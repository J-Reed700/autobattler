using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Machine legs on every numbered leg of a hand-written walker (see <see cref="LegBones"/>): a round thigh rod from the
/// hip, ball joints at the knee and ankle, a spike jutting up from each knee, a tapered plated greave down the shin and a
/// pointed foot. An optional knee plate armours the top of each greave on the side that faces the viewer.
/// </summary>
public sealed record StiltLegs : IPart
{
    /// <summary>The thigh rod's radius at the hip.</summary>
    public float Thigh { get; init; } = 0.035f;

    /// <summary>The greave's half-width at the knee; it tapers toward the ankle.</summary>
    public float Greave { get; init; } = 0.06f;

    /// <summary>The knee joint's radius.</summary>
    public float Joint { get; init; } = 0.05f;

    /// <summary>The length of the spike that juts up from each knee.</summary>
    private const float Spike = 0.12f;

    public MaterialSlot Rod { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The armour plate over each knee, or none.</summary>
    public MaterialSlot? KneePlate { get; init; }

    public void Attach(UnitBuild u)
    {
        for (int k = 1; k <= LegBones.Count(u.Rig); k++) Leg(u, k);
    }

    private void Leg(UnitBuild u, int leg)
    {
        string thigh = LegBones.Thigh(leg), shin = LegBones.Shin(leg), foot = LegBones.Foot(leg);
        Vector3 hip = u.Rig.Head[u.Rig[thigh]], knee = u.Rig.Head[u.Rig[shin]], ankle = u.Rig.Head[u.Rig[foot]], toe = u.Rig.Tail[u.Rig[foot]];
        Vector3 spoke = Vector3.Normalize(knee with { Y = 0 });
        u.Rigid(thigh, Tube(Rod, [hip, knee], [Thigh, Thigh * 0.8f], 8), Id);
        u.Rigid(shin, Ball(Rod, Joint, 10), At(knee));
        Vector3 rise = Vector3.Normalize((knee - hip) + (Vector3.UnitY * 0.6f));
        u.Rigid(shin, Kit.Spike(Plate, Joint * 0.8f, Spike, 4).Moved(Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, rise)) * At(knee)), Id);
        Vector3 down = ankle - knee;
        Vector3[] greave = [knee + (down * 0.04f), knee + (down * 0.45f), knee + (down * 0.97f)];
        u.Rigid(shin, Tube(Plate, greave, [Greave, Greave * 0.78f, Greave * 0.42f], 4, 0.62f, spoke, faceted: true), Id);
        u.Rigid(foot, Ball(Rod, Joint * 0.62f, 8), At(ankle));
        u.Rigid(foot, Tube(Rod, [ankle, toe], [Thigh * 0.9f, 0.006f], 6), Id);
        if (KneePlate is MaterialSlot plate) u.Rigid(shin, Shield(plate), Facing(knee + (down * 0.12f), -down, Faceted.Normal(1, Faceted.Viewer, 0), Greave * 0.6f));
    }

    /// <summary>A shield-shaped plate pointing down the shin, flat in X/Y.</summary>
    private Shape Shield(MaterialSlot slot)
    {
        float w = Greave * 1.15f, h = Greave * 1.3f;
        return Slab(slot, 0.03f, 0.008f, V(-w, h), V(-w, 0), V(0, -h * 0.9f), V(w, 0), V(w, h));
    }

    /// <summary>A frame at <paramref name="at"/> with Y along <paramref name="up"/> and Z out along <paramref name="outward"/>, pushed out by <paramref name="lift"/>.</summary>
    private static Matrix4x4 Facing(Vector3 at, Vector3 up, Vector3 outward, float lift)
    {
        Vector3 y = Vector3.Normalize(up), z = Vector3.Normalize(outward - (Vector3.Dot(outward, y) * y)), x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, at.X + (z.X * lift), at.Y + (z.Y * lift), at.Z + (z.Z * lift), 1);
    }
}
