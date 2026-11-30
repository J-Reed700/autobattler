using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class ClashPulseTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AClashPulseNeedsALengthAboveZero(int pulseDurationTicks)
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.BeginClashPulse(pulseDurationTicks));
        Assert.Equal(0, battle.PulseNumber);
        Assert.Equal(BattlePhase.Command, battle.Phase);
    }

    [Fact]
    public void APulsesTicksCountDownToZeroAndNoFurther()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        battle.BeginClashPulse(1);

        battle.AdvanceTickCounters();
        battle.AdvanceTickCounters();

        Assert.Equal(0, battle.PulseTicksRemaining);
    }
}
