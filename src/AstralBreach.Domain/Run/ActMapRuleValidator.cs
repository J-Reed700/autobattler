namespace AstralBreach.Domain.Run;

/// <summary>
/// Validates an <see cref="ActMap"/> against a configured set of <see cref="IActMapRule"/> invariants.
/// </summary>
public sealed class ActMapRuleValidator
{
    private readonly IReadOnlyList<IActMapRule> _rules;

    public ActMapRuleValidator(IReadOnlyList<IActMapRule>? rules = null)
    {
        _rules = rules ?? CreateDefaultRules();
    }

    public static IReadOnlyList<IActMapRule> CreateDefaultRules() =>
    [
        new TopologicalIntegrityRule(),
        new FloorRoleConstraintRule(),
        new NoConsecutiveSpecialNodesRule(),
        new SiblingBranchDiversityRule(),
        new ActDensityBudgetRule(),
        new PathPacingConstraintRule()
    ];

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
