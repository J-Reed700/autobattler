using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>What a map rule reports, one "[rule] message" line per violation in the order the rule reported them.</summary>
internal static class RuleViolations
{
    public static IReadOnlyList<string> Of(IActMapRule rule, ActMap map)
    {
        var violations = new List<ActMapRuleViolation>();
        rule.Validate(map, violations);
        return Lines(violations);
    }

    public static IReadOnlyList<string> Lines(IEnumerable<ActMapRuleViolation> violations) =>
        [.. violations.Select(static violation => $"[{violation.RuleName}] {violation.Message}")];
}
