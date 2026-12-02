namespace AstralBreach.Domain.Content;

/// <summary>
/// The rule one breach depth adds to the depth before it: the depth's title, the summary shown for the rule, and
/// the modifiers it changes.
/// </summary>
internal sealed record BreachDepthRule(
    string Title,
    string Summary,
    Func<BreachDepthModifiers, BreachDepthModifiers> Change)
{
    /// <summary>The depth after <paramref name="previous"/>, which runs under <paramref name="activeRuleSummaries"/>.</summary>
    public BreachDepthModifiers ApplyTo(BreachDepthModifiers previous, IReadOnlyList<string> activeRuleSummaries) =>
        Change(previous) with
        {
            Depth = previous.Depth + 1,
            Title = Title,
            ActiveRuleSummaries = activeRuleSummaries
        };
}
