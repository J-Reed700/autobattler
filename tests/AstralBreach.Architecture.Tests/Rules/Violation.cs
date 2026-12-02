namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// One rule violation. <see cref="Key"/> (<c>rule | path | member</c>) is what the ratchet baseline
/// matches on; it never contains line numbers or measured values, so unrelated edits do not change it.
/// For size rules the baseline also records <see cref="Measure"/> next to the key as its exact current
/// value, so the violation may not grow and a shrink must be regenerated (see <c>Ratchet.BaselineEntry</c>).
/// <see cref="Detail"/> and <see cref="Line"/> are for humans only.
/// </summary>
/// <param name="Rule">The rule's name, one of <see cref="RuleNames"/>.</param>
/// <param name="Path">Repository-relative file path, or the type/area for non-file rules.</param>
/// <param name="Member">Type, member, namespace or cycle the violation is about.</param>
/// <param name="Detail">What is wrong and how to fix it, shown when the test fails.</param>
/// <param name="Line">1-based line of the offending code, or 0 when the violation has no single line.</param>
/// <param name="Measure">The measured value for size rules (lines, complexity, parameters); 0 otherwise.</param>
internal sealed record Violation(string Rule, string Path, string Member, string Detail, int Line = 0, int Measure = 0)
{
    public string Key => $"{Rule} | {Path} | {Member}";

    /// <summary>Whether the violation is about a path inside <paramref name="root"/>, a repository-relative folder ending in a slash.</summary>
    public bool IsIn(string root) => Path.StartsWith(root, StringComparison.Ordinal);

    public string Location => Line > 0 ? $"{Path}:{Line}" : Path;
}
