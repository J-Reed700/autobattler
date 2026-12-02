using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Commands;

public readonly record struct PlayCardCommand(CardInstanceId CardId, HexCoord? TargetHex);
