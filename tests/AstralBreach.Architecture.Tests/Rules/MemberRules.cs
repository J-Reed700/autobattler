using System.Globalization;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Body length, cyclomatic complexity, parameter count and static mutable state.</summary>
internal static class MemberRules
{
    public static IEnumerable<Violation> MethodLength(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return from file in tree.Files
               from body in file.Bodies
               where body.LineCount > ArchitectureLimits.MaxBodyLines
               select new Violation(
                   RuleNames.MethodLength,
                   file.RelativePath,
                   body.Key,
                   Format($"{body.LineCount} lines (max {ArchitectureLimits.MaxBodyLines})"),
                   body.StartLine,
                   body.LineCount);
    }

    public static IEnumerable<Violation> Complexity(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return from file in tree.Files
               from body in file.Bodies
               where body.Complexity > ArchitectureLimits.MaxCyclomaticComplexity
               select new Violation(
                   RuleNames.Complexity,
                   file.RelativePath,
                   body.Key,
                   Format($"complexity {body.Complexity} (max {ArchitectureLimits.MaxCyclomaticComplexity})"),
                   body.StartLine,
                   body.Complexity);
    }

    public static IEnumerable<Violation> ParameterCount(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return from file in tree.Files
               from list in file.ParameterLists
               where list.Count > ArchitectureLimits.MaxParameters
               select new Violation(
                   RuleNames.ParameterCount,
                   file.RelativePath,
                   list.Key,
                   Format($"{list.Count} parameters (max {ArchitectureLimits.MaxParameters})"),
                   list.Owner.Line,
                   list.Count);
    }

    /// <summary>
    /// No static mutable state: non-readonly static fields, static events, static auto-properties with a
    /// setter, and static readonly fields declared as an array or a mutable collection. Lookup tables use
    /// <c>ImmutableArray&lt;T&gt;</c>, <c>FrozenSet&lt;T&gt;</c>/<c>FrozenDictionary</c> or an
    /// <c>IReadOnly*</c> declared type.
    /// </summary>
    public static IEnumerable<Violation> StaticMutableState(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return from file in tree.Files
               from state in file.StaticState
               select new Violation(
                   RuleNames.StaticMutableState,
                   file.RelativePath,
                   state.Key,
                   Describe(state.Kind),
                   state.Line);
    }

    private static string Describe(StaticStateKind kind) => kind switch
    {
        StaticStateKind.MutableField => "static field that is not readonly",
        StaticStateKind.Event => "static event",
        StaticStateKind.MutableAutoProperty => "static auto-property with a setter",
        StaticStateKind.ReadonlyMutableCollection => "static readonly array or mutable collection (use ImmutableArray, Frozen* or IReadOnly*)",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    private static string Format(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
