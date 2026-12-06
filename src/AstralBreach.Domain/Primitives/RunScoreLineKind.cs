namespace AstralBreach.Domain.Primitives;

/// <summary>Itemized categories that contribute base and mastery points to a run's score.</summary>
public enum RunScoreLineKind
{
    FloorsCleared = 0,
    BattlesWon = 1,
    ElitesDefeated = 2,
    BossesDefeated = 3,
    VictoryClear = 4,
    HullIntegrity = 5,
    RelicHoard = 6,
    CardUpgrades = 7,
    CardEnchantments = 8,
    EquippedGear = 9,
    SalvageReserve = 10
}
