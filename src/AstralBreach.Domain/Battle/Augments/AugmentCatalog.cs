using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// The augments a battle looks ids up in. Content validation guarantees that every augment a card, an item, an
/// enchantment or a unit's tier unlock names is in the catalog; the engine's built-in tier unlocks may not be.
/// </summary>
internal sealed class AugmentCatalog(IReadOnlyDictionary<AugmentDefId, TriggerDefinition> definitions)
{
    /// <summary>
    /// An augment a card, an item or an enchantment attaches, or a unit's named tier 2 unlock, so one that is missing
    /// is a fault in the content the battle was given.
    /// </summary>
    /// <exception cref="InvalidOperationException"><paramref name="id"/> is not in the catalog.</exception>
    public TriggerDefinition Get(AugmentDefId id) =>
        Find(id) ?? throw new InvalidOperationException($"Augment '{id}' is not in the battle's augment catalog.");

    /// <summary>A built-in tier unlock, which the content may leave out; null when it is missing.</summary>
    public TriggerDefinition? Find(AugmentDefId id) => definitions.TryGetValue(id, out TriggerDefinition? definition) ? definition : null;

    public bool Contains(AugmentDefId id) => definitions.ContainsKey(id);
}
