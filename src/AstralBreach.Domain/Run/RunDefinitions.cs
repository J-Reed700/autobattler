using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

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

public sealed record CommanderDefinition(
    CommanderDefId Id,
    UnitDefId UnitDefId,
    string Name,
    string Title,
    string FactionTag,
    string Description,
    RelicDefId StartingRelicId,
    IReadOnlyList<CardDefId> StarterDeckCardIds);

public sealed record AnomalyChoiceDefinition(
    string Label,
    string ResultText,
    int SalvageDelta = 0,
    int HpDelta = 0,
    int MaxHpDelta = 0,
    bool GrantRandomRelic = false,
    bool GrantRandomCard = false,
    bool UpgradeRandomCard = false,
    bool RemoveRandomCard = false,
    bool GrantRandomItem = false);

public sealed record AnomalyEventDefinition(
    AnomalyEventDefId Id,
    string Title,
    string Description,
    IReadOnlyList<AnomalyChoiceDefinition> Choices);

public sealed record RunCardEntry(
    int RunCardId,
    CardDefId CardDefId,
    int UpgradeLevel = 0,
    EnchantmentDefId? EnchantmentId = null,
    IReadOnlyList<ItemDefId>? EquippedItemIds = null);
