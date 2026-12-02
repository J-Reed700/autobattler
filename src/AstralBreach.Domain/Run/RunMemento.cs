using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Everything a run holds between steps, for a save. An empty list means none; a null member means the run has no
/// such state in its phase (no current node yet, no reward pending, no open shop).
/// </summary>
/// <param name="Identity">Which run it is.</param>
/// <param name="Resources">The run's HP and Salvage.</param>
/// <param name="Progress">The run's counters.</param>
/// <param name="Deck">The run's deck.</param>
/// <param name="Loadout">The run's relics and items.</param>
/// <param name="Offers">What the run remembers of the cards it has offered.</param>
/// <param name="Position">Where on its act's map the run is, and the room it is in.</param>
public sealed record RunMemento(
    RunIdentity Identity,
    RunResources Resources,
    RunProgress Progress,
    RunDeck Deck,
    RunLoadout Loadout,
    CardOfferHistory Offers,
    RunPositionMemento Position);
