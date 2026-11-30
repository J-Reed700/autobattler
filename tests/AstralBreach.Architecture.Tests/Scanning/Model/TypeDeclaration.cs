namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>A class, struct, interface, record, enum or delegate declaration.</summary>
/// <param name="Name">The type's name, without type parameters.</param>
/// <param name="Arity">Number of type parameters.</param>
/// <param name="Kind">The declaring keyword: <c>class</c>, <c>struct</c>, <c>interface</c>, <c>enum</c>,
/// <c>record</c> (also for <c>record class</c> and <c>record struct</c>) or <c>delegate</c>.</param>
/// <param name="Namespace">The enclosing namespace.</param>
/// <param name="ContainerPath">Dotted path of enclosing types, empty for a top-level type.</param>
/// <param name="Line">Line of the type's name.</param>
internal sealed record TypeDeclaration(string Name, int Arity, string Kind, string Namespace, string ContainerPath, int Line)
{
    public bool IsTopLevel => ContainerPath.Length == 0;

    /// <summary>Declared with the <c>partial</c> modifier.</summary>
    public bool IsPartial { get; init; }

    /// <summary>Type parameter names in declaration order (empty for a non-generic type).</summary>
    public IReadOnlyList<string> TypeParameters { get; init; } = [];

    /// <summary>Name with a CLR-style arity suffix (<c>Result`1</c>) so renaming a type parameter keeps keys stable.</summary>
    public string DisplayName => Arity > 0 ? $"{Name}`{Arity}" : Name;

    /// <summary>StyleCop SA1649 file-name form: <c>Result{T}</c>, <c>Map{TKey,TValue}</c>; the plain name if not generic.</summary>
    public string BraceName => TypeParameters.Count > 0 ? $"{Name}{{{string.Join(',', TypeParameters)}}}" : Name;

    public string Path => IsTopLevel ? DisplayName : $"{ContainerPath}.{DisplayName}";
}
