using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>Finds the hexes and units a scenario step needs in a seeded battle, in its board's own hex order.</summary>
internal static class BoardHexes
{
    /// <summary>The first hex of the standard board that satisfies <paramref name="match"/>.</summary>
    /// <exception cref="InvalidOperationException">No hex does, so the scenario lost its way.</exception>
    public static HexCoord First(string what, Func<HexCoord, bool> match) => FirstOn(BattleFactory.Board, what, match);

    /// <summary>The first hex of <paramref name="board"/> that satisfies <paramref name="match"/>.</summary>
    /// <exception cref="InvalidOperationException">No hex does, so the scenario lost its way.</exception>
    public static HexCoord FirstOn(BattleBoardSnapshot board, string what, Func<HexCoord, bool> match) =>
        board.Hexes.Where(match).Cast<HexCoord?>().FirstOrDefault()
            ?? throw new InvalidOperationException($"The board has no {what}.");

    /// <summary>The first unit on the battlefield that satisfies <paramref name="match"/>.</summary>
    /// <exception cref="InvalidOperationException">No unit does, so the scenario lost its way.</exception>
    public static UnitSnapshot Unit(BattleSnapshot snapshot, string what, Func<UnitSnapshot, bool> match) =>
        snapshot.Battlefield.Units.FirstOrDefault(match)
            ?? throw new InvalidOperationException($"The battlefield has no {what}.");

    /// <summary>The player's commander, which the snapshot names by id.</summary>
    /// <exception cref="InvalidOperationException">The commander has fallen, so the scenario lost its way.</exception>
    public static UnitSnapshot Commander(BattleSnapshot snapshot) =>
        snapshot.CommanderUnit ?? throw new InvalidOperationException("The battlefield has no commander.");

    /// <summary>The first of the player's units other than its commander.</summary>
    /// <exception cref="InvalidOperationException">There is none, so the scenario lost its way.</exception>
    public static UnitSnapshot Ally(BattleSnapshot snapshot, string what) =>
        Unit(snapshot, what, u => u.Faction == Faction.Player && u.Id != snapshot.Commander.UnitId);

    /// <summary>The hand card for <paramref name="cardId"/>.</summary>
    /// <exception cref="InvalidOperationException">The hand doesn't hold it, so the scenario lost its way.</exception>
    public static CardSnapshot Card(BattleSnapshot snapshot, string cardId) =>
        snapshot.Deck.Hand.FirstOrDefault(c => c.DefId.Value == cardId)
            ?? throw new InvalidOperationException($"The hand holds no {cardId}.");

    /// <summary>The first empty hex of <paramref name="faction"/>'s starting zone.</summary>
    public static HexCoord EmptyIn(BattleSnapshot snapshot, Faction faction) =>
        First($"empty hex in the {faction} zone", hex => IsEmpty(snapshot, hex) && BattleFactory.Board.IsInStartingZone(faction, hex));

    /// <summary>The first empty hex of the battle's board that the battle lets <paramref name="unit"/> move to.</summary>
    public static HexCoord FreeMove(BattleSession session, UnitId unit)
    {
        BattleSnapshot snapshot = session.GetSnapshot();
        return FirstOn(session.Board, "free hex to move to", hex => IsEmpty(snapshot, hex) && session.IsValidRepositionDestination(unit, hex));
    }

    /// <summary>Whether <paramref name="hex"/> is empty.</summary>
    public static bool IsEmpty(BattleSnapshot snapshot, HexCoord hex) => snapshot.Battlefield.UnitAt(hex) is null;
}
