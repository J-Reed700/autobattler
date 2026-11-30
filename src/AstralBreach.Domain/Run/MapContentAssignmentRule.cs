using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces that every battle node names the encounter it starts and every shrine the event it opens. A node without
/// one would only fail once the player selected it, leaving a run that can't go on.
/// </summary>
public sealed class MapContentAssignmentRule : IActMapRule
{
    public string Name => "MapContentAssignment";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        foreach (MapNode node in map.Nodes)
        {
            if (MapNodePhases.Entered(node.NodeType) == RunPhase.InBattle && node.EncounterId is null)
            {
                violations.Add(new ActMapRuleViolation(Name, $"{node.NodeType} node {node.Id} has no encounter."));
            }

            if (node.NodeType == MapNodeType.AnomalyShrine && node.EventId is null)
            {
                violations.Add(new ActMapRuleViolation(Name, $"{node.NodeType} node {node.Id} has no event."));
            }
        }
    }
}
