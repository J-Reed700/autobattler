using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>The act maps the run aggregate's tests walk: a room a floor, each linking to the next, and one branching map.</summary>
internal static class TestMaps
{
    /// <summary>A map of Act <paramref name="actNumber"/> with one room of <paramref name="specs"/> a floor; the last is its boss.</summary>
    public static ActMap Linear(
        int actNumber,
        params (MapNodeType Type, EncounterDefId? EncounterId, AnomalyEventDefId? EventId)[] specs)
    {
        var nodes = new List<MapNode>(specs.Length);
        for (int i = 0; i < specs.Length; i++)
        {
            var id = new MapNodeId(i + 1);
            IReadOnlyList<MapNodeId> next = i < specs.Length - 1 ? [new MapNodeId(i + 2)] : [];
            nodes.Add(new MapNode(id, new MapNodePlacement(i, 0), specs[i].Type, specs[i].EncounterId, specs[i].EventId, next));
        }

        return new ActMap(actNumber, specs.Length, 1, nodes, new MapNodeId(specs.Length));
    }

    /// <summary>An Act 1 map with one room of <paramref name="specs"/> a floor; the last is its boss.</summary>
    public static ActMap Linear(params (MapNodeType Type, EncounterDefId? EncounterId, AnomalyEventDefId? EventId)[] specs) =>
        Linear(1, specs);

    /// <summary>A three-act campaign: Act 1 is its boss alone; Act 2 puts a skirmish before its boss, Act 3 an elite.</summary>
    public static ActMap Campaign(int actNumber) => actNumber switch
    {
        1 => Linear(1, (MapNodeType.Boss, new EncounterDefId("enc_boss_1"), null)),
        2 => Linear(2, (MapNodeType.Skirmish, new EncounterDefId("enc_skirmish_2"), null), (MapNodeType.Boss, new EncounterDefId("enc_boss_2"), null)),
        _ => Linear(3, (MapNodeType.Elite, new EncounterDefId("enc_elite_3"), null), (MapNodeType.Boss, new EncounterDefId("enc_boss_3"), null)),
    };

    /// <summary>Seven skirmishes in a row, one a floor.</summary>
    public static ActMap SkirmishRow() => Linear(
        (MapNodeType.Skirmish, new EncounterDefId("e1"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e2"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e3"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e4"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e5"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e6"), null),
        (MapNodeType.Skirmish, new EncounterDefId("e7"), null));

    /// <summary>A skirmish, an elite and the boss, one a floor.</summary>
    public static ActMap SkirmishEliteBoss() => Linear(
        (MapNodeType.Skirmish, new EncounterDefId("enc_skirmish"), null),
        (MapNodeType.Elite, new EncounterDefId("enc_elite"), null),
        (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));

    /// <summary>Two floor-0 skirmishes, each leading to a floor-1 room (an elite, a forge camp) and on to the boss.</summary>
    public static ActMap BranchingFloorZero()
    {
        var n1 = new MapNode(new MapNodeId(1), new MapNodePlacement(0, 0), MapNodeType.Skirmish, new EncounterDefId("enc_1"), null, [new MapNodeId(3)]);
        var n2 = new MapNode(new MapNodeId(2), new MapNodePlacement(0, 1), MapNodeType.Skirmish, new EncounterDefId("enc_2"), null, [new MapNodeId(4)]);
        var n3 = new MapNode(new MapNodeId(3), new MapNodePlacement(1, 0), MapNodeType.Elite, new EncounterDefId("enc_elite"), null, [new MapNodeId(5)]);
        var n4 = new MapNode(new MapNodeId(4), new MapNodePlacement(1, 1), MapNodeType.ForgeCamp, null, null, [new MapNodeId(5)]);
        var n5 = new MapNode(new MapNodeId(5), new MapNodePlacement(2, 0), MapNodeType.Boss, new EncounterDefId("enc_boss"), null, []);
        return new ActMap(1, 3, 2, [n1, n2, n3, n4, n5], new MapNodeId(5));
    }
}
