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

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode parent = map.Nodes[i];
            if (parent.NextNodeIds.Count < 2 || parent.Floor >= ActMapGenerator.PreBossForgeFloor - 1)
            {
                continue;
            }

            MapNodeType? firstSpecialType = null;
            bool allSameSpecial = true;
            int resolvedCount = 0;

            for (int c = 0; c < parent.NextNodeIds.Count; c++)
            {
                MapNode? child = map.TryGetNode(parent.NextNodeIds[c]);
                if (child is null)
                {
                    continue;
                }

                resolvedCount++;
                if (!firstSpecialType.HasValue)
                {
                    if (!ActMapNodeClassification.IsSpecial(child.NodeType))
                    {
                        allSameSpecial = false;
                        break;
                    }

                    firstSpecialType = child.NodeType;
                }
                else if (child.NodeType != firstSpecialType.Value)
                {
                    allSameSpecial = false;
                    break;
                }
            }

            if (resolvedCount >= 2 && allSameSpecial && firstSpecialType.HasValue)
            {
                violations.Add(new ActMapRuleViolation(
                    Name,
                    $"Node {parent.Id} on floor {parent.Floor} branches into {resolvedCount} identical {firstSpecialType.Value} nodes."));
            }
        }
    }
}
