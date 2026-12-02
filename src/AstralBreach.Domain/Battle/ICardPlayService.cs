using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

public interface ICardPlayService
{
    CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex);
}
