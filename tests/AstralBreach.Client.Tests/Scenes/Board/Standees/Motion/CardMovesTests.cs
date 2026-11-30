using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

/// <summary>The moves a standee's card plays: a melee strike, a ranged kick, a cast's swell and a hit's tilt.</summary>
public sealed class CardMovesTests
{
    [Fact]
    public void AMoveNotPlayingDoesNothing()
    {
        Assert.Equal(CardMove.None, new MeleeStrike().Advance(0.1f));
        Assert.Equal(CardMove.None, new RangedKick().Advance(0.1f));
        Assert.Equal(CardMove.None, new CastSwell().Advance(0.1f));
        Assert.Equal(CardMove.None, new HitTilt().Advance(0.1f));
    }

    [Fact]
    public void AStrikeWindsUpBackFromItsTarget()
    {
        var strike = new MeleeStrike();
        strike.Start(Vector3.Right, critical: false);

        CardMove windUp = strike.Advance(0.04f);

        Assert.True(windUp.Offset.X < 0.0f);
        Assert.True(windUp.Hop < 0.0f);
    }

    [Theory]
    [InlineData(false, 0.50f, 0.06f)]
    [InlineData(true, 0.64f, 0.09f)]
    public void AStrikeSnapsToItsReachWithAHopAndACriticalOneFurtherAndHigher(bool critical, float reach, float hop)
    {
        var strike = new MeleeStrike();
        strike.Start(Vector3.Right, critical);

        CardMove snap = strike.Advance(0.1299f);

        Assert.Equal(reach, snap.Offset.X, 3);
        Assert.Equal(hop, snap.Hop, 3);
    }

    [Fact]
    public void AStrikeEndsOnceItHasPlayedOut()
    {
        var strike = new MeleeStrike();
        strike.Start(Vector3.Right, critical: false);

        Assert.NotEqual(CardMove.None, strike.Advance(0.25f));
        Assert.Equal(CardMove.None, strike.Advance(0.01f));
        Assert.Equal(CardMove.None, strike.Advance(0.01f));
    }

    [Fact]
    public void AStoppedStrikeDoesNothing()
    {
        var strike = new MeleeStrike();
        strike.Start(Vector3.Right, critical: false);

        strike.Stop();

        Assert.Equal(CardMove.None, strike.Advance(0.04f));
    }

    [Fact]
    public void AKickSnapsBackFromTheTarget()
    {
        var kick = new RangedKick();
        kick.Start(Vector3.Right);

        CardMove snap = kick.Advance(0.0324f);

        Assert.Equal(-0.18f, snap.Offset.X, 3);
        Assert.Equal(-10.0f, snap.PitchDegrees, 2);
    }

    [Fact]
    public void AKickEndsOnceItHasPlayedOut()
    {
        var kick = new RangedKick();
        kick.Start(Vector3.Right);

        Assert.NotEqual(CardMove.None, kick.Advance(0.17f));
        Assert.Equal(CardMove.None, kick.Advance(0.01f));
    }

    [Fact]
    public void ACastHopsTheCardAndSwellsIt()
    {
        var cast = new CastSwell();
        cast.Start();

        CardMove peak = cast.Advance(0.0992f);

        Assert.Equal(0.24f, peak.Hop, 3);
        Assert.True(peak.Scale.X > 1.1f);
        Assert.Equal(CardMove.None, cast.Advance(0.17f));
    }

    [Theory]
    [InlineData(false, 0.03f, 14.0f)]
    [InlineData(true, 0.039f, 20.0f)]
    public void AHitRollsTheCardAwayFromTheBlowAndACriticalOneFurther(bool critical, float jolt, float tilt)
    {
        var hit = new HitTilt();
        hit.Start(Vector3.Right, critical);

        CardMove rolled = hit.Advance(jolt);

        Assert.Equal(-tilt, rolled.RollDegrees, 2);
        Assert.Equal(-0.35f * tilt, rolled.PitchDegrees, 2);
    }

    [Fact]
    public void ACriticalHitTiltsForLonger()
    {
        var hit = new HitTilt();
        var critical = new HitTilt();
        hit.Start(Vector3.Right, critical: false);
        critical.Start(Vector3.Right, critical: true);

        Assert.Equal(CardMove.None, hit.Advance(0.22f));
        Assert.NotEqual(CardMove.None, critical.Advance(0.22f));
    }
}
