using System.Collections.Immutable;
using System.Reflection;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// The assemblies that ship with the named ones: each of them, then each assembly they reference in turn. The test
/// project references each named project, so this run's configuration of each is built here. The walk loads each
/// referenced assembly as the test project resolves it, so a package version that differs between projects is not
/// seen: only the one version the test project resolves is read. The walk stops at the runtime's own libraries,
/// which ship with .NET rather than with the game, and at test assemblies, which are what
/// <see cref="TestCodeRules"/> reports. A named assembly the walk would not read throws, and so does a reference
/// that cannot be loaded.
/// </summary>
internal static class ShippedAssemblies
{
    public static ImmutableArray<CompiledAssembly> From(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        string[] named = [.. names];
        ImmutableArray<CompiledAssembly> shipped = Walk(named);
        string[] unread = [.. named.Except(shipped.Select(assembly => assembly.Name), StringComparer.OrdinalIgnoreCase)];
        return unread.Length == 0
            ? shipped
            : throw new InvalidOperationException($"Not assemblies that ship, so not read: {string.Join(", ", unread)}");
    }

    private static ImmutableArray<CompiledAssembly> Walk(IEnumerable<string> names)
    {
        string runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)
            ?? throw new InvalidOperationException("The core library has no folder.");
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pending = new Queue<string>(names);
        ImmutableArray<CompiledAssembly>.Builder shipped = ImmutableArray.CreateBuilder<CompiledAssembly>();
        while (pending.TryDequeue(out string? name))
        {
            if (!seen.Add(name) || TestCodeRules.IsTestAssembly(name))
            {
                continue;
            }

            Assembly loaded = Assembly.Load(new AssemblyName(name));
            if (string.Equals(Path.GetDirectoryName(loaded.Location), runtimeDirectory, StringComparison.Ordinal))
            {
                continue;
            }

            CompiledAssembly compiled = CompiledAssembly.Of(loaded);
            shipped.Add(compiled);
            foreach (string reference in compiled.ReferencedAssemblies)
            {
                pending.Enqueue(reference);
            }
        }

        return shipped.ToImmutable();
    }
}
