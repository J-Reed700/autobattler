using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Which nodes a map may hold: a node of every type the game defines leads to a room, so none is reported for its type
/// (a type that leads to no room is in <see cref="Restore.RunMapRulesTests"/>).
/// </summary>
public sealed class MapContentAssignmentRuleTests
{
    public static TheoryData<MapNodeType> NodeTypes() => new(Enum.GetValues<MapNodeType>());

    [Theory]
    [MemberData(nameof(NodeTypes))]
    public void ANodeOfEveryTypeTheGameDefinesLeadsToARoom(MapNodeType nodeType)
    {
        var node = new MapNode(new MapNodeId(1), new MapNodePlacement(0, 0), nodeType, new EncounterDefId("enc_any"), new AnomalyEventDefId("evt_any"), []);
        var violations = new List<ActMapRuleViolation>();

        new MapContentAssignmentRule().Validate(new ActMap(1, 1, 1, [node], node.Id), violations);

        Assert.Empty(violations);
    }
}
