using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// What a built assembly holds and uses from outside itself, read from its metadata tables rather than from source
/// or project files. However a reference got in (a using directive, a global using from a build file, a qualified
/// name, a package), the compiler recorded it here: every outside type the code touches is a type reference, and
/// every outside member a member reference whose parent is one. What code reaches only by reflection, such as a type
/// looked up by its name, leaves no reference and does not show.
/// </summary>
/// <param name="Name">The assembly's own name.</param>
/// <param name="ReferencedAssemblies">The assemblies it references by name.</param>
/// <param name="ReferencedTypes">
/// Every outside type it references, once for each assembly it is referenced from, with the members it uses on it.
/// </param>
/// <param name="DefinedTypes">Every type compiled into it, wherever its source file came from.</param>
/// <param name="PlatformInvokeLibraries">The native libraries its P/Invoke methods import from, DllImport and LibraryImport alike.</param>
/// <param name="AllowsUnsafeCode">Whether it was compiled with unsafe code allowed, which pointers and function pointers need.</param>
internal sealed record CompiledAssembly(
    string Name,
    ImmutableArray<string> ReferencedAssemblies,
    ImmutableArray<ReferencedType> ReferencedTypes,
    ImmutableArray<DefinedType> DefinedTypes,
    ImmutableArray<string> PlatformInvokeLibraries,
    bool AllowsUnsafeCode)
{
    // The compiler marks every module built with unsafe code allowed with this attribute, used or not: the runtime's
    // own, or one of that name the assembly defines itself.
    private const string UnsafeCodeMarker = "System.Security.UnverifiableCodeAttribute";

    /// <summary>Reads the file <paramref name="assembly"/> was loaded from.</summary>
    public static CompiledAssembly Of(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        using FileStream file = File.OpenRead(assembly.Location);
        return Read(file);
    }

    /// <summary>Reads an assembly image, such as one built in memory.</summary>
    public static CompiledAssembly Read(Stream image)
    {
        using var portableExecutable = new PEReader(image, PEStreamOptions.LeaveOpen);
        MetadataReader reader = portableExecutable.GetMetadataReader();
        return new CompiledAssembly(
            reader.GetString(reader.GetAssemblyDefinition().Name),
            [.. reader.AssemblyReferences.Select(handle => reader.GetString(reader.GetAssemblyReference(handle).Name))],
            [.. ReferencedTypesIn(reader)],
            [.. reader.TypeDefinitions.Select(handle => DefinedType.Read(reader, handle))],
            [.. PlatformInvokeLibraryNames(reader)],
            ModuleAttributeTypes(reader).Contains(UnsafeCodeMarker, StringComparer.Ordinal));
    }

    /// <summary>The referenced types declared in any of <paramref name="namespaces"/> or a namespace inside one.</summary>
    public IEnumerable<ReferencedType> TypesIn(IEnumerable<string> namespaces)
    {
        string[] roots = [.. namespaces];
        return ReferencedTypes.Where(type => roots.Any(root => type.IsIn(root)));
    }

    // One type can have several reference rows from one assembly (added by a rewriter such as a coverage tool), so
    // they are merged into one entry. Rows from different assemblies stay apart, since a rule can judge a type by
    // the assembly it comes from.
    private static IEnumerable<ReferencedType> ReferencedTypesIn(MetadataReader reader)
    {
        ILookup<TypeReferenceHandle, string> members = reader.MemberReferences
            .Select(reader.GetMemberReference)
            .Where(member => member.Parent.Kind == HandleKind.TypeReference)
            .ToLookup(member => (TypeReferenceHandle)member.Parent, member => reader.GetString(member.Name));

        return reader.TypeReferences
            .Select(handle => ReferencedType.Read(reader, handle, members[handle]))
            .GroupBy(type => (type.Assembly, type.FullName))
            .Select(rows => rows.First() with { Members = [.. rows.SelectMany(row => row.Members).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)] });
    }

    // The module-reference table names the libraries P/Invoke methods are imported from; it has no collection of its own.
    private static IEnumerable<string> PlatformInvokeLibraryNames(MetadataReader reader) =>
        Enumerable.Range(1, reader.GetTableRowCount(TableIndex.ModuleRef))
            .Select(row => reader.GetString(reader.GetModuleReference(MetadataTokens.ModuleReferenceHandle(row)).Name));

    /// <summary>The full names of the attributes on the module, whether their type is referenced or defined here.</summary>
    private static IEnumerable<string> ModuleAttributeTypes(MetadataReader reader) =>
        reader.GetCustomAttributes(EntityHandle.ModuleDefinition)
            .Select(handle => reader.GetCustomAttribute(handle).Constructor)
            .Select(constructor => constructor.Kind switch
            {
                HandleKind.MemberReference when reader.GetMemberReference((MemberReferenceHandle)constructor).Parent is { Kind: HandleKind.TypeReference } parent =>
                    ReferencedType.Read(reader, (TypeReferenceHandle)parent, []).FullName,
                HandleKind.MethodDefinition =>
                    DefinedType.Read(reader, reader.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType()).FullName,

                // Only a generic attribute is left, its type a specification rather than a name.
                _ => "",
            });
}
