using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record RelicDefinition(
    RelicDefId Id,
    string Name,
    string Description,
    string FactionTag,
    TriggerDefinition? Trigger = null,
    RelicRarity Rarity = RelicRarity.Common,
    RelicPassiveModifiers Modifiers = default);
