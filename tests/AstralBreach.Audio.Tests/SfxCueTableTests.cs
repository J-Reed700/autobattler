using AstralBreach.Audio.Cues;

namespace AstralBreach.Audio.Tests;

public sealed class SfxCueTableTests
{
    [Fact]
    public void EveryCueHasExactlyOneRowInDeclarationOrder()
    {
        Assert.Equal(Enum.GetValues<SfxCueId>(), SfxCueTable.All.Select(cue => cue.Id));
    }

    [Fact]
    public void GetReturnsTheRowForTheId()
    {
        foreach (SfxCue cue in SfxCueTable.All)
        {
            Assert.Same(cue, SfxCueTable.Get(cue.Id));
        }
    }

    [Fact]
    public void GetThrowsForAnIdWithoutARow()
    {
        Assert.Throws<KeyNotFoundException>(() => SfxCueTable.Get((SfxCueId)999));
    }

    // The golden pins every cue's bytes, volume and cooldown; pitch jitter is applied at play time, so it is pinned
    // here, one value per cue.
    [Theory]
    [InlineData(SfxCueId.UiClick, 0.03f)]
    [InlineData(SfxCueId.CardSelect, 0.04f)]
    [InlineData(SfxCueId.Deploy, 0.04f)]
    [InlineData(SfxCueId.Promote, 0.0f)]
    [InlineData(SfxCueId.Attack, 0.08f)]
    [InlineData(SfxCueId.AbilityCast, 0.05f)]
    [InlineData(SfxCueId.Shield, 0.04f)]
    [InlineData(SfxCueId.Damage, 0.08f)]
    [InlineData(SfxCueId.Purchase, 0.03f)]
    [InlineData(SfxCueId.Victory, 0.0f)]
    [InlineData(SfxCueId.Defeat, 0.0f)]
    [InlineData(SfxCueId.CriticalHit, 0.07f)]
    [InlineData(SfxCueId.ShieldBreak, 0.06f)]
    [InlineData(SfxCueId.UnitDeath, 0.06f)]
    [InlineData(SfxCueId.HeroDeploy, 0.0f)]
    [InlineData(SfxCueId.WaveHorn, 0.0f)]
    [InlineData(SfxCueId.ActClear, 0.0f)]
    [InlineData(SfxCueId.StatusProc, 0.08f)]
    [InlineData(SfxCueId.KnockbackCollision, 0.08f)]
    [InlineData(SfxCueId.PolarityShift, 0.05f)]
    public void PitchJitterIsUnchanged(SfxCueId id, float expected)
    {
        Assert.Equal(expected, SfxCueTable.Get(id).PitchJitter);
    }

    [Theory]
    [InlineData(-1, 0.0f)]
    [InlineData(0, -0.01f)]
    [InlineData(0, 1.0f)]
    [InlineData(0, float.NaN)]
    public void ACueRejectsANegativeCooldownOrAJitterOutsideZeroToOne(int cooldownMs, float pitchJitter)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new SfxCue(SfxCueId.UiClick, "ui_click", SfxCueTable.Get(SfxCueId.UiClick).CreateRecipe, -12.0f, cooldownMs, pitchJitter));
    }
}
