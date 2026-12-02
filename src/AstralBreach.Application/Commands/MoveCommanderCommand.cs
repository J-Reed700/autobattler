using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Commands;

public readonly record struct MoveCommanderCommand(HexCoord TargetHex);
