using System.Collections.Immutable;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>A map and every message a map rule reports on it, in the order the rule reports them.</summary>
internal sealed record RuleCase(string Name, Func<ActMap> Map, ImmutableArray<string> Messages)
{
    /// <summary>The rule reports exactly <see cref="Messages"/>, each under <paramref name="ruleName"/>.</summary>
    public void AssertReported(IActMapRule rule, string ruleName) =>
        Assert.Equal([.. Messages.Select(message => $"[{ruleName}] {message}")], RuleViolations.Of(rule, Map()));
}
