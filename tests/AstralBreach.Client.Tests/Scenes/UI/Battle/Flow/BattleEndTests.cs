using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Flow;

public sealed class BattleEndTests
{
    [Theory]
    [InlineData(BattleOutcome.Victory, RunPhase.BattleReward, true, SfxCueId.Victory, false)]
    [InlineData(BattleOutcome.Victory, RunPhase.Victory, true, SfxCueId.ActClear, true)]
    [InlineData(BattleOutcome.Victory, RunPhase.ActTransition, true, null, true)]
    [InlineData(BattleOutcome.Defeat, RunPhase.Defeat, false, SfxCueId.Defeat, true)]
    public void ABattlesEndPlaysByWhereTheRunWent(BattleOutcome outcome, RunPhase phase, bool isVictory, SfxCueId? sound, bool endsRun)
    {
        Assert.Equal(new BattleEnd(isVictory, sound, endsRun), BattleEnd.For(outcome, phase));
    }

    [Fact]
    public void UnknownVictoryPhaseThrows() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleEnd.For(BattleOutcome.Victory, (RunPhase)999));
}
