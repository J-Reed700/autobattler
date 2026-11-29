using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat;

/// <summary>
/// Segregated combat mutation/query port used by Status handlers, Ability effects, and Trigger rules (ISP/DIP).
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

    Unit? GetUnit(UnitId id);
    IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null);
    Unit? GetCommander(Faction faction);

    DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, bool isAbilityDamage = false, bool allowCrit = false);
    int GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount);
    int HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount);
    double GrantMana(UnitId? sourceId, UnitId targetId, double amount);
    double DrainMana(UnitId? sourceId, UnitId targetId, double amount);
    void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks);
    void BuffUnitStats(UnitId targetId, int bonusAttack = 0, int bonusFlux = 0, int bonusArmor = 0, double bonusHaste = 0.0, int bonusMaxHp = 0);
    bool PromoteUnit(UnitId unitId);
    int StripShield(UnitId targetId, int maxAmount = 0);
    void CleanseUnitStatuses(UnitId targetId);
    bool BlinkUnit(UnitId unitId, HexCoord destination);
    Unit? SummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor);
    bool AttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId);
    void AddPlayerEnergy(double amount);
    void BankPlayerEnergy(int amount);
    int DrawPlayerCards(int count);

    void AddStars(int amount);
    bool TrySpendStars(int amount);
    void AddConduit(int amount);
    void ShiftPolarity(int bonusConduit = 0);
    bool SwapUnits(UnitId unitA, UnitId unitB);
    bool DashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps);
    int KnockbackUnit(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusType? collisionStatus = null,
        int collisionStatusStacks = 0);
    bool PullUnitToward(UnitId targetId, HexCoord towardHex, int distance);
    Unit? ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus);
}
