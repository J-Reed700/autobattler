namespace AstralBreach.Domain.Content;

/// <summary>
/// The rule one breach depth adds to the depth before it: which rule it is and the modifiers it
/// changes.
/// </summary>
internal sealed record BreachDepthRule(
    BreachDepthRuleKind Kind,
    int ScoreMultiplierPercent,
    Func<BreachDepthModifiers, BreachDepthModifiers> Change)
{
    /// <summary>The depth after <paramref name="previous"/>, which runs under <paramref name="activeRules"/>.</summary>
    public BreachDepthModifiers ApplyTo(BreachDepthModifiers previous, IReadOnlyList<BreachDepthRuleKind> activeRules) =>
        Change(previous) with
        {
            Depth = previous.Depth + 1,
            ScoreMultiplierPercent = ScoreMultiplierPercent,
            ActiveRules = activeRules
        };
}
