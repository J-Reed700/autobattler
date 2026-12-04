using System.Collections.Immutable;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// What the pure layers' built assemblies may reference, judged from their metadata. It sees every reference the
/// compiler recorded, and nothing done by reflection: a type looked up by its name and invoked passes. It bans
/// assemblies and the types named here, not every member of an allowed assembly that can reach outside the process.
/// </summary>
internal static class PureLayerRules
{
    /// <summary>The engine, the file system and the network, each with every namespace inside it.</summary>
    public static readonly ImmutableArray<string> ForbiddenNamespaces = ["Godot", "System.IO", "System.Net"];

    /// <summary>
    /// Types outside those namespaces that read or write files by path: <c>ProfileOptimization</c> writes the JIT's
    /// startup profile into a folder, and <c>ResourceManager</c> reads resource files from one.
    /// </summary>
    public static readonly ImmutableArray<string> PathTakingTypes =
        ["System.Runtime.ProfileOptimization", "System.Resources.ResourceManager"];

    /// <summary>
    /// The types that call native code without a P/Invoke of the assembly's own: <c>NativeLibrary</c> loads a
    /// library and finds its exports, <c>Marshal</c> turns an export into a delegate (and binds or calls P/Invokes).
    /// </summary>
    public static readonly ImmutableArray<string> NativeCallTypes =
        ["System.Runtime.InteropServices.Marshal", "System.Runtime.InteropServices.NativeLibrary"];

    /// <summary>Generates code at run time, which can define a P/Invoke or call a function pointer no metadata shows.</summary>
    public const string RuntimeCodeNamespace = "System.Reflection.Emit";

    public const string UnsafeCode = "unsafe code allowed (AllowUnsafeBlocks), which function pointers need";

    /// <summary>Non-deterministic types forbidden in the Domain layer.</summary>
    public static readonly ImmutableArray<string> NonDeterministicTypes =
        ["System.Random", "System.DateTime", "System.Diagnostics.Stopwatch", "System.TimeProvider"];

    private static readonly ImmutableArray<(string TypeName, ImmutableArray<string> Members)> NonDeterministicMembers =
    [
        ("System.DateTimeOffset", ["get_Now", "get_UtcNow"]),
        ("System.Guid", ["NewGuid", "CreateVersion7"]),
    ];

    /// <summary>
    /// Each referenced type from <see cref="ForbiddenNamespaces"/>, and each of <see cref="PathTakingTypes"/>, with the
    /// members used on it.
    /// </summary>
    public static IEnumerable<string> ForbiddenTypes(CompiledAssembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly.TypesIn(ForbiddenNamespaces)
            .Concat(assembly.ReferencedTypes.Where(type => PathTakingTypes.Contains(type.FullName)))
            .Select(type => type.ToString());
    }

    /// <summary>
    /// How the assemblies <paramref name="assembly"/> references differ from <paramref name="allowed"/>, which is
    /// meant to be exactly what it uses: each one it references that the list does not name, and each one the list
    /// names that it does not reference.
    /// </summary>
    public static IEnumerable<string> AllowlistDifferences(CompiledAssembly assembly, IEnumerable<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        string[] listed = [.. allowed];
        return assembly.ReferencedAssemblies.Except(listed, StringComparer.Ordinal)
            .Select(name => $"references {name}, which is not listed")
            .Concat(listed.Except(assembly.ReferencedAssemblies, StringComparer.Ordinal)
                .Select(name => $"lists {name}, which it does not reference"));
    }

    /// <summary>
    /// The full names of the types <paramref name="assembly"/> references from <paramref name="fromAssembly"/>, in
    /// order, for an assembly a layer may use only part of.
    /// </summary>
    public static IEnumerable<string> TypesFrom(CompiledAssembly assembly, string fromAssembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly.ReferencedTypes
            .Where(type => string.Equals(type.Assembly, fromAssembly, StringComparison.Ordinal))
            .Select(type => type.FullName)
            .Order(StringComparer.Ordinal);
    }

    /// <summary>
    /// Each way of calling native code that leaves a mark in <paramref name="assembly"/>'s metadata: a P/Invoke
    /// (DllImport or LibraryImport), a <see cref="NativeCallTypes"/> type, run-time code generation, a COM import, or
    /// being compiled with unsafe code allowed. Reflection leaves no such mark: <c>NativeLibrary</c> found by its name
    /// and invoked passes, which docs/ARCHITECTURE.md records as a gap.
    /// </summary>
    public static IEnumerable<string> NativeCalls(CompiledAssembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        IEnumerable<string> calls = assembly.PlatformInvokeLibraries.Select(library => $"P/Invoke into {library}")
            .Concat(assembly.ReferencedTypes
                .Where(type => NativeCallTypes.Contains(type.FullName) || type.IsIn(RuntimeCodeNamespace))
                .Select(type => type.ToString()))
            .Concat(assembly.DefinedTypes.Where(type => type.IsComImport).Select(type => $"COM import {type.FullName}"));
        return assembly.AllowsUnsafeCode ? calls.Append(UnsafeCode) : calls;
    }

    /// <summary>
    /// Non-deterministic RNGs, clocks, timers and GUID generators forbidden in the Domain layer.
    /// <c>DateTimeOffset</c> clock getters (<c>Now</c>/<c>UtcNow</c>) and <c>Guid.NewGuid</c> are checked by member so
    /// passive data values (<c>RunHistoryEntry.CompletedAtUtc</c>, <c>RunIds.For</c>) remain valid.
    /// </summary>
    public static IEnumerable<string> NonDeterministicCalls(CompiledAssembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        IEnumerable<string> badTypes = assembly.ReferencedTypes
            .Where(type => NonDeterministicTypes.Contains(type.FullName))
            .Select(type => type.ToString());
        IEnumerable<string> badMembers =
            from rule in NonDeterministicMembers
            from type in assembly.ReferencedTypes
            where string.Equals(type.FullName, rule.TypeName, StringComparison.Ordinal)
            let hit = type.Members.Where(m => rule.Members.Contains(m)).ToArray()
            where hit.Length > 0
            select $"{type.FullName} ({string.Join(", ", hit)})";
        return badTypes.Concat(badMembers);
    }
}
