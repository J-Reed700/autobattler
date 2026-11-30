using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>The battle's answers about where the player may act, which decide what the board highlights.</summary>
internal interface IBoardRules
{
    bool IsValidRepositionDestination(UnitId unitId, HexCoord hex);

    bool CanMoveCommanderTo(HexCoord hex);

    bool IsValidPlayerDeployHex(HexCoord hex);
}
