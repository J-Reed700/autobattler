using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Sdf;

namespace PixelForge.Tests;

/// <summary>Covers skeleton solving, body coverings, sculpted bodies and broadside weapon orientation.</summary>
public sealed class AnatomyTests
{
    [Fact]
    public void BodyBuildRejectsOutOfRangeProportions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BodyBuild(1.2f, 0f, 1f, Proportions.Realistic));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BodyBuild(0f, -0.1f, 1f, Proportions.Realistic));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BodyBuild(0f, 0f, 0f, Proportions.Realistic));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Proportions(0f, 1f, 1f, 1f));
    }

    [Fact]
    public void StandingSkeletonKeepsBoneLengthsAndPlantsFeet()
    {
        var build = new BodyBuild(0.5f, 0.2f, 1f, Proportions.Realistic);
        HumanSkeleton skeleton = HumanSkeleton.Solve(build, HumanPose.Standing);
        foreach (Limb arm in new[] { skeleton.RightArm, skeleton.LeftArm })
        {
            Assert.Equal(0.31f, Vector3.Distance(arm.Root, arm.Joint), 3);
            Assert.Equal(0.27f, Vector3.Distance(arm.Joint, arm.End), 3);
        }

        Assert.True(skeleton.RightArm.Root.X > 0f && skeleton.LeftArm.Root.X < 0f);
        Assert.True(skeleton.Spine.Head.Y > skeleton.Spine.Chest.Y && skeleton.Spine.Chest.Y > skeleton.Spine.Pelvis.Y);
        Assert.InRange(skeleton.RightLeg.End.Y, 0.05f, 0.09f);
    }

    [Fact]
    public void CrouchLowersTheHipsAndBendsTheKneesForward()
    {
        var build = new BodyBuild(0.5f, 0.2f, 1f, Proportions.Realistic);
        HumanSkeleton upright = HumanSkeleton.Solve(build, HumanPose.Standing);
        HumanSkeleton crouched = HumanSkeleton.Solve(build, HumanPose.Standing with { Crouch = 0.6f });
        Assert.True(crouched.Spine.Pelvis.Y < upright.Spine.Pelvis.Y);
        Assert.True(crouched.RightLeg.Joint.Z > upright.RightLeg.Joint.Z);
    }

    [Fact]
    public void ALargerHeadGrowsUpwardFromTheSameChin()
    {
        HumanSkeleton realistic = HumanSkeleton.Solve(new BodyBuild(0.5f, 0.2f, 1f, Proportions.Realistic), HumanPose.Standing);
        HumanSkeleton heroic = HumanSkeleton.Solve(new BodyBuild(0.5f, 0.2f, 1f, Proportions.Heroic), HumanPose.Standing);
        float rise = heroic.Spine.Head.Y - realistic.Spine.Head.Y;
        Assert.Equal(0.13f * (Proportions.Heroic.Head - 1f), rise, 4);
        Assert.True(heroic.RightArm.Root.X > realistic.RightArm.Root.X);
    }

    [Fact]
    public void FistLandsOnTheTargetPastTheWrist()
    {
        var build = new BodyBuild(0.5f, 0.2f, 1f, Proportions.Heroic);
        HumanSkeleton skeleton = HumanSkeleton.Solve(build, HumanPose.Standing with { RightHand = new Vector3(0.3f, 1.2f, 0.3f) });
        Vector3 fist = skeleton.RightArm.Beyond(HandGrip.FistOffset * build.HandUnit);
        Assert.True(Vector3.Distance(fist, new Vector3(0.3f, 1.2f, 0.3f)) < 0.01f);
    }

    [Fact]
    public void GripHoldsTheHaftSquareToTheForearm()
    {
        var forward = new Limb(new Vector3(0f, 1.4f, -0.3f), new Vector3(0f, 1.2f, -0.27f), new Vector3(0f, 1.2f, 0f));
        HandGrip upright = HandGrip.Solve(forward, Vector3.UnitY, 1f);
        Assert.Equal(1f, Vector3.Dot(upright.Axis, Vector3.UnitY), 3);
        Assert.Equal(0f, upright.DeviationDegrees, 2);

        HandGrip alongTheArm = HandGrip.Solve(forward, Vector3.UnitZ, 1f);
        Assert.InRange(MathF.Abs(Vector3.Dot(alongTheArm.Axis, forward.LowerDirection)), 0f, MathF.Sin(HandGrip.MaxWristTiltDegrees * MathF.PI / 180f) + 1e-4f);
        Assert.True(alongTheArm.DeviationDegrees > 55f);

        HandGrip tilted = HandGrip.Solve(forward, Vector3.Normalize(new Vector3(0f, 1f, 1f)), 1f);
        Assert.Equal(45f - HandGrip.MaxWristTiltDegrees, tilted.DeviationDegrees, 1);
    }

    [Fact]
    public void LeftFistCanJoinTheRightOnAHaft()
    {
        var build = new BodyBuild(0.5f, 0.2f, 1f, Proportions.Heroic);
        HumanSkeleton skeleton = HumanSkeleton.Solve(build, HumanPose.Standing);
        var haft = new Vector3(0.05f, 1.15f, 0.35f);
        HumanSkeleton joined = skeleton.WithLeftFistAt(haft, new Vector3(-0.6f, -0.6f, 0f));
        Assert.True(Vector3.Distance(joined.LeftArm.Beyond(HandGrip.FistOffset * build.HandUnit), haft) < 0.01f);
        Assert.Equal(skeleton.RightArm, joined.RightArm);
    }

    [Fact]
    public void ToesFollowTheKnee()
    {
        HumanSkeleton skeleton = HumanSkeleton.Solve(
            new BodyBuild(0.5f, 0.2f, 1f, Proportions.Heroic),
            HumanPose.Standing with { Crouch = 0.2f, RightKnee = new Vector3(1f, 0f, 1f) });
        Vector3 toes = HumanSkeleton.ToesOf(skeleton.RightLeg);
        Assert.Equal(0f, toes.Y, 4);
        Assert.True(toes.X > 0.5f && toes.Z > 0.5f);
    }

    [Fact]
    public void CoveringOverridesOnlyTheNamedRegions()
    {
        BodyCovering covering = BodyCovering.Uniform(MaterialSlot.Cloth).With(MaterialSlot.Skin, BodyRegion.Hand, BodyRegion.Neck);
        Assert.Equal(MaterialSlot.Skin, covering[BodyRegion.Hand]);
        Assert.Equal(MaterialSlot.Skin, covering[BodyRegion.Neck]);
        Assert.Equal(MaterialSlot.Cloth, covering[BodyRegion.Chest]);
        Assert.Equal(MaterialSlot.Skin, BodyCovering.Bare[BodyRegion.Foot]);
    }

    [Fact]
    public void SculptedBodyIsSolidAtTheChestAndEmptyBesideIt()
    {
        HumanSkeleton skeleton = HumanSkeleton.Solve(new BodyBuild(0.5f, 0.2f, 1f, Proportions.Realistic), HumanPose.Standing);
        var model = new ModelBuilder();
        HumanSculptor.Sculpt(model, skeleton, BodyCovering.Bare);
        SdfModel body = model.Build();
        Assert.True(body.Distance(skeleton.Spine.Chest) < 0f);
        Assert.True(body.Distance(skeleton.Spine.Chest + new Vector3(0.6f, 0f, 0f)) > 0f);
    }

    [Fact]
    public void QuadrupedLegsReachTheGround()
    {
        QuadrupedSkeleton skeleton = QuadrupedSkeleton.Solve(1f, QuadrupedPose.Standing with { Crouch = 0.3f });
        Assert.InRange(skeleton.Legs.FrontRight.End.Y, 0.03f, 0.1f);
        Assert.InRange(skeleton.Legs.HindLeft.Paw.Y, 0.02f, 0.06f);
        Assert.True(skeleton.Head.Y > skeleton.Withers.Y);
    }

    [Fact]
    public void BroadsideRunsAlongTheBladeAndShowsItsFlatToTheViewer()
    {
        Vector3 along = Vector3.Normalize(new Vector3(1f, 1f, 0f));
        Quaternion rotation = Rotations.Broadside(along, Vector3.UnitZ);
        Vector3 length = Vector3.Transform(Vector3.UnitY, rotation);
        Vector3 flat = Vector3.Transform(Vector3.UnitZ, rotation);
        Assert.Equal(1f, Vector3.Dot(length, along), 4);
        Assert.Equal(1f, Vector3.Dot(flat, Vector3.UnitZ), 4);
    }

    [Fact]
    public void NonHumanoidSkeletonsSolveValidPosesAndSockets()
    {
        MechSkeleton mech = MechSkeleton.Solve(1.1f, MechPose.Striding);
        Assert.True(mech.Head.Y > mech.Chest.Y && mech.Chest.Y > mech.Pelvis.Y);
        Assert.True(mech.RightLeg.End.Z > mech.LeftLeg.End.Z);

        ArachnidSkeleton bug = ArachnidSkeleton.Solve(1.2f, ArachnidPose.Rearing);
        Assert.Equal(6, bug.Legs.Length);
        Assert.True(bug.Head.Z > bug.Abdomen.Z);

        FlyerSkeleton flyer = FlyerSkeleton.Solve(FlyerPose.BankedDive);
        Assert.True(flyer.Core.Y > 0.5f);
        Assert.NotEqual(flyer.LeftWingRoot, flyer.RightWingRoot);

        SerpentSkeleton serpent = SerpentSkeleton.Solve(1f, SerpentPose.StrikeArch);
        Assert.True(serpent.Stations.Length >= 10);
        Assert.True(serpent.HeadPosition.Y > serpent.Stations[0].Position.Y);
    }
}
