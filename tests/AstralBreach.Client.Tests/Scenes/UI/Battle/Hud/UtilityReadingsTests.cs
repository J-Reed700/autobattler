using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class UtilityReadingsTests
{
    [Fact]
    public void SoundShowsOffInEnemyColorWhenMutedAndOnOtherwise()
    {
        Assert.Equal(new SoundReading("SFX OFF", BattleTone.EnemyAccent), UtilityReadings.Sound(muted: true));
        Assert.Equal(new SoundReading("SFX ON", BattleTone.TextSecondary), UtilityReadings.Sound(muted: false));
    }

    [Fact]
    public void PauseIsDisabledOutsideClashPulseAndHidesSingleTickStep()
    {
        Assert.Equal(
            new PauseReading(Disabled: true, StepVisible: false, "||", BattleTone.TextDim),
            UtilityReadings.Pause(BattlePhase.Command, paused: false));
        Assert.Equal(
            new PauseReading(Disabled: true, StepVisible: false, "||", BattleTone.TextDim),
            UtilityReadings.Pause(BattlePhase.Ended, paused: true));
    }

    [Fact]
    public void PauseIsActiveDuringClashAndRevealsStepOnlyWhileFrozen()
    {
        Assert.Equal(
            new PauseReading(Disabled: false, StepVisible: false, "||", BattleTone.TextSecondary),
            UtilityReadings.Pause(BattlePhase.ClashPulse, paused: false));
        Assert.Equal(
            new PauseReading(Disabled: false, StepVisible: true, "|>", BattleTone.ShieldCyan),
            UtilityReadings.Pause(BattlePhase.ClashPulse, paused: true));
    }

    [Fact]
    public void PauseThrowsOnUnhandledBattlePhase()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UtilityReadings.Pause((BattlePhase)99, paused: false));
    }
}
