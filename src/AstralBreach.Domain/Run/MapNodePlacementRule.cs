namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces that every node sits on one of the Act's <see cref="ActMapGenerator.DefaultTotalFloors"/> floors and
/// <see cref="ActMapGenerator.DefaultLanesPerFloor"/> lanes, and strays from that place by no more than
/// <see cref="MapNodeJitter"/> allows, so the map draws inside its frame.
/// </summary>
public sealed class MapNodePlacementRule : IActMapRule
{
    public string Name => "MapNodePlacement";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        if (map.LanesPerFloor != ActMapGenerator.DefaultLanesPerFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Act map must have {ActMapGenerator.DefaultLanesPerFloor} lanes per floor, found {map.LanesPerFloor}."));
        }

        foreach (MapNode node in map.Nodes)
        {
            ValidatePlace(node, violations);
            ValidateStray(node, violations);
        }
    }

    private void ValidatePlace(MapNode node, List<ActMapRuleViolation> violations)
    {
        if (node.Floor is < 0 or >= ActMapGenerator.DefaultTotalFloors)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} is on floor {node.Floor}; an Act's floors are 0 to {ActMapGenerator.DefaultTotalFloors - 1}."));
        }

        if (node.Lane is < 0 or >= ActMapGenerator.DefaultLanesPerFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} is in lane {node.Lane}; a floor's lanes are 0 to {ActMapGenerator.DefaultLanesPerFloor - 1}."));
        }
    }

    private void ValidateStray(MapNode node, List<ActMapRuleViolation> violations)
    {
        if (Math.Abs(node.JitterX) > MapNodeJitter.MaxX)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} strays {node.JitterX} from its lane; a node strays at most {MapNodeJitter.MaxX}."));
        }

        if (Math.Abs(node.JitterY) > MapNodeJitter.MaxY)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} strays {node.JitterY} from its floor; a node strays at most {MapNodeJitter.MaxY}."));
        }
    }
}
