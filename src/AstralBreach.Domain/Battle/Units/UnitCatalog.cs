using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The unit definitions a battle looks ids up in. Content validation guarantees that every unit an encounter, a card
/// or an effect names is in the catalog.
/// </summary>
internal sealed class UnitCatalog(IReadOnlyDictionary<UnitDefId, UnitDefinition> definitions)
{
    /// <summary>
    /// A unit an encounter, a summons or a forge calls for, so one that is missing is a fault in the content the
    /// battle was given.
    /// </summary>
    /// <exception cref="InvalidOperationException"><paramref name="id"/> is not in the catalog.</exception>
    public UnitDefinition Get(UnitDefId id) =>
        Find(id) ?? throw new InvalidOperationException($"Unit '{id}' is not in the battle's unit catalog.");

    /// <summary>
    /// A unit a card deploys; null when it is missing. Card play reports that as a failed deploy after the card's
    /// costs are paid, a known bug its refusal tests pin, so a missing unit fails the deploy instead of faulting.
    /// </summary>
    public UnitDefinition? Find(UnitDefId id) => definitions.TryGetValue(id, out UnitDefinition? definition) ? definition : null;

    public bool Contains(UnitDefId id) => definitions.ContainsKey(id);
}
