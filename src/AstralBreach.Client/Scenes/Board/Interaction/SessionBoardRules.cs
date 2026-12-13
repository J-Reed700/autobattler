using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>The board's rules as the bound battle session answers them.</summary>
internal sealed class SessionBoardRules : IBoardRules
{
    private readonly BattleSession _session;

    public SessionBoardRules(BattleSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    public bool IsValidRepositionDestination(UnitId unitId, HexCoord hex) => _session.IsValidRepositionDestination(unitId, hex);

    public bool CanMoveCommanderTo(HexCoord hex) => _session.CanMoveCommanderTo(hex);

    public CardTargetSnapshot JudgeCardTarget(CardTargeting card, HexCoord hex) => _session.JudgeCardTarget(card, hex);

    public CardPlayPreviewSnapshot? PreviewCardPlay(CardInstanceId cardId, HexCoord hex) => _session.PreviewCardPlay(cardId, hex);
}
