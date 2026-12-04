using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

internal static class BattleShieldExtensions
{
    /// <summary>Grants a shield and returns how much the unit's shield grew by, as the battle's own scaling decides.</summary>
    public static int GrantedShield(this BattleAggregate battle, UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        int before = battle.GetUnit(targetId).Shield;
        battle.GrantShield(sourceId, targetId, rawAmount);
        return battle.GetUnit(targetId).Shield - before;
    }
}
