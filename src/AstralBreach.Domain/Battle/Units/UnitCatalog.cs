using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The unit definitions a battle looks ids up in. Content validation guarantees that every unit an encounter, a card,
/// an effect or a side's Swarm synergy names is in the catalog.
/// </summary>
internal sealed class UnitCatalog(IReadOnlyDictionary<UnitDefId, UnitDefinition> definitions)
{
    /// <summary>
    /// A unit an encounter, a card, a summons or a forge calls for, so one that is missing is a fault in the content
    /// the battle was given.
    /// </summary>
    /// <exception cref="InvalidOperationException"><paramref name="id"/> is not in the catalog.</exception>
    public UnitDefinition Get(UnitDefId id) =>
        definitions.TryGetValue(id, out UnitDefinition? definition)
            ? definition
            : throw new InvalidOperationException($"Unit '{id}' is not in the battle's unit catalog.");

    public bool Contains(UnitDefId id) => definitions.ContainsKey(id);
}
