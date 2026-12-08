using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Runs standing at a forge camp, and forge camps rolled from the run's assets, for the forge's ascension tests. The
/// starter deck is [0..3 Units, 4..7 Orders, 8..11 Banners].
/// </summary>
internal static class ForgeCampFixture
{
    public static readonly ItemDefId GearItemId = RestoreContent.Item;

    public static RelicDefId ExtraRelicId =>
        RestoreContent.For(RestoreFixture.Map).Relics.Keys.First(id => id != RestoreContent.StartingRelic);

    /// <summary>The memento with a card upgraded, a gained relic, and an item in the stash and on the commander.</summary>
    public static RunMemento WithRichLoadout(RunMemento memento)
    {
        RunDeck upgradedDeck = memento.Deck.Replacing(memento.Deck.Cards[4] with { UpgradeLevel = CardUpgradeLevel.Upgraded });
        RunLoadout loaded = new(
            [.. memento.Loadout.Relics, ExtraRelicId],
            [GearItemId],
            [GearItemId]);
        return memento with { Deck = upgradedDeck, Loadout = loaded };
    }

    /// <summary>A run in the forge camp whose rich loadout is <paramref name="arrange"/>d, offering exactly <paramref name="tributes"/>.</summary>
    public static RunAggregate AtForgeWith(
        IReadOnlyList<ForgeAscensionTributeKind> tributes,
        Func<RunMemento, RunMemento> arrange) => RestoreFixture.Restore(
            arrange(RestoreFixture.AtForge()).WithRoom(room => room with { Stops = room.Stops with { Forge = ForgeCamps.Offering([.. tributes]) } }),
            RestoreFixture.Map);

    /// <summary>The offer for the first tribute the fixture was asked to offer: any it adds to reach the fewest a camp offers follow it.</summary>
    public static ForgeAscensionOffer FirstOffer(this RunAggregate run) => run.OpenForgeAscensionOffers()[0];

    public static RunAggregate AtForgeWithTribute(
        ForgeAscensionTributeKind tribute,
        int salvage,
        int? currentHp = null,
        Func<RunDeck, RunDeck>? deckTransform = null) =>
        AtForgeWithTributes([tribute], salvage, currentHp, deckTransform);

    public static RunAggregate AtForgeWithTributes(
        IReadOnlyList<ForgeAscensionTributeKind> tributes,
        int salvage,
        int? currentHp = null,
        Func<RunDeck, RunDeck>? deckTransform = null) => AtForgeWith(
            tributes,
            memento =>
            {
                RunMemento rich = WithRichLoadout(memento);
                return rich with
                {
                    Deck = deckTransform is null ? rich.Deck : deckTransform(rich.Deck),
                    Resources = rich.Resources with { Salvage = salvage, CurrentHp = currentHp ?? rich.Resources.CurrentHp }
                };
            });

    /// <summary>The tributes the forge camp on the map offers a run holding <paramref name="beforeTheForge"/>, at the run's step <paramref name="step"/>.</summary>
    public static IReadOnlyList<ForgeAscensionTributeKind> RolledAt(RunMemento beforeTheForge, int step)
    {
        MapNode forgeNode = RestoreFixture.NodeOf(MapNodeType.ForgeCamp);
        List<MapNodeId> prefixPath = PathToParentOf(RestoreFixture.Map, forgeNode);
        RunMemento ready = beforeTheForge with
        {
            Progress = beforeTheForge.Progress with { StepCounter = step },
            Position = beforeTheForge.Position with
            {
                CurrentNodeId = prefixPath.Count > 0 ? prefixPath[^1] : null,
                VisitedNodeIds = prefixPath,
                Phase = RunPhase.MapNavigation,
                Room = new RunRoomMemento(null, null, null, null, new RunRoomStops(Shop: null, Vault: null, Armory: null, Forge: null))
            }
        };
        RunAggregate run = RestoreFixture.Restore(ready, RestoreFixture.Map);
        Assert.Equal(RunOperationError.None, run.SelectNode(forgeNode.Id));
        return run.ActiveForge!.AscensionTributes;
    }

    /// <summary>Every tribute any of <paramref name="steps"/> steps' forge camps offers a run holding <paramref name="beforeTheForge"/>.</summary>
    public static IReadOnlySet<ForgeAscensionTributeKind> OfferedAcross(RunMemento beforeTheForge, int steps)
    {
        var offered = new HashSet<ForgeAscensionTributeKind>();
        for (int step = 0; step < steps; step++)
        {
            offered.UnionWith(RolledAt(beforeTheForge, step));
        }

        return offered;
    }

    private static List<MapNodeId> PathToParentOf(ActMap map, MapNode target)
    {
        var path = new List<MapNodeId>();
        MapNode current = target;
        while (current.Placement.Floor > 0)
        {
            MapNode parent = map.Nodes.First(n => n.NextNodeIds.Contains(current.Id));
            path.Add(parent.Id);
            current = parent;
        }

        path.Reverse();
        return path;
    }
}
