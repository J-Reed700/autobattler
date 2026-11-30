using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    CardType CardType,
    int EnergyCost,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId = null,
    AugmentDefId? AugmentDefId = null,
    IReadOnlyList<EffectSpec>? OrderEffects = null,
    string FactionTag = "neutral",
    CardRarity Rarity = CardRarity.Common,
    bool IsXCost = false,
    bool ExhaustsOnPlay = false,
    int StarCost = 0,
    int StarsGranted = 0);
