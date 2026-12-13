using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

/// <summary>
/// Board rules that allow exactly the moves, steps and card targets a test lists. A card aimed as one of
/// <see cref="CardTargets"/> gets the answer listed for it at that hex, and is refused everywhere else.
/// </summary>
internal sealed class FakeBoardRules : IBoardRules
{
    private static readonly CardTargetSnapshot Refused = CardTargetSnapshot.Refused(BattleCommandError.OrderNeedsBoardHex);

    public HashSet<(UnitId Unit, HexCoord Hex)> RepositionDestinations { get; } = [];

    public HashSet<HexCoord> CommanderSteps { get; } = [];

    public Dictionary<(CardTargeting Card, HexCoord Hex), CardTargetSnapshot> CardTargets { get; } = [];

    public bool IsValidRepositionDestination(UnitId unitId, HexCoord hex) => RepositionDestinations.Contains((unitId, hex));

    public bool CanMoveCommanderTo(HexCoord hex) => CommanderSteps.Contains(hex);

    public CardTargetSnapshot JudgeCardTarget(CardTargeting card, HexCoord hex) =>
        CardTargets.TryGetValue((card, hex), out CardTargetSnapshot? target) ? target : Refused;

    public CardPlayPreviewSnapshot? PreviewCardPlay(CardInstanceId cardId, HexCoord hex) => null;

    /// <summary>Lets <paramref name="card"/> be played at <paramref name="hex"/>, promoting the ally there if <paramref name="promotes"/>.</summary>
    public void Allow(CardSnapshot card, HexCoord hex, bool promotes = false) =>
        CardTargets[(card.Profile.Targeting, hex)] = CardTargetSnapshot.Allowed(promotes);
}
