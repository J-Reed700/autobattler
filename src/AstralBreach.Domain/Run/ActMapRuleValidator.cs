namespace AstralBreach.Domain.Run;

/// <summary>
/// Validates an <see cref="ActMap"/> against a configured set of <see cref="IActMapRule"/> invariants.
/// </summary>
public sealed class ActMapRuleValidator
{
    private readonly IReadOnlyList<IActMapRule> _rules;

    public ActMapRuleValidator(IReadOnlyList<IActMapRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules;
    }

    /// <summary>
    /// The rules every map a run is played on keeps: <see cref="MapGeneration.ActMapGenerator"/> only returns a map that passes them,
    /// and a saved run's map must still pass them to be restored.
    /// </summary>
    public static ActMapRuleValidator ForPlayableMaps() => new(
    [
        new TopologicalIntegrityRule(),
        new MapNodePlacementRule(),
        new FloorRoleConstraintRule(),
        new NoConsecutiveSpecialNodesRule(),
        new SiblingBranchDiversityRule(),
        new ActDensityBudgetRule(),
        new PathPacingConstraintRule(),
        new MapContentAssignmentRule()
    ]);

    public ActMapValidationResult Validate(ActMap map)
    {
        ArgumentNullException.ThrowIfNull(map);

        var violations = new List<ActMapRuleViolation>();
        for (int i = 0; i < _rules.Count; i++)
        {
            _rules[i].Validate(map, violations);
        }

        return new ActMapValidationResult(violations.Count == 0, violations);
    }
}
