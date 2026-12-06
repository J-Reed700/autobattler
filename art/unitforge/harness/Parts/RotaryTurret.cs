using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A scavenged four-barrel rotary turret gun behind an angled hazard-striped sheet-metal blast shield, with a
/// cylindrical spotlight optic lamp on top and an optional tall champion siren/beacon mast. Aimed along
/// <see cref="Aim"/>; pair its top lamp with <see cref="Faces.TurretOptic"/>.
/// </summary>
public sealed record RotaryTurret : IPart
{
    public string ShaftBone { get; init; } = "shaft";

    public string CrownBone { get; init; } = "crown";

    /// <summary>Horizontal direction the rotary gun and blast shield aim toward.</summary>
    public Vector3 Aim { get; init; } = Vector3.Normalize(new(-0.62f, 0f, 0.78f));

    /// <summary>Height of the gun trunnion / barrel cluster axis.</summary>
    public float GunHeight { get; init; } = 0.66f;

    /// <summary>Height of the spotlight optic centre on the crown.</summary>
    public float OpticHeight { get; init; } = 1.01f;

    /// <summary>Whether to weld extra side armour sheets and thicken the gun shield (elite/champion).</summary>
    public bool Armoured { get; init; }

    /// <summary>Whether to raise a tall siren mast with a glowing beacon above the turret crown (champion).</summary>
    public bool SirenMast { get; init; }

