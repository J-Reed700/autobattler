using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat;

/// <summary>
/// What status handlers, ability effects and trigger rules may ask of a battle, and have it do.
/// </summary>
public interface IBattleCombatContext
{
    int CurrentTick { get; }
    int Stars { get; }
    BattlePolarity Polarity { get; }
    int Conduit { get; }
    IHexGridReadOnly Grid { get; }
    IDomainEventBus EventBus { get; }
    IRandomNumberGenerator Rng { get; }

    /// <summary>The unit with <paramref name="id"/>, alive or dead.</summary>
    /// <exception cref="KeyNotFoundException">The battle never gave out <paramref name="id"/>.</exception>
    Unit GetUnit(UnitId id);

    /// <summary>The living units of <paramref name="faction"/> on the six hexes around <paramref name="hex"/>, in id order.</summary>
    IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction);
    IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null);
    Unit? GetCommander(Faction faction);

    DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin);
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

    void AddStars(int amount);
    bool TrySpendStars(int amount);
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
        StatusType? collisionStatus = null,
        int collisionStatusStacks = 0);
    bool TryPullUnitToward(UnitId targetId, HexCoord towardHex, int distance);
    bool DespawnUnit(UnitId targetId);
    bool TryRelocateUnit(UnitId targetId, RelocateStrategy strategy, HexCoord? destination = null);
    void ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus);
}
