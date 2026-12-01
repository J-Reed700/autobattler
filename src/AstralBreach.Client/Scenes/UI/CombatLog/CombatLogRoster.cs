using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// The units the log has seen, from the battle's snapshots and its deployments, the commanders among them, and the
/// content that names the rest.
/// </summary>
internal sealed class CombatLogRoster : ICombatLogNames
{
    private readonly Dictionary<UnitId, UnitSighting> _units = [];
    private readonly HashSet<UnitId> _commanders = [];
    private IContentCatalog? _catalog;

    /// <summary>Forgets every unit and names what follows from <paramref name="catalog"/>.</summary>
    public void Reset(IContentCatalog catalog)
    {
        _catalog = catalog;
        _units.Clear();
        _commanders.Clear();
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

    public string NameOf(UnitId id) => _units.TryGetValue(id, out UnitSighting unit) ? unit.Name : $"Unit#{id.Value}";

    public bool IsPlayerUnit(UnitId id) => _units.TryGetValue(id, out UnitSighting unit) && unit.Faction == Faction.Player;

    public bool IsCommander(UnitId id) => _commanders.Contains(id);

    public string UnitDefinitionName(UnitDefId id) =>
        _catalog is not null && _catalog.Units.TryGetValue(id, out UnitDefinition? definition) ? definition.Name : id.Value;

    public string AbilityName(AbilityDefId id)
    {
        if (_catalog is not null)
        {
            foreach (UnitDefinition unit in _catalog.Units.Values)
            {
                if (unit.Kit.ActiveAbility is not null && unit.Kit.ActiveAbility.Id == id)
                {
                    return unit.Kit.ActiveAbility.Name;
                }
            }
        }

        return id.Value;
    }
}
