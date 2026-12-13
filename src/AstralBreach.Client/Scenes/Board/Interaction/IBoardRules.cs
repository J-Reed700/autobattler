using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>The battle's answers about where the player may act, which decide what the board highlights.</summary>
internal interface IBoardRules
{
    bool IsValidRepositionDestination(UnitId unitId, HexCoord hex);

    bool CanMoveCommanderTo(HexCoord hex);

    /// <summary>Whether a card aimed as <paramref name="card"/> may be played at <paramref name="hex"/>, and how it lands there.</summary>
    CardTargetSnapshot JudgeCardTarget(CardTargeting card, HexCoord hex);

    /// <summary>Pure read-only tactical forecast for playing <paramref name="cardId"/> at <paramref name="hex"/>.</summary>
    CardPlayPreviewSnapshot? PreviewCardPlay(CardInstanceId cardId, HexCoord hex);
}
