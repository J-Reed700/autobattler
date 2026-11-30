using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// Builds a humanoid unit: <see cref="Rig"/> poses an anatomical skeleton in the stance its weapons call for and
/// closes its fists on them; <see cref="Build"/> sculpts the body, dresses it for its archetype and hands it its
/// gear. The engine's <see cref="HumanSculptor"/> does the body; this decides what it wears and holds.
/// </summary>
public static class HumanFigure
{
    public static HumanRig Rig(UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        UnitLoadout loadout = profile.Loadout;
        Stance stance = Stance.For(loadout.MainHand, loadout.OffHand);
        HumanSkeleton skeleton = HumanSkeleton.Solve(BuildOf(profile, ArchetypeClassifier.Classify(loadout)), stance.Pose);
        HandGrip main = skeleton.Grip(skeleton.RightArm, stance.WeaponDirection);
        if (stance.TwoHanded)
        {
            skeleton = skeleton.WithLeftFistAt(main.Along(stance.OffHandOnHaft), stance.Pose.LeftElbow);
        }

        Vector3 offHaft = stance.TwoHanded ? main.Axis : stance.OffHandBlade ?? Vector3.UnitY;
        return new HumanRig(skeleton, stance, main, skeleton.Grip(skeleton.LeftArm, offHaft));
    }

    public static void Build(ModelBuilder model, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(model);
        HumanRig rig = Rig(profile);
        HumanSkeleton skeleton = rig.Skeleton;
        UnitLoadout loadout = profile.Loadout;
        HumanoidArchetype archetype = ArchetypeClassifier.Classify(loadout);
        bool armoured = profile.Plan == BodyPlan.Armoured;
        HumanSculptor.Sculpt(model, skeleton, armoured ? PowerArmourOutfit.Covering : CoveringFor(archetype));
        if (armoured)
        {
            PowerArmourOutfit.Dress(model, skeleton);
        }
        else
        {
            Dress(model, skeleton, archetype);
        }

        HumanoidArchetype helmed = armoured ? HumanoidArchetype.Bulwark : archetype;
        HumanHead.Build(model, skeleton, loadout.Head, (helmed, HumanLook.For(profile)));

        float h = skeleton.Build.Height;
        Vector3 upperBack = skeleton.TorsoFrame(model).ToWorld(new Vector3(0f, 0.12f, -0.12f * skeleton.Build.Girth) * h);
        BackKind back = armoured && loadout.Back == BackKind.None ? BackKind.Reactor : loadout.Back;
        BackGear.Build(model, back, upperBack, skeleton.Build.ShoulderHalfWidth);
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
            _ => 0.35f,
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
        _ => HalfPlateOutfit.Covering,
    };

    private static void Dress(ModelBuilder model, HumanSkeleton skeleton, HumanoidArchetype archetype)
    {
        switch (archetype)
        {
            case HumanoidArchetype.Bulwark: KnightOutfit.Dress(model, skeleton); break;
            case HumanoidArchetype.Caster: RobeOutfit.Dress(model, skeleton); break;
            case HumanoidArchetype.Assassin: LeatherOutfit.Dress(model, skeleton); break;
            case HumanoidArchetype.Marksman: FatiguesOutfit.Dress(model, skeleton); break;
            case HumanoidArchetype.ForgeSmith: SmithOutfit.Dress(model, skeleton); break;
            default: HalfPlateOutfit.Dress(model, skeleton); break;
        }
    }
}
