using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record RelicDefinition(
    RelicDefId Id,
    string Name,
    string Description,
    FactionTag FactionTag,
    TriggerDefinition? Trigger = null,
    RelicRarity Rarity = RelicRarity.Common,
    RelicPassiveModifiers Modifiers = default)
{
    /// <summary>The diorama art shown for this relic; required in content JSON and validated at startup.</summary>
    public CardArtKind? ArtKind { get; init; }
}
