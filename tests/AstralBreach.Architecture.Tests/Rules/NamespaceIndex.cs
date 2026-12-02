using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Declared namespaces and the top-level types in each, used to decide which namespace a dotted name in
/// code refers to.
/// </summary>
internal sealed class NamespaceIndex
{
    private readonly HashSet<string> _namespaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _typesByNamespace = new(StringComparer.Ordinal);

    public NamespaceIndex(IEnumerable<ParsedSourceFile> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        foreach (ParsedSourceFile file in files)
        {
            foreach (string ns in file.Namespaces)
            {
                _namespaces.Add(ns);
            }

            foreach (TypeDeclaration type in file.TopLevelTypes)
            {
                TypesIn(type.Namespace).Add(type.Name);
            }
        }
    }

    public IReadOnlyCollection<string> Namespaces => _namespaces;

    public bool DeclaresType(string ns, string typeName) =>
        _typesByNamespace.TryGetValue(ns, out HashSet<string>? types) && types.Contains(typeName);

    /// <summary>The longest declared namespace that <paramref name="dottedName"/> starts with (on a segment boundary).</summary>
    public string? ResolveAbsolute(string dottedName)
    {
        ArgumentNullException.ThrowIfNull(dottedName);
        string? best = null;
        foreach (string ns in _namespaces)
        {
            if (IsSameOrChild(dottedName, ns) && (best is null || ns.Length > best.Length))
            {
                best = ns;
            }
        }

        return best;
    }

    /// <summary>
    /// The namespace a dotted chain written in code refers to, or null for ordinary member accesses.
    /// <list type="bullet">
    /// <item><c>AstralBreach.*</c> and <c>global::</c> names are absolute.</item>
    /// <item>Otherwise the chain may be partially qualified relative to an enclosing namespace of the file
    /// (<c>Run.RunAggregate</c> inside <c>AstralBreach.Domain.Battle</c>). To avoid reading a property
    /// access such as <c>Deck.Draw()</c> as the <c>Deck</c> namespace, a relative chain only counts when the
    /// segment after the namespace is a type declared in it. Innermost enclosing namespace wins, as in C#.</item>
    /// </list>
    /// </summary>
    public string? ResolveInCode(string chain, string fileNamespace)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(fileNamespace);
        if (chain.StartsWith("AstralBreach.", StringComparison.Ordinal))
        {
            return ResolveAbsolute(chain);
        }

        for (string enclosing = fileNamespace; enclosing.Length > 0; enclosing = Parent(enclosing))
        {
            string full = $"{enclosing}.{chain}";
            string? resolved = ResolveAbsolute(full);
            if (resolved is null || resolved.Length <= enclosing.Length)
            {
                continue;
            }

            string[] rest = full[(resolved.Length + 1)..].Split('.');
            if (rest.Length > 0 && DeclaresType(resolved, rest[0]))
            {
                return resolved;
            }
        }

        return null;
    }

    public static bool IsSameOrChild(string name, string ns) =>
        name.Length == ns.Length
            ? string.Equals(name, ns, StringComparison.Ordinal)
            : name.Length > ns.Length && name[ns.Length] == '.' && name.StartsWith(ns, StringComparison.Ordinal);

    public static string Parent(string ns)
    {
        int dot = ns.LastIndexOf('.');
        return dot < 0 ? string.Empty : ns[..dot];
    }

    private HashSet<string> TypesIn(string ns)
    {
        if (!_typesByNamespace.TryGetValue(ns, out HashSet<string>? types))
        {
            types = new HashSet<string>(StringComparer.Ordinal);
            _typesByNamespace[ns] = types;
        }

        return types;
    }
}
