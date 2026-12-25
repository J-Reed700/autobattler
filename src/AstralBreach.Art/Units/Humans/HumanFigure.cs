using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// Builds a humanoid unit: <see cref="Rig(UnitArtProfile, int)"/> poses an anatomical skeleton in the stance its weapons call for and
/// closes its fists on them; <see cref="BuildDetailed"/> sculpts the body, dresses it for its archetype, hands it its
/// gear, attaches its silhouette hook, and emits bone-anchored 2D pixel stamps and joint markers.
/// </summary>
public static class HumanFigure
{
    public static HumanRig Rig(UnitArtProfile profile) => Rig(profile, (int)(StableHash.Of((profile ?? throw new ArgumentNullException(nameof(profile))).Seed, 11) % 3u));

    public static HumanRig Rig(UnitArtProfile profile, int poseVariant)
    {
        ArgumentNullException.ThrowIfNull(profile);
        UnitLoadout loadout = profile.Loadout;
        Stance stance = Stance.For(loadout.MainHand, loadout.OffHand, poseVariant);
        HumanSkeleton skeleton = HumanSkeleton.Solve(BuildOf(profile, ArchetypeClassifier.Classify(loadout)), stance.Pose);
        HandGrip main = skeleton.Grip(skeleton.RightArm, stance.WeaponDirection);
        if (stance.TwoHanded)
        {
            skeleton = skeleton.WithLeftFistAt(main.Along(stance.OffHandOnHaft), stance.Pose.LeftElbow);
        }

        Vector3 offHaft = stance.TwoHanded ? main.Axis : stance.OffHandBlade ?? Vector3.UnitY;
        return new HumanRig(skeleton, stance, main, skeleton.Grip(skeleton.LeftArm, offHaft));
    }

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
        HumanRig rig = Rig(profile, recipe.PoseVariant);
        HumanSkeleton skeleton = rig.Skeleton;
        UnitLoadout loadout = profile.Loadout;
        HumanoidArchetype archetype = ArchetypeClassifier.Classify(loadout);
        bool armoured = profile.Plan == BodyPlan.Armoured;
        HumanSculptor.Sculpt(model, skeleton, armoured ? PowerArmourOutfit.Covering : CoveringFor(archetype));
        SurfacePattern? pattern = UnitArtCatalog.ToSurfacePattern(recipe.Pattern);
        if (armoured)
        {
            PowerArmourOutfit.Dress(model, skeleton, pattern);
        }
        else
        {
            Dress(model, skeleton, archetype, pattern);
        }

