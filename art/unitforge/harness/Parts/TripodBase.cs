using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A squat three-legged mechanical tripod base firmly planted on the ground for a turret or field gun, with wide
/// foot pads, cross-bracing struts, optional bolted leg shields, and an optional ring of ground sandbags.
/// </summary>
public sealed record TripodBase : IPart
{
    public string Bone { get; init; } = "base";

    /// <summary>Height of the central tripod hub where the legs meet.</summary>
    public float HubHeight { get; init; } = 0.40f;

    /// <summary>Ground radius out to the tripod foot pads.</summary>
    public float Spread { get; init; } = 0.46f;

    /// <summary>Thickness of the tripod box legs.</summary>
    public float LegThick { get; init; } = 0.09f;

    /// <summary>Whether to weld extra armour plates onto the tripod legs (elite/champion).</summary>
    public bool LegArmour { get; init; }

    /// <summary>Whether to ring the tripod base with ground sandbags (elite/champion).</summary>
    public bool Sandbags { get; init; }

    public MaterialSlot Legs { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Hub { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Plates { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Bag { get; init; } = MaterialSlot.Stone;

    public void Attach(UnitBuild u)
    {
        u.Rigid(Bone, Cyl(Hub, 0.19f, 0.14f, 12, 0.014f), At(0f, HubHeight - 0.02f, 0f));
        foreach (float offset in new[] { 62f, -62f, 180f })
        {
            float a = (Faceted.Viewer + offset) * MathF.PI / 180f;
            Matrix4x4 turn = Matrix4x4.CreateRotationY(-a);
            AttachLeg(u, turn);
        }
        if (Sandbags) AttachSandbags(u);
    }

    private void AttachLeg(UnitBuild u, Matrix4x4 turn)
    {
        Vector3 top = new(0.11f, HubHeight - 0.02f, 0f);
        Vector3 foot = new(Spread, 0.045f, 0f);
        Vector3 mid = Vector3.Lerp(top, foot, 0.52f);
        float len = Vector3.Distance(top, foot);
        float tilt = MathF.Atan2(top.Y - foot.Y, foot.X - top.X);
        Matrix4x4 strut = Matrix4x4.CreateRotationZ(-tilt) * At(mid) * turn;
        u.Rigid(Bone, Box(Legs, len, LegThick, LegThick * 1.15f, 0.012f), strut);
        u.Rigid(Bone, Box(Hub, 0.15f, 0.08f, 0.15f, 0.012f), At(Spread, 0.04f, 0f) * turn);
        u.Rigid(Bone, Box(Hub, Spread * 0.65f, 0.045f, 0.055f, 0.008f), At(Spread * 0.45f, 0.16f, 0f) * turn);
        if (LegArmour)
        {
            u.Rigid(Bone, Box(Plates, len * 0.56f, LegThick * 1.25f, LegThick * 1.45f, 0.012f),
                Matrix4x4.CreateRotationZ(-tilt) * At(Vector3.Lerp(top, foot, 0.48f) + new Vector3(0f, 0.025f,
                    0f)) * turn);
        }
    }

    private void AttachSandbags(UnitBuild u)
    {
        const int bags = 8;
        float ring = Spread * 0.72f;
        for (int k = 0; k < bags; k++)
        {
            float a = (Faceted.Viewer + 22f + (k * 360f / bags)) * MathF.PI / 180f;
            Matrix4x4 at = Matrix4x4.CreateRotationY(-a) * At(ring * MathF.Cos(a), 0.075f, ring * MathF.Sin(a));
            u.Rigid(Bone, Ball(Bag, 0.095f, 0.075f, 0.15f, 10, 6), at);
            u.Rigid(Bone, Ball(Bag, 0.082f, 0.068f, 0.13f, 8, 5), At(0f, 0.085f, 0f) * at);
        }
    }
}
