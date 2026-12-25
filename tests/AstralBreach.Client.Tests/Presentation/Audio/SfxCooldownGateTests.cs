using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class SfxCooldownGateTests
{
    private long _nowMs = 1_000;
    private int _clockReads;
    private int _plays;

    [Fact]
    public void TheFirstPlayOfACueRuns()
    {
        SfxCooldownGate gate = NewGate();

        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        Assert.Equal(1, _plays);
    }

    [Fact]
    public void APlayInsideTheCooldownIsDropped()
    {
        SfxCooldownGate gate = NewGate();
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        _nowMs += 44;
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        Assert.Equal(1, _plays);
    }

    [Fact]
    public void APlayExactlyOneCooldownLaterRuns()
    {
        SfxCooldownGate gate = NewGate();
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        _nowMs += 45;
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        Assert.Equal(2, _plays);
    }

    [Fact]
    public void ADroppedPlayDoesNotRestartTheWindow()
    {
        SfxCooldownGate gate = NewGate();
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);
        _nowMs += 30;
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        _nowMs += 15;
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        Assert.Equal(2, _plays);
    }

    [Fact]
    public void ZeroCooldownNeverThrottles()
    {
        SfxCooldownGate gate = NewGate();

        Admit(gate, SfxCueId.Attack, cooldownMs: 0);
        Admit(gate, SfxCueId.Attack, cooldownMs: 0);

        Assert.Equal(2, _plays);
    }

    [Fact]
    public void EachCueHasItsOwnWindow()
    {
        SfxCooldownGate gate = NewGate();

        Admit(gate, SfxCueId.Attack, cooldownMs: 45);
        Admit(gate, SfxCueId.Damage, cooldownMs: 45);

        Assert.Equal(2, _plays);
    }

    [Fact]
    public void TheClockIsReadOncePerPlay()
    {
        SfxCooldownGate gate = NewGate();

        Admit(gate, SfxCueId.Attack, cooldownMs: 45);
        Admit(gate, SfxCueId.Attack, cooldownMs: 45);

        Assert.Equal(2, _clockReads);
    }

    [Fact]
    public void ANegativeCooldownIsRefused()
    {
        SfxCooldownGate gate = NewGate();

        Assert.Throws<ArgumentOutOfRangeException>(() => gate.TryAdmit(SfxCueId.Attack, cooldownMs: -1));
    }

    private SfxCooldownGate NewGate() => new(() =>
    {
        _clockReads++;
        return _nowMs;
    });

    private void Admit(SfxCooldownGate gate, SfxCueId id, int cooldownMs)
    {
        if (gate.TryAdmit(id, cooldownMs))
        {
            _plays++;
        }
    }
}
