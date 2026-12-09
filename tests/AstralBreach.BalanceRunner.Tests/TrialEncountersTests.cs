using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner.Tests;

/// <summary>The trials stage each encounter on a floor its act's map has for its tier.</summary>
public sealed class TrialEncountersTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(RunActs.StandardFinal)]
    [InlineData(RunActs.MythicFinal)]
    [InlineData(RunActs.Total)]
    public void ABossIsFoughtOnItsActsBossFloor(int actNumber) =>
        Assert.Equal(ActMapLayout.ForAct(actNumber).BossFloor, FloorOf(actNumber, EncounterTier.Boss));

    [Fact]
    public void TheFixedActsStageTheirFightsOnTheFloorsThatHoldThem()
    {
        Assert.Equal(ActMapLayout.MythicVanguardFloor, FloorOf(RunActs.MythicFinal, EncounterTier.Elite));
        Assert.Equal(ActMapLayout.VoidVanguardFloor, FloorOf(RunActs.Total, EncounterTier.Elite));
        Assert.Equal(ActMapLayout.VoidSkirmishFloor, FloorOf(RunActs.Total, EncounterTier.Skirmish));
    }

    [Fact]
    public void ARolledActStagesItsFightsBeforeItsBoss()
    {
        int bossFloor = ActMapLayout.ForAct(1).BossFloor;
        Assert.InRange(FloorOf(1, EncounterTier.Skirmish), 0, bossFloor - 1);
        Assert.InRange(FloorOf(1, EncounterTier.Elite), 0, bossFloor - 1);
    }

    [Fact]
    public void AMythicBreachSkirmishIsRefusedForTheGauntletHasNoSkirmishFloor() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FloorOf(RunActs.MythicFinal, EncounterTier.Skirmish));

    private static int FloorOf(int actNumber, EncounterTier tier)
    {
        var encounter = new EncounterDefinition(
            new EncounterDefId($"enc_trial_{actNumber}_{tier}"),
            "Trial",
            [],
            BattlefieldLayout.Standard7x6,
            tier,
            ActNumber: actNumber);
        BattleEncounterSetup setup = TrialEncounters.AtTierFloor(encounter, breachDepth: 0);
        return setup.FloorIndex;
    }
}
