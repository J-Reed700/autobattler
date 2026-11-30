using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A heavy dreadnought mech sculpted with a 2.2:1 tapered polygon V-chassis, narrow mechanical piston waist,
/// wing-finned pauldrons, prominent elevated head, and dynamic asymmetrical IK stance.
/// </summary>
public static class HeavyBody
{
    private const float ArmThickness = 0.112f;

    /// <summary>The mech's fist, a gunmetal block at the wrist, measured in human hands.</summary>
    private const float HandUnit = 1f;

    public static void Build(ModelBuilder model, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        float girth = 1f + (0.20f * profile.Bulk);
        var upper = new SculptBuilder(model, Vector3.Zero, Rotations.AboutY(12f));
        AddLegs(model, upper, girth);
        AddHull(upper, girth);
        AddPauldrons(upper, girth);

        Limb rightArm = LimbBuilder.Arm(model, upper.ToWorld(new Vector3(0.46f * girth, 1.40f, 0f)), new Vector3(0.56f * girth, 0.90f, 0.34f), ArmThickness);
        Limb leftArm = LimbBuilder.Arm(model, upper.ToWorld(new Vector3(-0.46f * girth, 1.40f, 0f)), new Vector3(-0.56f * girth, 0.96f, 0.32f), ArmThickness);
        HeadBuilder.Build(model, profile.Loadout.Head, upper.ToWorld(new Vector3(0f, 1.68f, 0.10f)), new Vector3(0.175f, 0.165f, 0.175f), profile.Seed);
        AddWeapons(model, profile, (rightArm, leftArm), upper, girth);

        BackKind back = profile.Loadout.Back == BackKind.None ? BackKind.Reactor : profile.Loadout.Back;
        BackGear.Build(model, back, upper.ToWorld(new Vector3(0f, 1.44f, -0.26f * girth)), 0.38f * girth);
    }

    private static void AddLegs(ModelBuilder model, SculptBuilder upper, float girth)
    {
        float hipX = 0.24f * girth;
        LimbBuilder.Leg(model, upper.ToWorld(new Vector3(hipX, 0.78f, 0f)), new Vector3(hipX + 0.15f, 0f, 0.12f), 0.132f);
        LimbBuilder.Leg(model, upper.ToWorld(new Vector3(-hipX, 0.78f, 0f)), new Vector3(-hipX - 0.14f, 0f, -0.10f), 0.132f);
        upper.BevelBox(new Vector3(0f, 0.80f, 0f), new Vector3(0.24f * girth, 0.09f, 0.16f), 0.035f, MaterialSlot.Gunmetal)
             .Cylinder(new Vector3(0f, 0.94f, 0f), 0.135f * girth, 0.11f, 0.02f, MaterialSlot.Gunmetal)
             .Torus(new Vector3(0f, 0.92f, 0f), 0.16f * girth, 0.024f, MaterialSlot.Trim);
    }

    private static void AddHull(SculptBuilder upper, float girth)
    {
        float zDepth = 0.21f * girth;
        upper.Extrude(new Vector3(0f, 1.24f, 0f), RigProfiles.TitanChassis, zDepth, MaterialSlot.Armor, 0.038f)
             .TaperedBox(new Vector3(0f, 1.26f, zDepth * 0.86f), new Vector3(0.18f * girth, 0.15f, 0.075f), 1.38f, 0.03f, MaterialSlot.Plate, Rotations.AboutX(-10f))
             .BevelBox(new Vector3(0f, 1.24f, zDepth * 1.18f), new Vector3(0.055f, 0.15f, 0.035f), 0.012f, MaterialSlot.Trim)
             .Crystal(new Vector3(0f, 1.32f, (zDepth * 1.24f) + 0.02f), new Vector3(0.065f, 0.088f, 0.04f), MaterialSlot.Energy)
             .BevelBox(new Vector3(0f, 1.50f, -0.05f), new Vector3(0.22f * girth, 0.065f, 0.16f), 0.025f, MaterialSlot.Plate);
    }

    private static void AddPauldrons(SculptBuilder upper, float girth)
    {
        Vector3 wingPos = new(0.52f * girth, 1.46f, 0f);
        upper.Pair(new BevelBoxShape(new Vector3(0.16f, 0.13f, 0.19f), 0.045f), new Vector3(0.49f * girth, 1.42f, 0f), MaterialSlot.Plate, Rotations.AboutZ(-16f))
             .Pair(new PolygonExtrudeShape(RigProfiles.TitanWingFin, 0.038f, 0.01f), wingPos, MaterialSlot.Armor, Rotations.AboutZ(-14f))
             .Pair(new BevelBoxShape(new Vector3(0.165f, 0.026f, 0.195f), 0.01f), new Vector3(0.50f * girth, 1.36f, 0f), MaterialSlot.Trim, Rotations.AboutZ(-16f));
    }

    private static void AddWeapons(ModelBuilder model, UnitArtProfile profile, (Limb Right, Limb Left) arms, SculptBuilder upper, float girth)
    {
        WeaponKind weapon = profile.Loadout.MainHand;
        if (weapon == WeaponKind.ShoulderCannon)
        {
            WeaponMount.ShoulderCannon(model, upper.ToWorld(new Vector3(0.46f * girth, 1.54f, 0f)), 0.11f);
            weapon = WeaponKind.Gauntlets;
        }

        if (weapon is WeaponKind.Gauntlets or WeaponKind.Claws)
        {
            MeleeWeapons.Gauntlet(model, arms.Right.End, 0.145f);
            MeleeWeapons.Gauntlet(model, arms.Left.End, 0.145f);
        }
        else
        {
            HandGrip main = HandGrip.Solve(arms.Right, new Vector3(0.3f, 1f, 0.1f), HandUnit);
            HandGrip off = HandGrip.Solve(arms.Left, Vector3.UnitY, HandUnit);
            WeaponMount.MainHand(model, weapon, (main, off), profile.Seed);
        }

        WeaponMount.OffHand(model, profile.Loadout.OffHand, arms.Left, upper.FrameRotation, ArmThickness);
    }
}
