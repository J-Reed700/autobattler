using System.Reflection;
using System.Reflection.Metadata;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>A type compiled into a built assembly.</summary>
/// <param name="Namespace">Its namespace; a nested type takes the namespace of the type it is declared in.</param>
/// <param name="Name">Its name, with <c>+</c> between a nested type and the type it is declared in.</param>
/// <param name="IsComImport">
/// Whether it is marked <c>[ComImport]</c>: an interface or class the runtime implements by calling a native COM
/// object, so a call on it is a native call.
/// </param>
internal sealed record DefinedType(string Namespace, string Name, bool IsComImport)
{
    public string FullName => NamespaceName.FullName(Namespace, Name);

    public static DefinedType Read(MetadataReader reader, TypeDefinitionHandle handle)
    {
        ArgumentNullException.ThrowIfNull(reader);
        TypeDefinition type = reader.GetTypeDefinition(handle);
        bool isComImport = (type.Attributes & TypeAttributes.Import) != 0;
        TypeDefinitionHandle declaringType = type.GetDeclaringType();
        if (!declaringType.IsNil)
        {
            DefinedType outer = Read(reader, declaringType);
            return new DefinedType(outer.Namespace, NamespaceName.Nested(outer.Name, reader.GetString(type.Name)), isComImport);
        }

        return new DefinedType(reader.GetString(type.Namespace), reader.GetString(type.Name), isComImport);
    }

    /// <summary>Whether it is declared in <paramref name="root"/> or a namespace inside it.</summary>
    public bool IsIn(string root) => NamespaceName.IsIn(Namespace, root);
}
