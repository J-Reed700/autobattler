using System.Globalization;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>File length and "one top-level type per file, named after it".</summary>
internal static class FileRules
{
    public static IEnumerable<Violation> FileLength(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return tree.Files
            .Where(f => f.LineCount > ArchitectureLimits.MaxFileLines)
            .Select(f => new Violation(
                RuleNames.FileLength,
                f.RelativePath,
                "(file)",
                string.Create(CultureInfo.InvariantCulture, $"{f.LineCount} lines (max {ArchitectureLimits.MaxFileLines})"),
                Measure: f.LineCount));
    }

    /// <summary>
    /// The first top-level type named after the file is the file's type; every other top-level type is a
    /// violation keyed by its own name. So a file with three types named after the first yields two
    /// entries, and a file with one misnamed type yields one. Partial declarations of one type within a
    /// file count once, while <c>Foo</c> and <c>Foo&lt;T&gt;</c> are different types. A type lives in one
    /// file: a <c>partial</c> type declared in several files is reported in each file not named after it
    /// as a partial type split across files.
    /// <para>
    /// A generic type may live in <c>Result.cs</c>, in StyleCop's SA1649 form <c>Result{T}.cs</c> /
    /// <c>Map{TKey,TValue}.cs</c> (shell-friendly, and lets <c>Result&lt;T&gt;</c> and a non-generic
    /// <c>Result</c> companion have separate files), or in the metadata form <c>Result`1.cs</c>.
    /// </para>
    /// A file with no type at all is a violation unless it holds top-level statements (a program entry point).
    /// </summary>
    public static IEnumerable<Violation> TypesPerFile(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ILookup<string, string> partialFiles = PartialDeclarationFiles(tree);
        foreach (ParsedSourceFile file in tree.Files)
        {
            List<TypeDeclaration> types = [.. file.TopLevelTypes.DistinctBy(t => t.DisplayName)];
            if (types.Count == 0 && !file.HasTopLevelStatements)
            {
                yield return new Violation(RuleNames.TypesPerFile, file.RelativePath, "(no type)", "file declares no type");
                continue;
            }

            TypeDeclaration? primary = types.FirstOrDefault(t => MatchesFileName(t, file.FileStem));
            foreach (TypeDeclaration type in types.Where(t => !ReferenceEquals(t, primary)))
            {
                string[] otherFiles = [.. partialFiles[TypeIdentity(type)].Where(p => p != file.RelativePath)];
                string detail = TypesPerFileDetail(type, file, types.Count, otherFiles);
                yield return new Violation(RuleNames.TypesPerFile, file.RelativePath, type.DisplayName, detail, type.Line);
            }
        }
    }

    private static string TypesPerFileDetail(TypeDeclaration type, ParsedSourceFile file, int typeCount, string[] otherFiles)
    {
        if (type.IsPartial && otherFiles.Length > 0)
        {
            return $"partial type split across files: {type.Kind} {type.Name} is also declared in {string.Join(", ", otherFiles)}";
        }

        return typeCount == 1
            ? $"{type.Kind} {type.Name} does not match file name {file.FileStem}.cs"
            : string.Create(CultureInfo.InvariantCulture, $"{type.Kind} {type.Name} is one of {typeCount} top-level types; move it to {type.Name}.cs");
    }

    /// <summary>Files declaring each top-level partial type, keyed by <see cref="TypeIdentity"/>.</summary>
    private static ILookup<string, string> PartialDeclarationFiles(SourceTree tree) =>
        tree.Files
            .SelectMany(f => f.TopLevelTypes.Where(t => t.IsPartial).Select(t => (Type: TypeIdentity(t), f.RelativePath)))
            .Distinct()
            .ToLookup(x => x.Type, x => x.RelativePath, StringComparer.Ordinal);

    private static string TypeIdentity(TypeDeclaration type) => $"{type.Namespace}.{type.DisplayName}";

    private static bool MatchesFileName(TypeDeclaration type, string stem) =>
        string.Equals(stem, type.Name, StringComparison.Ordinal) ||
        string.Equals(stem, type.DisplayName, StringComparison.Ordinal) ||
        string.Equals(stem.Replace(" ", string.Empty, StringComparison.Ordinal), type.BraceName, StringComparison.Ordinal);
}