    public MaterialSlot Barrels { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Shield { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Armour { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Hazard { get; init; } = MaterialSlot.Trim;

    public MaterialSlot StripeDark { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Muzzles { get; init; } = MaterialSlot.Lava;

    /// <summary>Returns the bind-space position and normal of the spotlight optic lens face.</summary>
    public (Vector3 At, Vector3 Normal) OpticFace()
    {
        Vector3 dir = Vector3.Normalize(Aim with { Y = 0f });
        return (new Vector3(0f, OpticHeight, 0f) + (dir * 0.135f), dir);
    }

    public void Attach(UnitBuild u)
    {
        Vector3 dir = Vector3.Normalize(Aim with { Y = 0f });
        float yaw = MathF.Atan2(dir.X, dir.Z);
        Matrix4x4 aimFrame = Matrix4x4.CreateRotationY(yaw) * At(0f, GunHeight, 0f);
        AttachReceiverAndBarrels(u, aimFrame);
        AttachBlastShield(u, aimFrame);
        AttachSpotlight(u, yaw);
        AttachSiren(u, yaw);
    }

    private void AttachReceiverAndBarrels(UnitBuild u, Matrix4x4 aimFrame)
    {
        u.Rigid(ShaftBone, Cyl(Barrels, 0.13f, 0.30f, 12, 0.012f), At(0f, -0.14f, 0f) * aimFrame);
        u.Rigid(ShaftBone, Box(Barrels, 0.22f, 0.22f, 0.34f, 0.018f), At(0f, 0f, -0.05f) * aimFrame);
        u.Rigid(ShaftBone, Slab(Armour, 0.16f, 0.014f, Polygons.Regular(12, 0.115f)),
            Rot(0f, 90f, 0f) * At(0.14f, -0.02f, -0.08f) * aimFrame);

        float spread = 0.052f, barrelLen = 0.56f;
        foreach (var (bx, by) in new[] { (-spread, spread), (spread, spread), (-spread, -spread), (spread, -spread) })
        {
            Matrix4x4 b = Rot(90f) * At(bx, by, 0.34f) * aimFrame;
            u.Rigid(ShaftBone, Cyl(Barrels, 0.032f, barrelLen, 10, 0.004f), b);
            u.Rigid(ShaftBone, Cyl(Muzzles, 0.024f, 0.022f, 8, 0.002f), At(0f, (barrelLen * 0.5f) + 0.005f, 0f) * b);
        }
        u.Rigid(ShaftBone, Slab(Shield, 0.055f, 0.008f, Polygons.Regular(12, 0.105f)), At(0f, 0f, 0.53f) * aimFrame);
        u.Rigid(ShaftBone, Slab(Armour, 0.06f, 0.008f, Polygons.Regular(12, 0.11f)), At(0f, 0f, 0.34f) * aimFrame);
        u.Rigid(ShaftBone, Cyl(Barrels, 0.118f, 0.08f, 12, 0.008f), Rot(90f) * At(0f, 0f, 0.19f) * aimFrame);
    }

    private void AttachBlastShield(UnitBuild u, Matrix4x4 aimFrame)
    {
        float thick = Armoured ? 0.068f : 0.048f, width = Armoured ? 0.50f : 0.44f;
        Matrix4x4 shieldAt = Rot(-16f) * At(0f, 0.02f, 0.17f) * aimFrame;
        u.Rigid(ShaftBone, Box(Shield, width, 0.36f, thick, 0.012f), shieldAt);

        Matrix4x4 front = At(0f, 0f, (thick * 0.5f) + 0.012f) * shieldAt;
        u.Rigid(ShaftBone, Box(Barrels, width * 1.02f, 0.088f, 0.032f, 0.005f), At(0f, 0.148f, -0.006f) * front);
        u.Rigid(ShaftBone, Box(Armour, width * 0.96f, 0.068f, 0.034f, 0.005f), At(0f, 0.148f, 0.002f) * front);
        u.Rigid(ShaftBone, Box(StripeDark, width * 0.98f, 0.020f, 0.036f, 0.003f), At(0f, 0.106f, 0.003f) * front);
        u.Rigid(ShaftBone, Box(StripeDark, width * 0.92f, 0.09f, 0.024f, 0.004f), At(0f, -0.135f, 0f) * front);
        u.Rigid(ShaftBone, Box(Hazard, width * 0.88f, 0.042f, 0.028f, 0.004f), At(0f, -0.135f, 0.006f) * front);

        if (Armoured)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                u.Rigid(ShaftBone, Box(Armour, 0.16f, 0.34f, 0.052f, 0.01f),
                    Rot(0f, side * -28f, 0f) * At(side * (width * 0.52f), 0f, -0.04f) * shieldAt);
            }
            u.Rigid(ShaftBone, Box(Barrels, width * 1.02f, 0.095f, 0.092f, 0.010f), At(0f, 0.212f, -0.006f) * shieldAt);
            u.Rigid(ShaftBone, Box(Armour, width * 0.95f, 0.072f, 0.094f, 0.010f), At(0f, 0.205f, 0.006f) * shieldAt);
        }
    }

    private void AttachSpotlight(UnitBuild u, float yaw)
    {
        Matrix4x4 lamp = Matrix4x4.CreateRotationY(yaw) * At(0f, OpticHeight, 0f);
        u.Rigid(CrownBone, Box(Barrels, 0.14f, 0.19f, 0.14f, 0.012f), At(0f, -0.12f, -0.02f) * lamp);
        u.Rigid(CrownBone, Cyl(Barrels, 0.12f, 0.20f, 12, 0.01f), Rot(90f) * At(0f, 0f, 0.02f) * lamp);
        u.Rigid(CrownBone, Slab(Hazard, 0.036f, 0.006f, Polygons.Regular(14, 0.126f)), At(0f, 0f, 0.10f) * lamp);
        u.Rigid(CrownBone, Slab(StripeDark, 0.032f, 0.005f, Polygons.Regular(14, 0.105f)), At(0f, 0f, 0.12f) * lamp);
    }

    private void AttachSiren(UnitBuild u, float yaw)
    {
        Matrix4x4 frame = Matrix4x4.CreateRotationY(yaw) * At(0f, OpticHeight, 0f);
        u.Rigid(CrownBone, Cyl(Barrels, 0.045f, 0.10f, 8, 0.006f), At(-0.12f, 0.05f, -0.06f) * frame);
        u.Rigid(CrownBone, Shape.Lathe(Hazard, [V(0f, 0f), V(0.032f, 0f), V(0.068f, 0.10f), V(0.055f, 0.10f), V(0f,
            0.04f)], 10),
            Rot(90f, 0f, 0f) * At(-0.12f, 0.10f, -0.03f) * frame);
        if (!SirenMast) return;

        u.Rigid(CrownBone, Cyl(Barrels, 0.04f, 0.34f, 8, 0.005f), At(0.03f, 0.22f, -0.11f) * frame);
        u.Rigid(CrownBone, Box(Armour, 0.32f, 0.055f, 0.07f, 0.008f), At(0.03f, 0.26f, -0.11f) * frame);
        u.Rigid(CrownBone, Box(Hazard, 0.13f, 0.05f, 0.13f, 0.008f), At(0.03f, 0.34f, -0.11f) * frame);
        u.Rigid(CrownBone, Cyl(Muzzles, 0.075f, 0.11f, 10, 0.012f), At(0.03f, 0.41f, -0.11f) * frame);
        u.Rigid(CrownBone, Cyl(Hazard, 0.082f, 0.035f, 10, 0.005f), At(0.03f, 0.47f, -0.11f) * frame);
    }
}
