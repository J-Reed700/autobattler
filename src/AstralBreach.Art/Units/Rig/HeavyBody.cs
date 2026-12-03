using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A heavy dreadnought mech posed on a <see cref="MechSkeleton"/> with a tapered V-chassis, narrow piston waist,
/// wing-finned pauldrons, surface armor patterns, attached silhouette hooks, and optional visor/emblem stamps.
/// </summary>
public static class HeavyBody
{
    private const float ArmThickness = 0.112f;
    private const float HandUnit = 1f;

    public static void Build(ModelBuilder model, UnitArtProfile profile) =>
        BuildDetailed(model, profile, UnitArtCatalog.For(string.Empty, profile), [], []);

    public static void BuildDetailed(
        ModelBuilder model,
        UnitArtProfile profile,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(stamps);
        ArgumentNullException.ThrowIfNull(joints);
        float girth = 1f + (0.20f * profile.Bulk);
        MechPose pose = (Math.Abs(recipe.PoseVariant) % 3) switch
        {
            1 => MechPose.Striding,
            2 => MechPose.SiegeBraced,
            _ => MechPose.Sentinel,
        };
        MechSkeleton skeleton = MechSkeleton.Solve(girth, pose);
        SurfacePattern? pattern = UnitArtCatalog.ToSurfacePattern(recipe.Pattern);
        SculptBuilder torso = skeleton.TorsoFrame(model);

        AddLegs(model, torso, skeleton, girth);
        AddHull(torso, skeleton, girth, pattern);
        AddPauldrons(torso, girth, pattern);
        AddArms(model, torso, skeleton);
        HeadBuilder.Build(model, profile.Loadout.Head, skeleton.Head, new Vector3(0.175f, 0.165f, 0.175f), profile.Seed, sculptVisor: false);
        AddWeapons(model, profile, skeleton, torso, girth);

        BackKind back = profile.Loadout.Back == BackKind.None ? BackKind.Reactor : profile.Loadout.Back;
        BackGear.Build(model, back, skeleton.DorsalSocket, 0.38f * girth);
        SilhouetteHooks.AttachMech(torso, girth, recipe.Hook);
        CollectStampsAndJoints(skeleton, torso, girth, recipe, stamps, joints);
    }

    private static void AddLegs(ModelBuilder model, SculptBuilder torso, MechSkeleton skeleton, float girth)
    {
        new SculptBuilder(model).NewGroup();
        LimbBuilder.Leg(model, skeleton.RightLeg, 0.132f);
        LimbBuilder.Leg(model, skeleton.LeftLeg, 0.132f);
        torso.NewGroup()
             .BevelBox(new Vector3(0f, -0.14f, 0f), new Vector3(0.24f * girth, 0.09f, 0.16f), 0.035f, MaterialSlot.Gunmetal)
             .Cylinder(Vector3.Zero, 0.135f * girth, 0.11f, 0.02f, MaterialSlot.Gunmetal)
             .Torus(new Vector3(0f, -0.02f, 0f), 0.16f * girth, 0.024f, MaterialSlot.Trim);
    }

    private static void AddHull(SculptBuilder torso, MechSkeleton skeleton, float girth, SurfacePattern? pattern)
    {
        float zDepth = 0.21f * girth;
        torso.NewGroup().WithPattern(pattern)
             .Extrude(new Vector3(0f, 0.30f, 0f), RigProfiles.TitanChassis, zDepth, MaterialSlot.Armor, 0.038f)
             .TaperedBox(new Vector3(0f, 0.32f, zDepth * 0.86f), new Vector3(0.18f * girth, 0.15f, 0.075f), 1.38f, 0.03f, MaterialSlot.Plate, Rotations.AboutX(-10f))
             .WithPattern(null)
             .BevelBox(new Vector3(0f, 0.30f, zDepth * 1.18f), new Vector3(0.055f, 0.15f, 0.035f), 0.012f, MaterialSlot.Trim)
             .Crystal(new Vector3(0f, 0.38f, (zDepth * 1.24f) + 0.02f), new Vector3(0.065f, 0.088f, 0.04f), MaterialSlot.Energy)
             .BevelBox(new Vector3(0f, 0.56f, -0.05f), new Vector3(0.22f * girth, 0.065f, 0.16f), 0.025f, MaterialSlot.Plate);
        _ = skeleton;
    }

