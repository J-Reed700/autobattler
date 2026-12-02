using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>
/// The augments a battle looks ids up in. Content validation guarantees that every augment a card, an item, an
/// enchantment or a unit's tier unlock names is in the catalog, and that it holds one tier 2 unlock for each movement
/// archetype and one tier 3 unlock, so a lookup that finds nothing is a fault in the content the battle was given.
/// </summary>
internal sealed class AugmentCatalog
{
    private readonly IReadOnlyDictionary<AugmentDefId, TriggerDefinition> _definitions;
    private readonly Dictionary<MovementArchetype, TriggerDefinition> _archetypeUnlocks;
    private readonly TriggerDefinition? _apexUnlock;

    public AugmentCatalog(IReadOnlyDictionary<AugmentDefId, TriggerDefinition> definitions)
    {
        _definitions = definitions;
        _archetypeUnlocks = definitions.Values
            .Where(definition => definition.Attachment.Unlock is ArchetypeUnlock)
            .ToDictionary(definition => ((ArchetypeUnlock)definition.Attachment.Unlock!).Archetype);
        _apexUnlock = definitions.Values.SingleOrDefault(definition => definition.Attachment.Unlock is ApexUnlock);
    }

    /// <exception cref="InvalidOperationException"><paramref name="id"/> is not in the catalog.</exception>
    public TriggerDefinition Get(AugmentDefId id) =>
        _definitions.TryGetValue(id, out TriggerDefinition? definition)
            ? definition
            : throw new InvalidOperationException($"Augment '{id}' is not in the battle's augment catalog.");

    public bool Contains(AugmentDefId id) => _definitions.ContainsKey(id);

    /// <summary>The tier 2 unlock of the units of <paramref name="archetype"/> whose definitions name none.</summary>
    /// <exception cref="InvalidOperationException">The catalog has no such unlock.</exception>
    public TriggerDefinition Tier2UnlockOf(MovementArchetype archetype) =>
        _archetypeUnlocks.TryGetValue(archetype, out TriggerDefinition? unlock)
            ? unlock
            : throw new InvalidOperationException($"The battle's augment catalog has no tier 2 unlock for the {archetype} archetype.");

    /// <summary>The tier 3 unlock every unit takes.</summary>
    /// <exception cref="InvalidOperationException">The catalog has no such unlock.</exception>
    public TriggerDefinition ApexUnlock =>
        _apexUnlock ?? throw new InvalidOperationException("The battle's augment catalog has no tier 3 unlock.");
}
