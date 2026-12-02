using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Rules about namespace names themselves rather than where a file sits.</summary>
internal static class NamespaceRules
{
    /// <summary>
    /// No namespace segment below a project's root namespace may equal the name of a type the project declares.
    /// Such a namespace hides the type inside its parent namespace, so a name that means the type there
    /// resolves to the namespace instead. Nested types count too: inside their container, the nested type hides
    /// the namespace of the same name. The comparison is case-sensitive, as C# names are, and another
    /// project's types do not count.
    /// <para>
    /// One violation per clashing namespace prefix: a type <c>Battle</c> next to <c>Root.Battle.Modes</c> and
    /// <c>Root.Battle.Scaling</c> is one clash, <c>Root.Battle</c>.
    /// </para>
    /// </summary>
    public static IEnumerable<Violation> NamespaceTypeNames(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (IGrouping<ProjectRoot, ParsedSourceFile> project in tree.Files.GroupBy(tree.ProjectOf))
        {
            ILookup<string, string> declaredIn = project
                .SelectMany(f => f.Types.Select(t => (t.Name, f.RelativePath)))
                .Distinct()
                .ToLookup(t => t.Name, t => t.RelativePath, StringComparer.Ordinal);
            foreach (string prefix in NamespacePrefixes(project, project.Key.RootNamespace).Order(StringComparer.Ordinal))
            {
                string segment = prefix[(prefix.LastIndexOf('.') + 1)..];
                if (declaredIn.Contains(segment))
                {
                    string files = string.Join(", ", declaredIn[segment].Order(StringComparer.Ordinal));
                    yield return new Violation(
                        RuleNames.NamespaceTypeName,
                        project.Key.Directory,
                        $"{prefix} = {segment}",
                        $"namespace {prefix} has the same name as type {segment}, declared in {files}; rename one");
                }
            }
        }
    }

    /// <summary>
    /// Every namespace below <paramref name="root"/> that a declared namespace passes through, each once. A
    /// namespace outside the root is the folder rule's concern, so it has none.
    /// </summary>
    private static HashSet<string> NamespacePrefixes(IEnumerable<ParsedSourceFile> files, string root)
    {
        HashSet<string> prefixes = new(StringComparer.Ordinal);
        foreach (string ns in files.SelectMany(f => f.Namespaces).Where(n => n.Length > root.Length && NamespaceIndex.IsSameOrChild(n, root)))
        {
            for (int dot = ns.IndexOf('.', root.Length + 1); dot >= 0; dot = ns.IndexOf('.', dot + 1))
            {
                prefixes.Add(ns[..dot]);
            }

            prefixes.Add(ns);
        }

        return prefixes;
    }
}
