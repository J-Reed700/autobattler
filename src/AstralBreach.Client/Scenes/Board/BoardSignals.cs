using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>What the board tells the battle screen, as the board's public events do.</summary>
/// <param name="HexClicked">The player clicked a hex.</param>
/// <param name="HexHovered">The pointer moved onto a hex, or off the board.</param>
/// <param name="UnitPickupChanged">A drag picked a unit up, or the pickup was dropped.</param>
/// <param name="UnitRepositionRequested">The player dragged a unit onto another hex.</param>
/// <param name="HitstopRequested">An effect asks to freeze the action for a number of seconds.</param>
internal sealed record BoardSignals(
    Action<HexCoord> HexClicked,
    Action<HexCoord?> HexHovered,
    Action<UnitId?> UnitPickupChanged,
    Action<UnitId, HexCoord> UnitRepositionRequested,
    Action<float> HitstopRequested);
