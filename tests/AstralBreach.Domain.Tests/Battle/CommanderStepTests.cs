using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class CommanderStepTests
{
    [Fact]
    public void TheCommanderStepsOncePerCommandPhaseAndGetsItsStepBackInTheNext()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, []);
        HexCoord step = OpenNeighbors(battle)[0];
        Assert.True(battle.CommanderStepAvailable);
        Assert.True(battle.CanMoveCommanderTo(step));

        Assert.True(battle.TryMoveCommanderOneHex(step));

        Assert.False(battle.CommanderStepAvailable);
        Assert.DoesNotContain(OpenNeighbors(battle), battle.CanMoveCommanderTo);
        Assert.False(battle.TryMoveCommanderOneHex(OpenNeighbors(battle)[0]));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.BeginCommandPhase();

        Assert.True(battle.CommanderStepAvailable);
        Assert.True(battle.TryMoveCommanderOneHex(OpenNeighbors(battle)[0]));
    }

    private static List<HexCoord> OpenNeighbors(BattleAggregate battle)
    {
        HexCoord commander = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        return battle.Grid.GetValidNeighbors(commander).Where(hex => !battle.Grid.IsOccupied(hex)).ToList();
    }
}
