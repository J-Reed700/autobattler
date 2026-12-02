using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class VoiceRotationTests
{
    [Fact]
    public void IdleVoicesAreUsedInTurn()
    {
        var rotation = new VoiceRotation(3);

        int[] picks = [Acquire(rotation, _ => false), Acquire(rotation, _ => false), Acquire(rotation, _ => false), Acquire(rotation, _ => false)];

        Assert.Equal([0, 1, 2, 0], picks);
    }

    [Fact]
    public void BusyVoicesAreSkipped()
    {
        var rotation = new VoiceRotation(4);

        int pick = Acquire(rotation, index => index is 0 or 1);

        Assert.Equal(2, pick);
        Assert.Equal(3, rotation.Select(_ => false));
    }

    [Fact]
    public void WhenEveryVoiceIsBusyTheOneAtTheRotationPointIsStolen()
    {
        var rotation = new VoiceRotation(3);
        Acquire(rotation, _ => false);

        int stolen = Acquire(rotation, _ => true);

        Assert.Equal(1, stolen);
        Assert.Equal(2, rotation.Select(_ => true));
    }

    [Fact]
    public void TheSearchWrapsPastTheLastVoice()
    {
        var rotation = new VoiceRotation(3);
        rotation.Claim(1);

        int pick = Acquire(rotation, index => index == 2);

        Assert.Equal(0, pick);
    }

    [Fact]
    public void SelectingDoesNotMoveTheRotationPoint()
    {
        var rotation = new VoiceRotation(3);

        rotation.Select(_ => false);

        Assert.Equal(0, rotation.Select(_ => false));
    }

    [Fact]
    public void ClaimingAVoiceOutsideThePoolThrows()
    {
        var rotation = new VoiceRotation(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => rotation.Claim(3));
    }

    private static int Acquire(VoiceRotation rotation, Func<int, bool> isBusy)
    {
        int index = rotation.Select(isBusy);
        rotation.Claim(index);
        return index;
    }
}
