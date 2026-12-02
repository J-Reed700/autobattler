using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Equippable cybernetic gear definition (The Last Flame style) attachable to Units, Banners, or the Commander.
/// </summary>
public sealed record ItemDefinition(
    ItemDefId Id,
    string Name,
    string Description,
    ItemRarity Rarity = ItemRarity.Common,
    int BonusMaxHp = 0,
    int BonusAttack = 0,
    int BonusFlux = 0,
    int BonusArmor = 0,
    double BonusHaste = 0.0,
    double BonusCritChance = 0.0,
    double BonusLeech = 0.0,
    double BonusManaRegen = 0.0,
    int StartingShield = 0,
    double StartingManaPercent = 0.0,
    int ThornsDamage = 0,
    double ExecuteThresholdPercent = 0.0,
    AugmentDefId? GrantedAugmentId = null);
