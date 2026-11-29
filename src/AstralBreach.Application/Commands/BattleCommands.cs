using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Commands;

public readonly record struct PlayCardCommand(CardInstanceId CardId, HexCoord? TargetHex);

public readonly record struct MoveCommanderCommand(HexCoord TargetHex);

public readonly record struct RepositionUnitCommand(UnitId UnitId, HexCoord TargetHex);

public readonly record struct StartClashPulseCommand;

public readonly record struct AdvanceTicksCommand(int TickCount);

public readonly record struct CommandResult(
    bool Succeeded,
    string? Error = null,
    bool WasPromotion = false,
    UnitId? AffectedUnitId = null)
{
    public static CommandResult Ok(UnitId? affectedUnitId = null, bool wasPromotion = false) =>
        new(true, null, wasPromotion, affectedUnitId);

    public static CommandResult Fail(string error) => new(false, error);
}