        HumanoidArchetype helmed = armoured ? HumanoidArchetype.Bulwark : archetype;
        EyeDetail eyes = UnitArtCatalog.HasFaceStamp(recipe.Expression) ? EyeDetail.RecessedForStamp : EyeDetail.Sculpted3D;
        HumanHead.Build(model, skeleton, loadout.Head, (helmed, HumanLook.For(profile)), eyes);
        AddGearAndHooks(model, skeleton, rig, profile, recipe);
        CollectStampsAndJoints(model, skeleton, loadout.Head, helmed, recipe, stamps, joints);
    }

    private static void AddGearAndHooks(ModelBuilder model, HumanSkeleton skeleton, HumanRig rig, UnitArtProfile profile, UnitArtRecipe recipe)
    {
        UnitLoadout loadout = profile.Loadout;
        float h = skeleton.Build.Height;
        Vector3 upperBack = skeleton.TorsoFrame(model).ToWorld(new Vector3(0f, 0.12f, -0.12f * skeleton.Build.Girth) * h);
        BackKind back = profile.Plan == BodyPlan.Armoured && loadout.Back == BackKind.None ? BackKind.Reactor : loadout.Back;
        BackGear.Build(model, back, upperBack, skeleton.Build.ShoulderHalfWidth);
        SilhouetteHooks.AttachHuman(model, skeleton, recipe.Hook);
        WeaponMount.MainHand(model, loadout.MainHand, (rig.MainGrip, rig.OffGrip), profile.Seed);
        if (loadout.MainHand == WeaponKind.ShoulderCannon)
        {
            WeaponMount.ShoulderCannon(model, skeleton.RightArm.Root, 0.07f + (0.02f * skeleton.Build.Heft));
        }

        if (!rig.Stance.TwoHanded)
        {
            WeaponMount.OffHand(model, loadout.OffHand, skeleton.LeftArm, skeleton.Spine.TorsoRotation, 0.05f * skeleton.Build.Height);
        }
    }

    private static void CollectStampsAndJoints(
        ModelBuilder model,
        HumanSkeleton skeleton,
        HeadKind headKind,
        HumanoidArchetype archetype,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        float hu = skeleton.Build.HeadUnit;
        float h = skeleton.Build.Height;
        float faceDepth = HumanHead.WearsClosedHelm(headKind, archetype) ? 0.132f : 0.116f;
        Vector3 faceAnchor = skeleton.HeadFrame(model).ToWorld(new Vector3(0f, -0.002f * hu, faceDepth * hu));
        if (UnitArtCatalog.ToFaceStamp(recipe.Expression, faceAnchor) is PixelStamp faceStamp)
        {
            stamps.Add(faceStamp);
        }

        Vector3 emblemAnchor = skeleton.PelvisFrame(model).ToWorld(new Vector3(0f, -0.10f * h, 0.145f * skeleton.Build.Breadth * h));
        if (UnitArtCatalog.ToEmblemStamp(recipe.Emblem, emblemAnchor) is PixelStamp emblemStamp)
        {
            stamps.Add(emblemStamp);
        }

        joints.AddRange(
        [
            skeleton.Spine.Pelvis,
            skeleton.Spine.Waist,
            skeleton.Spine.Chest,
            skeleton.Spine.Head,
            skeleton.RightArm.Root,
            skeleton.RightArm.Joint,
            skeleton.RightArm.End,
            skeleton.LeftArm.Root,
            skeleton.LeftArm.Joint,
            skeleton.LeftArm.End,
            skeleton.RightLeg.Joint,
            skeleton.RightLeg.End,
            skeleton.LeftLeg.Joint,
            skeleton.LeftLeg.End,
        ]);
    }

    private static BodyBuild BuildOf(UnitArtProfile profile, HumanoidArchetype archetype)
    {
        float height = 0.97f + (StableHash.Unit(profile.Seed, 4) * 0.06f);
        if (profile.Plan == BodyPlan.Armoured)
        {
            return new BodyBuild(1f, 0.8f, height * 1.06f, Proportions.Heroic);
        }

        float muscle = archetype switch
        {
            HumanoidArchetype.ForgeSmith => 0.9f,
            HumanoidArchetype.Bulwark => 0.6f,
            HumanoidArchetype.Caster => 0.1f,
            HumanoidArchetype.Vanguard or HumanoidArchetype.Assassin or HumanoidArchetype.Marksman => 0.35f,
            _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Unsupported humanoid archetype."),
        };
        float heft = Math.Clamp(profile.Bulk, 0f, 1f);
        return new BodyBuild(Math.Clamp(muscle + (heft * 0.2f), 0f, 1f), heft * 0.6f, height, Proportions.Heroic);
    }

    private static BodyCovering CoveringFor(HumanoidArchetype archetype) => archetype switch
    {
        HumanoidArchetype.Bulwark => KnightOutfit.Covering,
        HumanoidArchetype.Caster => RobeOutfit.Covering,
        HumanoidArchetype.Assassin => LeatherOutfit.Covering,
        HumanoidArchetype.Marksman => FatiguesOutfit.Covering,
        HumanoidArchetype.ForgeSmith => SmithOutfit.Covering,
        HumanoidArchetype.Vanguard => HalfPlateOutfit.Covering,
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Unsupported humanoid archetype."),
    };

    private static void Dress(ModelBuilder model, HumanSkeleton skeleton, HumanoidArchetype archetype, SurfacePattern? pattern)
    {
        switch (archetype)
        {
            case HumanoidArchetype.Bulwark: KnightOutfit.Dress(model, skeleton, pattern); break;
            case HumanoidArchetype.Caster: RobeOutfit.Dress(model, skeleton, pattern); break;
            case HumanoidArchetype.Assassin: LeatherOutfit.Dress(model, skeleton, pattern); break;
            case HumanoidArchetype.Marksman: FatiguesOutfit.Dress(model, skeleton, pattern); break;
            case HumanoidArchetype.ForgeSmith: SmithOutfit.Dress(model, skeleton, pattern); break;
            case HumanoidArchetype.Vanguard: HalfPlateOutfit.Dress(model, skeleton, pattern); break;
            default: throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Unsupported humanoid archetype.");
        }
    }
}
