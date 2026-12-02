using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run's state as a save holds it, and back. The memento lays the state out flat; the room comes from
/// <see cref="RunRestoreRules"/>, which refuses a memento whose phase and room state disagree.
/// </summary>
internal static class RunMementoMapping
{
    public static RunState ToState(RunMemento memento, ActMap map, RunRoom room, CommanderDefinition commander) => new(
        new RunSetup(memento.RunId, memento.Seed, commander, memento.BreachDepth, memento.Mode),
        new RunResources(memento.CurrentHp, memento.MaxHp, memento.Salvage),
        new RunProgress(memento.BattlesWon, memento.ElitesDefeated, memento.StepCounter),
        new RunDeck([.. memento.Deck], memento.NextRunCardId),
        new RunLoadout([.. memento.Relics], [.. memento.ItemStash], [.. memento.CommanderEquippedItemIds]),
        new CardOfferHistory(memento.RarePityOffset, [.. memento.RecentlyOfferedCardIds]),
        new RunPosition(map, memento.CurrentNodeId, [.. memento.VisitedNodeIds], room));

    public static RunMemento ToMemento(RunState state)
    {
        RunPosition position = state.Position;
        return new RunMemento(
            RunId: state.Setup.RunId,
            Seed: state.Setup.Seed,
            CommanderId: state.Setup.Commander.Id,
            Mode: state.Setup.Mode,
            ActNumber: state.ActNumber,
            CurrentHp: state.Resources.CurrentHp,
            MaxHp: state.Resources.MaxHp,
            Salvage: state.Resources.Salvage,
            NextRunCardId: state.Deck.NextRunCardId,
            StepCounter: state.Progress.StepCounter,
            BattlesWon: state.Progress.BattlesWon,
            ElitesDefeated: state.Progress.ElitesDefeated,
            CurrentNodeId: position.CurrentNodeId,
            VisitedNodeIds: [.. position.VisitedNodeIds],
            Phase: position.Phase,
            Deck: state.Deck.Cards,
            Relics: state.Loadout.Relics,
            PendingReward: position.PendingReward,
            ActiveShop: position.ActiveShop,
            ActiveEventId: position.ActiveEventId,
            LastEventSummary: position.LastEventSummary,
            ItemStash: state.Loadout.ItemStash,
            CommanderEquippedItemIds: state.Loadout.CommanderItems,
            PendingActTransition: position.PendingActTransition,
            BreachDepth: state.Setup.BreachDepth,
            RarePityOffset: state.Offers.RarePityOffset,
            ActiveVault: position.ActiveVault,
            ActiveArmory: position.ActiveArmory,
            RecentlyOfferedCardIds: state.Offers.RecentlyOffered);
    }
}
