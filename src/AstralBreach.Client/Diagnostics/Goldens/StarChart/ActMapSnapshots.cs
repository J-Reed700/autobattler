using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// Act map states the seeded run never reaches, each made from the run's real snapshot by changing only what the state
/// needs.
/// </summary>
internal static class ActMapSnapshots
{
    /// <summary>The run without a relic, which never happens: every run starts with its commander's.</summary>
    public static RunSnapshot NoRelics(RunSnapshot run) => run with { Inventory = run.Inventory with { Relics = [] } };

    /// <summary>
    /// The run holding, in rarity order, the first relic of each rarity by id: the walk never finds a common one.
    /// </summary>
    public static RunSnapshot RelicOfEveryRarity(RunSnapshot run, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        RelicDefinition[] relics =
        [
            .. Enum.GetValues<RelicRarity>().Select(rarity => catalog.Relics.Values
                .Where(relic => relic.Rarity == rarity)
                .OrderBy(relic => relic.Id.Value, StringComparer.Ordinal)
                .First()),
        ];
        return run with { Inventory = run.Inventory with { Relics = relics } };
    }

    /// <summary>
    /// The run's map with <paramref name="node"/> under a flux surge, a hazard no map of the seeded run holds. The map is
    /// made anew, since its nodes are looked up through an index its constructor builds.
    /// </summary>
    public static RunSnapshot UnderFluxSurge(RunSnapshot run, MapNodeId node)
    {
        ActMapSnapshot map = run.Map;
        MapNodeSnapshot[] nodes =
        [
            .. map.Nodes.Select(each => each.Id == node
                ? each with { Threat = each.Threat with { Sector = SectorModifierRules.For(SectorModifier.FluxSurge) } }
                : each),
        ];
        return run with { Map = new ActMapSnapshot(map.ActNumber, map.TotalFloors, map.LanesPerFloor, nodes, map.BossNodeId, map.Route) };
    }
}
