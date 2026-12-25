using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rendering;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>Puts a unit's main-hand weapon and off-hand item into its hands (or onto its shoulder).</summary>
public static class WeaponMount
{
    public static void MainHand(ModelBuilder model, WeaponKind weapon, (HandGrip Main, HandGrip Off) grips, uint seed)
    {
        ArgumentNullException.ThrowIfNull(model);
        SculptBuilder g = Held(model, grips.Main);
        switch (weapon)
        {
            case WeaponKind.Rifle: RangedWeapons.Rifle(g, 0.42f); break;
            case WeaponKind.Railgun: RangedWeapons.Railgun(g); break;
            case WeaponKind.Carbine: RangedWeapons.Carbine(g); break;
            case WeaponKind.Sword: MeleeWeapons.Sword(g, 0.62f, 0.045f); break;
            case WeaponKind.Greatsword: MeleeWeapons.Greatsword(g); break;
            case WeaponKind.Lance: MeleeWeapons.Lance(g, 1.05f); break;
            case WeaponKind.Scythe: MeleeWeapons.Scythe(g, 1.0f); break;
            case WeaponKind.Hammer: MeleeWeapons.Hammer(g, 0.09f + ((seed & 1u) * 0.03f)); break;
            case WeaponKind.Staff: ArcaneGear.Staff(g, 1.0f, seed); break;
            case WeaponKind.TwinBlades: MeleeWeapons.TwinBlades(g, Held(model, grips.Off)); break;
            case WeaponKind.Gauntlets or WeaponKind.Claws:
                MeleeWeapons.Gauntlet(model, grips.Main.Center, 0.085f);
                MeleeWeapons.Gauntlet(model, grips.Off.Center, 0.085f);
                break;
            case WeaponKind.ShoulderCannon or WeaponKind.None:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(weapon), weapon, "Unsupported weapon kind.");
        }
    }

    public static void ShoulderCannon(ModelBuilder model, Vector3 shoulder, float calibre)
    {
        ArgumentNullException.ThrowIfNull(model);
        RangedWeapons.ShoulderCannon(Aimed(model, shoulder + new Vector3(0.04f, 0.2f, -0.06f), new Vector3(0.1f, 0.22f, 1f)), calibre);
    }

    /// <summary>
    /// Straps a shield or barrier to the outside of <paramref name="arm"/>'s forearm, clear of its
    /// <paramref name="forearmRadius"/> and faced the way the body does, or floats an orb just past its fist.
    /// </summary>
    public static void OffHand(ModelBuilder model, OffHandKind item, Limb arm, Quaternion facing, float forearmRadius)
    {
        ArgumentNullException.ThrowIfNull(arm);
        switch (item)
        {
            case OffHandKind.Shield: ArcaneGear.Shield(OnForearm(model, arm, facing, forearmRadius + 0.03f), 0.30f); break;
            case OffHandKind.EnergyBarrier: ArcaneGear.EnergyBarrier(OnForearm(model, arm, facing, forearmRadius + 0.045f), 0.30f); break;
            case OffHandKind.Orb: ArcaneGear.Orb(model, arm.Beyond(forearmRadius * 1.5f)); break;
            case OffHandKind.None: break;
            default: throw new ArgumentOutOfRangeException(nameof(item), item, "Unsupported off-hand kind.");
        }
    }

    private static SculptBuilder Aimed(ModelBuilder model, Vector3 origin, Vector3 aim) =>
        new(model, origin, Rotations.Broadside(aim, CameraAngle.ThreeQuarter.ToViewer));

    private static SculptBuilder Held(ModelBuilder model, HandGrip grip)
    {
        ArgumentNullException.ThrowIfNull(grip);
        return Aimed(model, grip.Center, grip.Axis);
    }

    private static SculptBuilder OnForearm(ModelBuilder model, Limb arm, Quaternion facing, float standoff)
    {
        Vector3 along = arm.LowerDirection;
        Vector3 front = Vector3.Transform(Vector3.UnitZ, facing);
        Vector3 face = front - (along * Vector3.Dot(front, along));
        face = face.LengthSquared() > 1e-6f ? Vector3.Normalize(face) : front;
        Vector3 up = Vector3.UnitY - (face * Vector3.Dot(Vector3.UnitY, face));
        Quaternion rotation = Rotations.Broadside(up.LengthSquared() > 1e-6f ? up : along, face);
        return new(model, arm.AlongLower(0.5f) + (face * standoff), rotation);
    }
}
