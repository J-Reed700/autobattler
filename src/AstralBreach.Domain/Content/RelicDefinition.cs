using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record RelicDefinition(
    RelicDefId Id,
    string Name,
    string Description,
    TriggerDefinition? Trigger = null,
    RelicRarity Rarity = RelicRarity.Common,
    string FactionTag = "neutral",
    RelicPassiveModifiers? Modifiers = null);
