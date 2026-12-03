using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// The units the log has seen, from the battle's snapshots and its deployments, the commanders among them, and the
/// content that names the rest.
/// </summary>
internal sealed class CombatLogRoster : ICombatLogNames
{
    private readonly IContentCatalog _catalog;
    private readonly Dictionary<UnitId, UnitSighting> _units = [];
    private readonly HashSet<UnitId> _commanders = [];

    /// <param name="catalog">The content that names the units and abilities the events refer to by definition.</param>
    public CombatLogRoster(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    /// <summary>Sees every unit on <paramref name="snapshot"/>'s battlefield, and knows its commanders by their class.</summary>
    public void Index(BattleSnapshot snapshot)
    {
        foreach (UnitSnapshot unit in snapshot.Battlefield.Units)
        {
            Sight(new UnitSighting(unit.Id, unit.Profile.Name, unit.Faction));
            if (unit.Profile.UnitClass == UnitClass.Commander)
            {
                _commanders.Add(unit.Id);
            }
        }
    }

    /// <summary>Sees <paramref name="sighting"/>'s unit, by the name and side it gives.</summary>
    public void Sight(UnitSighting sighting) => _units[sighting.Id] = sighting;

    public string NameOf(UnitId id) => Seen(id).Name;

    public bool IsPlayerUnit(UnitId id) => Seen(id).Faction == Faction.Player;

    public bool IsCommander(UnitId id) => _commanders.Contains(id);

    public string UnitDefinitionName(UnitDefId id) => _catalog.GetUnit(id).Name;

    public string AbilityName(AbilityDefId id) => _catalog.GetAbility(id).Name;

    // Every unit enters a battle through a deployment event, which the log sights, or stands on a snapshot the log has
    // indexed, so a line naming a unit the log never saw is a wiring bug.
    private UnitSighting Seen(UnitId id) => _units.TryGetValue(id, out UnitSighting unit)
        ? unit
        : throw new KeyNotFoundException($"The combat log names {id}, which it never saw on the field.");
}
