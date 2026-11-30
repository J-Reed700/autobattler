using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Commands;

public readonly record struct RepositionUnitCommand(UnitId UnitId, HexCoord TargetHex);
