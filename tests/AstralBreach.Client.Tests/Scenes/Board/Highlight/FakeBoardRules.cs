using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

/// <summary>Board rules that allow exactly the moves, steps and deploys a test lists.</summary>
internal sealed class FakeBoardRules : IBoardRules
{
    public HashSet<(UnitId Unit, HexCoord Hex)> RepositionDestinations { get; } = [];

    public HashSet<HexCoord> CommanderSteps { get; } = [];

    public HashSet<HexCoord> DeployHexes { get; } = [];

    public bool IsValidRepositionDestination(UnitId unitId, HexCoord hex) => RepositionDestinations.Contains((unitId, hex));

    public bool CanMoveCommanderTo(HexCoord hex) => CommanderSteps.Contains(hex);

    public bool IsValidPlayerDeployHex(HexCoord hex) => DeployHexes.Contains(hex);
}
