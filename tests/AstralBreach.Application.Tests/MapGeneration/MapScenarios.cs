using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>
/// What the map golden generates from. First the game's content, in the order a run hands it to the generator, on
/// enough seeds to take every branch of the generator that content can reach. Then content shapes the game never ships,
/// each taking a branch the game's content can't: a pool of one in every tier, or no events at all. Content with a tier
/// missing from an act is refused, so no shape lacks one.
/// </summary>
internal static class MapScenarios
{
    private const int GameContentSeeds = 16;
    private const int ShapeSeeds = 2;

    /// <summary>The seeds the run goldens start their runs from.</summary>
    private static readonly ImmutableArray<ulong> RunSeeds = [0x5EED1001UL, 0x5EED2002UL];

    /// <summary>
    /// Seeds whose maps take a branch the earlier seeds' maps don't, found by searching seeds 1 to 20,000 of each act.
    /// In Act 1: at 239 a repair tries and undoes every candidate, the void-market and armory-relay repairs give up and
    /// the first map is rejected; at 301 the forge-camp repair gives up; at 705 the elite repair does; at 1285 the shrine
    /// repair finds no node on floors 2 to 9 and promotes one on floor 1; at 2512 it finds none on floor 1 either. In
    /// Act 2, at 8990, the first two maps are rejected. In Act 3, at 302, the first map is rejected with three elites,
    /// the fewest that still earn a second overclocked one.
    /// </summary>
    private static readonly ImmutableArray<ulong> RareBranchSeeds = [239, 301, 705, 1285, 2512, 8990, 302];

    public static IEnumerable<MapScenario> All()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        yield return new MapScenario(
            "game content",
            ContentOrder.ById(catalog.Encounters.Values, static encounter => encounter.Id.Value),
            ContentOrder.ById(catalog.AnomalyEvents.Values, static anomalyEvent => anomalyEvent.Id.Value),
            catalog.Units,
            [.. Enumerable.Range(RunActs.First, RunActs.Total)],
            [.. RunSeeds, .. Seeds(GameContentSeeds), .. RareBranchSeeds]);

        yield return Shape("one encounter a tier", EveryAct(skirmishes: 1), [Event("event_a")], [.. Enumerable.Range(RunActs.First, RunActs.Total)]);
        yield return Shape("no events", EveryAct(skirmishes: 2), [], [RunActs.MythicFinal]);
    }

    // Each act stocks elites and a boss, and skirmishes only when its map has skirmish floors.
    private static IReadOnlyList<EncounterDefinition> EveryAct(int skirmishes) =>
    [
        .. Enumerable.Range(RunActs.First, RunActs.Total).SelectMany(act => ActEncounters(act, skirmishes))
    ];

    private static IEnumerable<EncounterDefinition> ActEncounters(int act, int skirmishes)
    {
        if (ActMapLayout.ForAct(act).RequiredEncounterTiers.Contains(EncounterTier.Skirmish))
        {
            foreach (int number in Enumerable.Range(1, skirmishes))
            {
                yield return Skirmish($"a{act}s{number}") with { ActNumber = act };
            }
        }

        yield return Elite($"a{act}e1") with { ActNumber = act };
        yield return Boss($"a{act}b1") with { ActNumber = act };
    }

    private static MapScenario Shape(
        string name,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events,
        ImmutableArray<int> acts) =>
        new(name, encounters, events, ImmutableDictionary<UnitDefId, UnitDefinition>.Empty, acts, Seeds(ShapeSeeds));

    private static ImmutableArray<ulong> Seeds(int count) => [.. Enumerable.Range(1, count).Select(static seed => (ulong)seed)];

    private static EncounterDefinition Skirmish(string id) => new(new EncounterDefId(id), id, [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish);

    private static EncounterDefinition Elite(string id) => new(new EncounterDefId(id), id, [], BattlefieldLayout.Standard7x6, EncounterTier.Elite);

    private static EncounterDefinition Boss(string id) => new(new EncounterDefId(id), id, [], BattlefieldLayout.Standard7x6, EncounterTier.Boss);

    private static AnomalyEventDefinition Event(string id) => new(new AnomalyEventDefId(id), id, id, []);
}
