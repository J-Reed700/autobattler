namespace AstralBreach.Domain.Run;

/// <summary>
/// Prevents two identical special node types (VoidMarket, ForgeCamp, Elite, AnomalyShrine, ArmoryRelay) along any edge.
/// </summary>
public sealed class NoConsecutiveSpecialNodesRule : IActMapRule
{
    public string Name => "NoConsecutiveSpecialNodes";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode parent = map.Nodes[i];
            if (!ActMapNodeClassification.IsSpecial(parent.NodeType))
            {
                continue;
            }

            for (int c = 0; c < parent.NextNodeIds.Count; c++)
            {
                MapNode? child = map.TryGetNode(parent.NextNodeIds[c]);
                if (child is not null && child.NodeType == parent.NodeType)
                {
                    violations.Add(new ActMapRuleViolation(
                        Name,
                        $"Consecutive {parent.NodeType} nodes along edge {parent.Id} (floor {parent.Placement.Floor}) -> {child.Id} (floor {child.Placement.Floor})."));
                }
            }
        }
    }
}
