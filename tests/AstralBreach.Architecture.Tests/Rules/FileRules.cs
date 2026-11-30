using System.Globalization;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>File length, "one top-level type per file, named after it" and "folder = namespace".</summary>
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

    /// <summary>
    /// All of a file's code lives in one namespace, its project's root namespace followed by one segment per
    /// folder below the project. A file with none, with two, or with another one is a violation, and so is one
    /// that has a type or top-level statements outside the namespace (they land in the global namespace).
    /// </summary>
    public static IEnumerable<Violation> FolderNamespace(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.Files)
        {
            string expected = tree.ProjectOf(file).ExpectedNamespace(file.RelativePath);
            string[] problems = [.. NamespaceProblems(file, expected)];
            if (problems.Length > 0)
            {
                yield return new Violation(
                    RuleNames.FolderNamespace,
                    file.RelativePath,
                    "(namespace)",
                    $"{string.Join("; ", problems)}; its folder requires {expected}");
            }
        }
    }

    /// <summary>
    /// What is wrong with the namespaces of <paramref name="file"/>. Types are checked only once the declared
    /// namespace is right, since a wrong declaration already puts them all in the wrong place.
    /// </summary>
    private static IEnumerable<string> NamespaceProblems(ParsedSourceFile file, string expected)
    {
        if (file.Namespaces is [var only] && string.Equals(only, expected, StringComparison.Ordinal))
        {
            if (file.TopLevelTypes.Any(t => !string.Equals(t.Namespace, expected, StringComparison.Ordinal)))
            {
                yield return "has a type outside its namespace, in the global namespace";
            }
        }
        else
        {
            yield return file.Namespaces.Count == 0 ? "declares no namespace" : $"declares {string.Join(" and ", file.Namespaces)}";
        }

        if (file.HasTopLevelStatements)
        {
            yield return "has top-level statements, which belong to the global namespace";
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
