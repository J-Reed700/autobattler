using AstralBreach.Application.Services;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board;

/// <summary>
/// The Colossal 9x7 board's space, whose hexes centre elsewhere than the standard board's, so a hex placed through the
/// wrong board's space lands somewhere else.
/// </summary>
internal static class ColossalBoard
{
    public static BoardSpace Space { get; } = new(BattleFactory.BoardFor(BattlefieldLayout.Colossal9x7));

    /// <summary>The hex in its last column and last row, which the standard board doesn't have.</summary>
    public static HexCoord FarCorner { get; } = HexCoord.FromOffset(Space.Board.Columns - 1, Space.Board.Rows - 1);
}
