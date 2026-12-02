using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record CardEnchantmentDefinition(
    EnchantmentDefId Id,
    string Name,
    string Description,
    int BonusMaxHp = 0,
    int BonusAttack = 0,
    int BonusFlux = 0,
    int BonusArmor = 0,
    double BonusHaste = 0.0,
    double BonusLeech = 0.0,
    int StartingShield = 0,
    AugmentDefId? GrantedAugmentId = null);
