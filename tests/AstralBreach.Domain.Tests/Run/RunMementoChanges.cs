using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Changes one part of a run's memento and keeps every other, so a test breaks only the value it is about.
/// </summary>
internal static class RunMementoChanges
{
    public static RunMemento WithIdentity(this RunMemento memento, Func<RunIdentity, RunIdentity> change) =>
        memento with { Identity = change(memento.Identity) };

    public static RunMemento WithResources(this RunMemento memento, Func<RunResources, RunResources> change) =>
        memento with { Resources = change(memento.Resources) };

    public static RunMemento WithProgress(this RunMemento memento, Func<RunProgress, RunProgress> change) =>
        memento with { Progress = change(memento.Progress) };

    public static RunMemento WithDeck(this RunMemento memento, Func<RunDeck, RunDeck> change) =>
        memento with { Deck = change(memento.Deck) };

    public static RunMemento WithLoadout(this RunMemento memento, Func<RunLoadout, RunLoadout> change) =>
        memento with { Loadout = change(memento.Loadout) };

    public static RunMemento WithOffers(this RunMemento memento, Func<CardOfferHistory, CardOfferHistory> change) =>
        memento with { Offers = change(memento.Offers) };

    public static RunMemento WithPosition(this RunMemento memento, Func<RunPositionMemento, RunPositionMemento> change) =>
        memento with { Position = change(memento.Position) };

    /// <summary>Changes the room the run stands in, which its position holds.</summary>
    public static RunMemento WithRoom(this RunMemento memento, Func<RunRoomMemento, RunRoomMemento> change) =>
        memento.WithPosition(position => position with { Room = change(position.Room) });
}
