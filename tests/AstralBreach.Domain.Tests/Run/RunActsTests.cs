using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>Verifies Act 1–4 progression queries and per-act star-chart layout specifications.</summary>
public sealed class RunActsTests
{
    [Fact]
    public void ActConstantsDefineThreeStandardActsAndMythicBreachFourthAct()
    {
        Assert.Equal(1, RunActs.First);
        Assert.Equal(3, RunActs.StandardFinal);
        Assert.Equal(4, RunActs.Total);
        Assert.Equal("a run is played in Acts 1 to 4", RunActs.PlayedRange);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void IsActAcceptsOnlyActsOneThroughFour(int actNumber, bool expected) =>
        Assert.Equal(expected, RunActs.IsAct(actNumber));

    [Theory]
    [InlineData(1, false, false, true, false)]
    [InlineData(2, false, false, true, false)]
    [InlineData(3, false, true, true, true)]
    [InlineData(4, true, false, false, true)]
    public void ActQueriesDistinguishStandardActsBreachThresholdAndMythicBreach(
        int actNumber,
        bool isMythic,
        bool allowsExtraction,
        bool hasNext,
        bool canWin)
    {
        Assert.Equal(isMythic, RunActs.IsMythicBreach(actNumber));
        Assert.Equal(allowsExtraction, RunActs.AllowsExtractionAfterBoss(actNumber));
        Assert.Equal(hasNext, RunActs.HasNext(actNumber));
        Assert.Equal(canWin, RunActs.CanWinIn(actNumber));
        Assert.Equal(isMythic, RunActs.IsMythicVictory(victory: true, actNumber));
        Assert.False(RunActs.IsMythicVictory(victory: false, actNumber));
    }

    [Theory]
    [InlineData(1, 0, 12, 11)]
    [InlineData(2, 12, 12, 11)]
    [InlineData(3, 24, 12, 11)]
    [InlineData(4, 36, 3, 2)]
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
    public void RequiredEncounterTiersOmitSkirmishInActFour()
    {
        for (int act = RunActs.First; act <= RunActs.StandardFinal; act++)
        {
            Assert.Equal<EncounterTier>(
                [EncounterTier.Skirmish, EncounterTier.Elite, EncounterTier.Boss],
                ActMapLayout.ForAct(act).RequiredEncounterTiers);
        }

        Assert.Equal<EncounterTier>(
            [EncounterTier.Elite, EncounterTier.Boss],
            ActMapLayout.ForAct(RunActs.Total).RequiredEncounterTiers);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void ActMapLayoutThrowsForOutOfRangeActs(int actNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapLayout.ForAct(actNumber));
        Assert.Throws<ArgumentOutOfRangeException>(() => ActMapLayout.FloorsBeforeAct(actNumber));
    }
}