    private static void AddPauldrons(SculptBuilder torso, float girth, SurfacePattern? pattern)
    {
        Vector3 wingPos = new(0.52f * girth, 0.52f, 0f);
        torso.NewGroup().WithPattern(pattern)
             .Pair(new BevelBoxShape(new Vector3(0.16f, 0.13f, 0.19f), 0.045f), new Vector3(0.49f * girth, 0.48f, 0f), MaterialSlot.Plate, Rotations.AboutZ(-16f))
             .Pair(new PolygonExtrudeShape(RigProfiles.TitanWingFin, 0.038f, 0.01f), wingPos, MaterialSlot.Armor, Rotations.AboutZ(-14f))
             .WithPattern(null)
             .Pair(new BevelBoxShape(new Vector3(0.165f, 0.026f, 0.195f), 0.01f), new Vector3(0.50f * girth, 0.42f, 0f), MaterialSlot.Trim, Rotations.AboutZ(-16f));
    }

    private static void AddArms(ModelBuilder model, SculptBuilder torso, MechSkeleton skeleton)
    {
        LimbBuilder.Arm(model, skeleton.RightArm, ArmThickness);
        LimbBuilder.Arm(model, skeleton.LeftArm, ArmThickness);
        _ = torso;
    }

    private static void AddWeapons(ModelBuilder model, UnitArtProfile profile, MechSkeleton skeleton, SculptBuilder torso, float girth)
    {
        WeaponKind weapon = profile.Loadout.MainHand;
        if (weapon == WeaponKind.ShoulderCannon)
        {
            WeaponMount.ShoulderCannon(model, skeleton.RightShoulderMount, 0.11f);
            weapon = WeaponKind.Gauntlets;
        }

        if (weapon is WeaponKind.Gauntlets or WeaponKind.Claws)
        {
            MeleeWeapons.Gauntlet(model, skeleton.RightArm.End, 0.145f);
            MeleeWeapons.Gauntlet(model, skeleton.LeftArm.End, 0.145f);
        }
        else
        {
            HandGrip main = HandGrip.Solve(skeleton.RightArm, new Vector3(0.22f, 0.95f, 0.22f), HandUnit);
            HandGrip off = HandGrip.Solve(skeleton.LeftArm, Vector3.UnitY, HandUnit);
            WeaponMount.MainHand(model, weapon, (main, off), profile.Seed);
        }

        WeaponMount.OffHand(model, profile.Loadout.OffHand, skeleton.LeftArm, torso.FrameRotation, ArmThickness);
        _ = girth;
    }

    private static void CollectStampsAndJoints(
        MechSkeleton skeleton,
        SculptBuilder torso,
        float girth,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        Vector3 headAnchor = skeleton.Head + Vector3.Transform(new Vector3(0f, 0.01f, 0.175f), skeleton.HeadRotation);
        stamps.Add(StampLibrary.VisorSlit(headAnchor));
        Vector3 chestAnchor = torso.ToWorld(new Vector3(0f, 0.28f, (0.21f * girth) + 0.12f));
        if (UnitArtCatalog.ToEmblemStamp(recipe.Emblem, chestAnchor) is PixelStamp emblem)
        {
            stamps.Add(emblem);
        }

        joints.AddRange([skeleton.Pelvis, skeleton.Waist, skeleton.Chest, skeleton.Head, skeleton.RightArm.Root, skeleton.RightArm.End, skeleton.LeftArm.Root, skeleton.LeftArm.End]);
    }
}
