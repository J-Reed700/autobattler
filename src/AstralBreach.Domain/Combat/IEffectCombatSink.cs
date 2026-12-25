using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat;

/// <summary>The mutations ability effects and trigger rules may perform on a battle.</summary>
public interface IEffectCombatSink : IStatusCombatContext
{
    void GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount);
    void HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount);
    double GrantMana(UnitId? sourceId, UnitId targetId, double amount);
    double DrainMana(UnitId? sourceId, UnitId targetId, double amount);
    void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks);
    void BuffUnitStats(UnitId targetId, StatModifier modifier);
    bool TryPromoteUnit(UnitId unitId);
    void StripAllShield(UnitId targetId);
    void CleanseUnitStatuses(UnitId targetId);
    bool TryBlinkUnit(UnitId unitId, HexCoord destination);
    Unit? TrySummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor);
    void AddPlayerEnergy(double amount);
    void BankPlayerEnergy(int amount);
    void DrawPlayerCards(int count);

    void AddEmbers(int amount);
    bool TrySpendEmbers(int amount);
    void AddConduit(int amount);
    void ShiftPolarity(int bonusConduit);
    bool TrySwapUnits(UnitId unitA, UnitId unitB);
    bool TryDashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps);
    void KnockbackUnit(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusDose? collisionStatus);
    bool TryPullUnitToward(UnitId targetId, HexCoord towardHex, int distance);
    void DespawnUnit(UnitId targetId);
    bool TryRelocateUnit(UnitId targetId, RelocateStrategy strategy);
    void ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus);
}
