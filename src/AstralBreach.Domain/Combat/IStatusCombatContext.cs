using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat;

/// <summary>The narrow surface status effect handlers need from a battle.</summary>
public interface IStatusCombatContext : IUnitQueryContext
{
    DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin);
}
