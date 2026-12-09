using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>Verifies Act 1–5 progression queries, victory tiers, transition kinds, and per-act star-chart layout specifications.</summary>
public sealed class RunActsTests
{
    [Fact]
    public void ActConstantsDefineStandardMythicAndVoidDimensionActs()
    {
        Assert.Equal(1, RunActs.First);
        Assert.Equal(3, RunActs.StandardFinal);
        Assert.Equal(4, RunActs.MythicFinal);
        Assert.Equal(5, RunActs.Total);
        Assert.Equal("a run is played in Acts 1 to 5", RunActs.PlayedRange);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void IsActAcceptsOnlyActsOneThroughFive(int actNumber, bool expected) =>
        Assert.Equal(expected, RunActs.IsAct(actNumber));

    [Theory]
    [InlineData(1, true, false)]
    [InlineData(2, true, false)]
    [InlineData(3, true, true)]
    [InlineData(4, true, true)]
    [InlineData(5, false, true)]
    public void ActQueriesTellWhichActsLeadOnAndWhichCanBeWon(int actNumber, bool hasNext, bool canWin)
    {
        Assert.Equal(hasNext, RunActs.HasNext(actNumber));
        Assert.Equal(canWin, RunActs.CanWinIn(actNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void CanWinInRefusesANumberThatIsNoAct(int actNumber) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RunActs.CanWinIn(actNumber));

    [Fact]
    public void WinnableRangeNamesEveryActARunCanBeWonIn() =>
        Assert.Equal("a run is won only in Acts 3, 4, 5", RunActs.WinnableRange);

    [Theory]
    [InlineData(3, RunVictoryTier.Standard)]
    [InlineData(4, RunVictoryTier.Mythic)]
    [InlineData(5, RunVictoryTier.VoidAscendant)]
    public void VictoryTierOfMapsEachWinningAct(int actNumber, RunVictoryTier expected)
    {
        Assert.Equal(expected, RunActs.VictoryTierOf(won: true, actNumber));
        Assert.Equal(RunVictoryTier.None, RunActs.VictoryTierOf(won: false, actNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(6)]
    public void VictoryTierOfThrowsForAWinInAnActThatCannotBeWon(int actNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunActs.VictoryTierOf(won: true, actNumber));
        Assert.Equal(RunVictoryTier.None, RunActs.VictoryTierOf(won: false, actNumber));
    }

    [Theory]
    [InlineData(1, ActTransitionKind.Standard)]
    [InlineData(2, ActTransitionKind.Standard)]
    [InlineData(3, ActTransitionKind.BreachThreshold)]
    [InlineData(4, ActTransitionKind.VoidPortal)]
    public void TransitionKindAfterMapsEveryTransitionAct(int completedAct, ActTransitionKind expected) =>
        Assert.Equal(expected, RunActs.TransitionKindAfter(completedAct));

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(6)]
    public void TransitionKindAfterThrowsWhenNoNextActExists(int actNumber) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RunActs.TransitionKindAfter(actNumber));

    [Theory]
    [InlineData(1, 0, 12, 11)]
    [InlineData(2, 12, 12, 11)]
    [InlineData(3, 24, 12, 11)]
    [InlineData(4, 36, 3, 2)]
    [InlineData(5, 39, 6, 5)]
    public void ActMapLayoutReturnsExactFloorSpecsAndCumulativePriorFloors(
        int actNumber,
        int expectedFloorsBefore,
        int expectedTotalFloors,
        int expectedBossFloor)
    {
        ActMapSpec spec = ActMapLayout.ForAct(actNumber);

        Assert.Equal(expectedTotalFloors, spec.TotalFloors);
        Assert.Equal(ActMapLayout.LanesPerFloor, spec.LanesPerFloor);
        Assert.Equal(expectedBossFloor, spec.BossFloor);
        Assert.Equal(expectedFloorsBefore, ActMapLayout.FloorsBeforeAct(actNumber));
    }

    [Fact]
    public void RequiredEncounterTiersOmitSkirmishOnlyInActFour()
    {
        for (int act = RunActs.First; act <= RunActs.StandardFinal; act++)
        {
            Assert.Equal<EncounterTier>(
                [EncounterTier.Skirmish, EncounterTier.Elite, EncounterTier.Boss],
                ActMapLayout.ForAct(act).RequiredEncounterTiers);
        }

        Assert.Equal<EncounterTier>(
            [EncounterTier.Elite, EncounterTier.Boss],
            ActMapLayout.ForAct(RunActs.MythicFinal).RequiredEncounterTiers);

        Assert.Equal<EncounterTier>(
            [EncounterTier.Skirmish, EncounterTier.Elite, EncounterTier.Boss],
            ActMapLayout.ForAct(RunActs.Total).RequiredEncounterTiers);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void ActMapLayoutThrowsForOutOfRangeActs(int actNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapLayout.ForAct(actNumber));
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapLayout.FloorsBeforeAct(actNumber));
    }
}
