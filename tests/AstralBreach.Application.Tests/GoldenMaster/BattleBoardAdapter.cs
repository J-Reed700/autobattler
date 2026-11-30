using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// The golden kit's only reach through <see cref="BattleSession.Battle"/>. The Application API does not
/// expose the board's hexes or which of them accept a deployment, and the autopilot needs both to pick
/// targets. Keeping the reach-through here leaves one place to change once that API exists.
/// </summary>
internal sealed class BattleBoardAdapter
{
    private readonly BattleSession _session;

    public BattleBoardAdapter(BattleSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
    }

    /// <summary>Every hex on the board, in the grid's own fixed order.</summary>
    public IReadOnlyCollection<HexCoord> AllHexes => _session.Battle.Grid.AllHexes;

    public bool IsValidPlayerDeployHex(HexCoord hex) => _session.Battle.IsValidPlayerDeployHex(hex);
}
