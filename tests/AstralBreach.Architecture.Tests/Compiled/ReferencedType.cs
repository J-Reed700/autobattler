using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>An outside type a built assembly references, and the members of it the assembly uses.</summary>
/// <param name="Assembly">
/// The assembly the reference names as the type's home; a nested type takes that of the type it is declared in.
/// Empty for the rare reference that names no other assembly (a type of this assembly's own modules, or one found
/// through its exported types).
/// </param>
/// <param name="Namespace">Its namespace; a nested type takes the namespace of the type it is declared in.</param>
/// <param name="Name">Its name, with <c>+</c> between a nested type and the type it is declared in.</param>
/// <param name="Members">The names of the members the assembly uses on it, in order, each once.</param>
internal sealed record ReferencedType(string Assembly, string Namespace, string Name, ImmutableArray<string> Members)
{
    public string FullName => NamespaceName.FullName(Namespace, Name);

    public static ReferencedType Read(MetadataReader reader, TypeReferenceHandle handle, IEnumerable<string> members)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(members);
        TypeReference type = reader.GetTypeReference(handle);
        ImmutableArray<string> used = [.. members.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
        EntityHandle scope = type.ResolutionScope;
        if (scope.Kind == HandleKind.TypeReference)
        {
            ReferencedType outer = Read(reader, (TypeReferenceHandle)scope, []);
            return new ReferencedType(outer.Assembly, outer.Namespace, NamespaceName.Nested(outer.Name, reader.GetString(type.Name)), used);
        }

        string assembly = scope.Kind == HandleKind.AssemblyReference
            ? reader.GetString(reader.GetAssemblyReference((AssemblyReferenceHandle)scope).Name)
            : "";
        return new ReferencedType(assembly, reader.GetString(type.Namespace), reader.GetString(type.Name), used);
    }

    /// <summary>Whether it is declared in <paramref name="root"/> or a namespace inside it.</summary>
    public bool IsIn(string root) => NamespaceName.IsIn(Namespace, root);

    public override string ToString() => Members.IsEmpty ? FullName : $"{FullName} ({string.Join(", ", Members)})";
}
