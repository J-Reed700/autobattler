using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle;

/// <summary>Runs started through the Application API, as the game starts them, with their saves kept in memory.</summary>
internal static class TestRuns
{
    /// <summary>A new tactical clash run of Solarius on <paramref name="catalog"/>'s content, standing on its first star chart.</summary>
    public static RunSession Start(IContentCatalog catalog) => Start(catalog, new InMemoryRunRepository());

    /// <summary>
    /// The run <see cref="Start(IContentCatalog)"/> starts, in the battle of the first room on its star chart's first
    /// floor that holds one: its opening command phase.
    /// </summary>
    public static RunSession InBattle(IContentCatalog catalog)
    {
        RunSession run = Start(catalog);
        MapNodeSnapshot room = run.GetSnapshot().Map.Nodes.First(node => node.Placement.Floor == 0 && node.EncounterId is not null);
        RunOperationResult entered = run.SelectMapNode(room.Id);
        return entered.Succeeded ? run : throw new InvalidOperationException($"The run didn't enter its first battle: {entered.Error}");
    }

    /// <summary>
    /// The run <see cref="Start(IContentCatalog)"/> starts, saved and resumed as if the player had just won the first
    /// skirmish of its star chart: it stands at that battle's reward, which offers <paramref name="spoils"/> and a draft
    /// of <paramref name="cards"/>.
    /// </summary>
    public static RunSession AtReward(IContentCatalog catalog, MajorSpoils spoils, IReadOnlyList<CardDefId> cards)
    {
        var store = new InMemoryRunRepository();
        _ = Start(catalog, store);
        SavedRun saved = store.Latest;
        MapNode room = saved.Map.Nodes.First(node => node.NodeType == MapNodeType.Skirmish);
        var reward = new BattleRewardState(
            SalvageReward: 10,
            new CardDraft(cards, UpgradeLevels: [.. cards.Select(_ => 0)], Claimed: false),
            spoils,
            CosmeticReward: null);
        RunPositionMemento position = saved.Memento.Position with
        {
            CurrentNodeId = room.Id,
            VisitedNodeIds = RouteTo(saved.Map, room),
            Phase = RunPhase.BattleReward,
            Room = saved.Memento.Position.Room with { PendingReward = reward },
        };
        store.Save(saved with { Memento = saved.Memento with { Position = position } });

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(catalog, new BattleFactory(catalog), store, MetaProgression.Unsaved(catalog));
        return resumed.Value ?? throw new InvalidOperationException($"The run at its reward didn't resume: {resumed.Status} {resumed.Diagnostic}");
    }

    private static RunSession Start(IContentCatalog catalog, IRunRepository store) => RunSession.StartNewRun(
        new NewRunRequest(new CommanderDefId("solarius"), BattleModeKind.TacticalClash, Seed: 7, BreachDepth: 0),
        catalog,
        new BattleFactory(catalog),
        store);

    // A route to room: one node a floor from floor 0, each linking to the next.
    private static List<MapNodeId> RouteTo(ActMap map, MapNode room)
    {
        var route = new List<MapNodeId> { room.Id };
        for (MapNode node = room; node.Placement.Floor > 0;)
        {
            node = map.Nodes.First(parent => parent.NextNodeIds.Contains(node.Id));
            route.Insert(0, node.Id);
        }

        return route;
    }
}
