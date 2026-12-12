using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class StandeeMotionTests
{
    private const float Frame = 1.0f / 60.0f;
    private const float CardRest = 0.78f;

    private static readonly Vector3 Hex = new(2.0f, 0.0f, 3.0f);

    [Fact]
    public void TrackingAUnitTakesItsPhase()
    {
        var motion = new StandeeMotion();

        motion.Track(new UnitId(2), Hex);

        Assert.Equal(new StandeeBeat(0.0f, 2.74f), motion.Beat);
    }

    [Fact]
    public void AStandeeAtRestStandsOnItsHexWithItsCardTiltedBackAndBobbing()
    {
        StandeeMotion motion = Settled();

        StandeePose pose = motion.Advance(Frame, CardRest);

        float breath = motion.Beat.Wave(2.2f);
        Assert.Equal(Hex, pose.Position);
        Assert.Equal(Vector3.One, pose.Scale);
        Assert.Equal(new Vector3(StandeeMotion.CardTiltDegrees, 0.0f, 0.0f), pose.CardRotationDegrees);
        Assert.Equal(new Vector3(1.0f - (0.012f * breath), 1.0f + (0.018f * breath), 1.0f), pose.CardScale);
        Assert.Equal(CardRest + (0.016f * motion.Beat.Wave(2.5f)), pose.CardPosition.Y);
    }

    [Fact]
    public void AHeldStandeeLiftsAndSwells()
    {
        StandeeMotion motion = Settled();
        motion.Hold(held: true, preview: null);

        StandeePose pose = motion.Advance(Frame, CardRest);

        float lift = 0.38f * 14.0f * Frame;
        Assert.Equal(lift, pose.Position.Y, 4);
        Assert.Equal(1.0f + (0.18f * lift), pose.Scale.X, 4);
    }

    [Fact]
    public void AHitKnocksTheStandeeAwayFromItsSourceAndRollsTheCard()
    {
        StandeeMotion motion = Settled();
        motion.TakeHit(Hex - new Vector3(1.0f, 0.0f, 0.0f), strength: 0.22f, critical: false);

        StandeePose pose = motion.Advance(Frame, CardRest);

        Assert.Equal(Hex.X + (0.22f * (1.0f - (16.0f * Frame))), pose.Position.X, 4);
        Assert.True(pose.CardRotationDegrees.Z < 0.0f);
    }

    [Fact]
    public void AStandeeFacesNoWayUntilItIsFaced() =>
        Assert.Throws<InvalidOperationException>(() => new StandeeMotion().Facing);

    [Fact]
    public void AFacedStandeeFacesThatWay()
    {
        StandeeMotion motion = Settled();

        motion.Face(StandeeFacing.Left);

        Assert.Equal(StandeeFacing.Left, motion.Facing);
    }

    [Fact]
    public void AStandeeTurnsToFaceAPointToEitherSideOfWhereItStands()
    {
        StandeeMotion motion = Settled();

        motion.TurnToward(Hex + new Vector3(-0.8f, 0.0f, 1.4f));
        StandeeFacing turnedLeft = motion.Facing;
        motion.TurnToward(Hex + new Vector3(0.8f, 0.0f, -1.4f));

        Assert.Equal((StandeeFacing.Left, StandeeFacing.Right), (turnedLeft, motion.Facing));
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, -1)]
    public void AStrikeWithNoLevelDistanceToGoWindsUpBackFromTheWayTheStandeeFaces(bool facesRight, int windUpSide)
    {
        StandeeMotion motion = Settled();
        motion.Face(facesRight ? StandeeFacing.Right : StandeeFacing.Left);
        motion.Strike(Hex, critical: false);

        StandeePose pose = motion.Advance(0.04f, CardRest);

        Assert.Equal(windUpSide, Math.Sign(pose.Position.X - Hex.X));
    }

    [Fact]
    public void ADropStartsHighAboveWhereTheStandeeStands()
    {
        StandeeMotion motion = Settled();
        motion.TakeHit(Hex - new Vector3(1.0f, 0.0f, 0.0f), strength: 0.22f, critical: false);

        Assert.Equal(Hex + new Vector3(0.22f, SpawnDrop.Height, 0.0f), motion.DropStart);
    }

    [Fact]
    public void ABlinkLandsOnTheNewHexWithABurstAndCutsAStrikeShort()
    {
        StandeeMotion motion = Settled();
        var blinkedTo = new Vector3(-4.0f, 0.0f, 1.0f);
        motion.Strike(Hex + new Vector3(5.0f, 0.0f, 0.0f), critical: true);

        motion.BlinkTo(blinkedTo);
        StandeePose pose = motion.Advance(Frame, CardRest);

        float breath = motion.Beat.Wave(2.2f);
        Assert.Equal(blinkedTo, pose.Position);
        Assert.Equal(new Vector3(StandeeMotion.CardTiltDegrees, 0.0f, 0.0f), pose.CardRotationDegrees);
        Assert.Equal((1.0f + (0.28f * (0.65f - (2.4f * Frame)))) * (1.0f - (0.012f * breath)), pose.CardScale.X, 5);
    }

    private static StandeeMotion Settled()
    {
        var motion = new StandeeMotion();
        motion.Track(new UnitId(1), Hex);
        motion.Settle();
        motion.Face(StandeeFacing.Right);
        return motion;
    }
}
