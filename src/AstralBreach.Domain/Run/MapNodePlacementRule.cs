namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces that every node sits on one of the Act's <see cref="ActMapLayout.TotalFloors"/> floors and
/// <see cref="ActMapLayout.LanesPerFloor"/> lanes, and strays from that place by no more than
/// <see cref="MapNodeJitter"/> allows, so the map draws inside its frame.
/// </summary>
public sealed class MapNodePlacementRule : IActMapRule
{
    public string Name => "MapNodePlacement";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        if (!RunActs.IsAct(map.ActNumber))
        {
            violations.Add(new ActMapRuleViolation(Name, $"Act map is for Act {map.ActNumber}; {RunActs.PlayedRange}."));
            return;
        }

        ActMapSpec spec = ActMapLayout.ForAct(map.ActNumber);
        if (map.LanesPerFloor != spec.LanesPerFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Act map must have {spec.LanesPerFloor} lanes per floor, found {map.LanesPerFloor}."));
        }

        foreach (MapNode node in map.Nodes)
        {
            ValidatePlace(node, spec, violations);
            ValidateStray(node, violations);
        }
    }

    private void ValidatePlace(MapNode node, ActMapSpec spec, List<ActMapRuleViolation> violations)
    {
        if (node.Placement.Floor < 0 || node.Placement.Floor >= spec.TotalFloors)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} is on floor {node.Placement.Floor}; an Act's floors are 0 to {spec.TotalFloors - 1}."));
        }

        if (node.Placement.Lane < 0 || node.Placement.Lane >= spec.LanesPerFloor)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} is in lane {node.Placement.Lane}; a floor's lanes are 0 to {spec.LanesPerFloor - 1}."));
        }
    }

    private void ValidateStray(MapNode node, List<ActMapRuleViolation> violations)
    {
        if (!float.IsFinite(node.Placement.JitterX) || Math.Abs(node.Placement.JitterX) > MapNodeJitter.MaxX)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} strays {node.Placement.JitterX} from its lane; a node strays at most {MapNodeJitter.MaxX}."));
        }

        if (!float.IsFinite(node.Placement.JitterY) || Math.Abs(node.Placement.JitterY) > MapNodeJitter.MaxY)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {node.Id} strays {node.Placement.JitterY} from its floor; a node strays at most {MapNodeJitter.MaxY}."));
        }
    }
}
