using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run's state as a save holds it, and back. The memento keeps the state's parts as they are, except the setup,
/// which it holds by the commander's ID, and the room, which it holds as a field for each room's state; the room comes
/// from <see cref="RunRestoreRules"/>, which refuses a memento whose phase and room state disagree.
/// </summary>
internal static class RunMementoMapping
{
    public static RunState ToState(RunMemento memento, ActMap map, RunRoom room, CommanderDefinition commander)
    {
        RunIdentity identity = memento.Identity;
        return new RunState(
            new RunSetup(identity.RunId, identity.Seed, commander, identity.BreachDepth, identity.Mode),
            memento.Resources,
            memento.Progress,
            memento.Deck,
            memento.Loadout,
            memento.Offers,
            new RunPosition(map, memento.Position.CurrentNodeId, [.. memento.Position.VisitedNodeIds], room));
    }

    public static RunMemento ToMemento(RunState state)
    {
        RunSetup setup = state.Setup;
        RunPosition position = state.Position;
        return new RunMemento(
            new RunIdentity(setup.RunId, setup.Seed, setup.Commander.Id, setup.Mode, setup.BreachDepth),
            state.Resources,
            state.Progress,
            state.Deck,
            state.Loadout,
            state.Offers,
            new RunPositionMemento(
                state.ActNumber,
                position.CurrentNodeId,
                [.. position.VisitedNodeIds],
                position.Phase,
                new RunRoomMemento(
                    position.PendingReward,
                    position.ActiveEventId,
                    position.LastOutcome,
                    position.PendingActTransition,
                    new RunRoomStops(
                        position.ActiveShop,
                        position.ActiveVault,
                        position.ActiveArmory,
                        position.ActiveForge))));
    }
}
