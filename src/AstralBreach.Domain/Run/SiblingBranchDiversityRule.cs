using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Prevents any branching node with >=2 children from offering only identical special-node choices
/// (excluding fixed milestone floors such as Pre-Boss ForgeCamp).
/// </summary>
public sealed class SiblingBranchDiversityRule : IActMapRule
{
    public string Name => "SiblingBranchDiversity";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        int lastCheckedFloor = RunActs.IsMythicBreach(map.ActNumber)
            ? ActMapLayout.MythicVanguardFloor - 1
            : RunActs.IsVoidDimension(map.ActNumber)
                ? ActMapLayout.VoidVanguardFloor - 1
                : ActMapLayout.PreBossForgeFloor - 1;
        foreach (MapNode parent in map.Nodes)
        {
            if (parent.NextNodeIds.Count >= 2 && parent.Placement.Floor < lastCheckedFloor)
            {
                CheckBranch(map, parent, violations);
            }
        }
    }

    /// <summary>Links to nodes the map lacks are left out, and fewer than two nodes left offer no choice.</summary>
    private void CheckBranch(ActMap map, MapNode parent, List<ActMapRuleViolation> violations)
    {
        List<MapNode> children = [.. parent.NextNodeIds.Select(map.TryGetNode).OfType<MapNode>()];
        if (children.Count < 2)
        {
            return;
        }

        MapNodeType firstType = children[0].NodeType;
        if (ActMapNodeClassification.IsSpecial(firstType) && children.All(child => child.NodeType == firstType))
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"Node {parent.Id} on floor {parent.Placement.Floor} branches into {children.Count} identical {firstType} nodes."));
        }
    }
}
