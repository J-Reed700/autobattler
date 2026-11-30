using AstralBreach.Application.Services;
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

    public bool IsValidPlayerDeployHex(HexCoord hex) => _session.IsValidPlayerDeployHex(hex);
}
