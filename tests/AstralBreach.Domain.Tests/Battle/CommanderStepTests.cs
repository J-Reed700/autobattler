using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class CommanderStepTests
{
    [Fact]
    public void TheCommanderStepsOncePerCommandPhaseAndGetsItsStepBackInTheNext()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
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

    [Fact]
    public void TheStepReportsTheMoveFromTheHexTheCommanderStoodOn()
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        HexCoord origin = CommanderHex(battle);
        HexCoord step = OpenNeighbors(battle)[0];
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        Assert.True(battle.TryMoveCommanderOneHex(step));

        UnitMovedEvent moved = Assert.Single(events.Events.OfType<UnitMovedEvent>());
        Assert.Equal(new UnitMovedEvent(battle.CurrentTick, battle.PlayerCommanderId, origin, step), moved);
        Assert.Equal(step, CommanderHex(battle));
    }

    private static HexCoord CommanderHex(BattleAggregate battle) => battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;

    private static List<HexCoord> OpenNeighbors(BattleAggregate battle) =>
        battle.Grid.GetValidNeighbors(CommanderHex(battle)).Where(hex => !battle.Grid.IsOccupied(hex)).ToList();
}
