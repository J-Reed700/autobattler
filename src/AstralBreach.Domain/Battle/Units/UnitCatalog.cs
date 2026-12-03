using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// The unit definitions a battle looks ids up in. Content validation guarantees that every unit an encounter, a card,
/// an effect names is in the catalog, and that it has exactly one swarm summon for each side.
/// </summary>
internal sealed class UnitCatalog(IReadOnlyDictionary<UnitDefId, UnitDefinition> definitions)
{
    private readonly Dictionary<Faction, UnitDefinition> _swarmSummons = SwarmSummonsOf(definitions);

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

    /// <summary>The unit a unit of <paramref name="side"/> leaves where it falls under the side's Swarm synergy.</summary>
    /// <exception cref="InvalidOperationException">The catalog has no swarm summon for <paramref name="side"/>.</exception>
    public UnitDefinition SwarmSummonOf(Faction side) =>
        _swarmSummons.TryGetValue(side, out UnitDefinition? summon)
            ? summon
            : throw new InvalidOperationException($"The battle's unit catalog has no swarm summon for the {side} side.");

    private static Dictionary<Faction, UnitDefinition> SwarmSummonsOf(IReadOnlyDictionary<UnitDefId, UnitDefinition> definitions)
    {
        var summons = new Dictionary<Faction, UnitDefinition>();
        foreach (UnitDefinition definition in definitions.Values)
        {
            if (definition.Profile.SwarmSummonFor is Faction side)
            {
                summons.TryAdd(side, definition);
            }
        }

        return summons;
    }
}
