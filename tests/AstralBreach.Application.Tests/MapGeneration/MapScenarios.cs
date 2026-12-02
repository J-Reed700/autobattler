using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>
/// What the map golden generates from. First the game's content, in the order a run hands it to the generator, on
/// enough seeds to take every branch of the generator that content can reach. Then content shapes the game never ships,
/// each taking a branch the game's content can't: a missing tier, a pool of one, no encounters or no events at all. The
/// shapes' encounters belong to Act 1, so in Acts 2 and 3 the generator falls back to every encounter; but the last
/// shape gives Act 1 a single encounter of its own and Act 2 the rest, so Act 1 draws from that one alone.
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
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        yield return new MapScenario(
            "game content",
            ContentOrder.ById(catalog.Encounters.Values, static encounter => encounter.Id.Value),
            ContentOrder.ById(catalog.AnomalyEvents.Values, static anomalyEvent => anomalyEvent.Id.Value),
            [.. RunSeeds, .. Seeds(GameContentSeeds), .. RareBranchSeeds]);

        IReadOnlyList<AnomalyEventDefinition> events = [Event("event_a"), Event("event_b")];
        yield return Shape("no skirmish tier", [Elite("e1"), Elite("e2"), Boss("b1")], events);
        yield return Shape("no elite tier", [Skirmish("s1"), Skirmish("s2"), Boss("b1")], events);
        yield return Shape("no boss tier", [Skirmish("s1"), Elite("e1"), Skirmish("s2")], events);
        yield return Shape(
            "boss flag on an elite, boss tier without the flag",
            [Skirmish("s1"), Skirmish("s2"), Elite("e1") with { IsBossEncounter = true }, Boss("b1") with { IsBossEncounter = false }],
            events);
        yield return Shape("one encounter a tier", [Skirmish("s1"), Elite("e1"), Boss("b1")], [Event("event_a")]);
        yield return Shape("no encounters", [], events);
        yield return Shape("no events", [Skirmish("s1"), Skirmish("s2"), Elite("e1"), Boss("b1")], []);
        yield return Shape(
            "an act with one encounter of its own",
            [Skirmish("s1"), Skirmish("s2") with { ActNumber = 2 }, Elite("e2") with { ActNumber = 2 }, Boss("b2") with { ActNumber = 2 }],
            events);
    }

    private static MapScenario Shape(
        string name,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events) =>
        new(name, encounters, events, Seeds(ShapeSeeds));

    private static ImmutableArray<ulong> Seeds(int count) => [.. Enumerable.Range(1, count).Select(static seed => (ulong)seed)];

    private static EncounterDefinition Skirmish(string id) => new(new EncounterDefId(id), id, false, [], EncounterTier.Skirmish);

    private static EncounterDefinition Elite(string id) => new(new EncounterDefId(id), id, false, [], EncounterTier.Elite);

    private static EncounterDefinition Boss(string id) => new(new EncounterDefId(id), id, true, [], EncounterTier.Boss);

    private static AnomalyEventDefinition Event(string id) => new(new AnomalyEventDefId(id), id, id, []);
}
