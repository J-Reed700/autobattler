using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>
/// Looks for a seed whose run can be played from start to finish along a route that enters every kind of room the
/// <see cref="RouteWalker"/> plays, so a test of the whole run has such a run to play.
/// </summary>
internal sealed class FullRunSeedSearch
{
    private const ulong FirstSeed = 1;
    private const ulong SeedLimit = 200;

    private readonly IContentCatalog _catalog;
    private readonly BattleFactory _battleFactory;
    private readonly RouteWalker _walker;
    private readonly ActMapGenerator _mapGenerator = new(ActMapRuleValidator.ForPlayableMaps());

    public FullRunSeedSearch(IContentCatalog catalog, BattleFactory battleFactory)
    {
        _catalog = catalog;
        _battleFactory = battleFactory;
        _walker = new RouteWalker(catalog);
    }

    /// <exception cref="InvalidOperationException">No seed below the search limit has such a run.</exception>
    public FullRunPlan Find()
    {
        IReadOnlyList<EncounterDefinition> encounters = [.. _catalog.Encounters.Values.OrderBy(static e => e.Id.Value, StringComparer.Ordinal)];
        IReadOnlyList<AnomalyEventDefinition> events = [.. _catalog.AnomalyEvents.Values.OrderBy(static e => e.Id.Value, StringComparer.Ordinal)];

        for (ulong seed = FirstSeed; seed < SeedLimit; seed++)
        {
            ActMap firstAct = _mapGenerator.Generate(1, seed, encounters, events, _catalog.Units);
            List<MapNodeId> path = RoutePlanner.FindPathVisitingNodeTypes(firstAct);
            if (path.Count > 0 && PlaysThroughEveryKindOfRoomToTheEnd(seed, path))
            {
                return new FullRunPlan(seed, path);
            }
        }

        throw new InvalidOperationException("Failed to locate a deterministic seed covering all node types through terminal phase.");
    }

    private bool PlaysThroughEveryKindOfRoomToTheEnd(ulong seed, List<MapNodeId> firstActPath)
    {
        RunSession probe = RunSession.StartNewRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, seed, BreachDepth: 0),
            _catalog,
            _battleFactory,
            new InMemoryRunRepository(),
            _mapGenerator,
            TestHelpers.RunStamp);

        var visits = new RunVisits();
        _walker.WalkWholeRun(probe, firstActPath, visits);

        return visits.CoversEveryKind && probe.GetSnapshot().Phase is RunPhase.Victory or RunPhase.Defeat;
    }
}
