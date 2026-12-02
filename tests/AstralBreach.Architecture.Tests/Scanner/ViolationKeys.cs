using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>The sorted baseline keys of violations, for comparing a rule's result with what a test expects.</summary>
internal static class ViolationKeys
{
    public static List<string> Of(IEnumerable<Violation> violations) => [.. violations.Select(v => v.Key).Order(StringComparer.Ordinal)];
}
