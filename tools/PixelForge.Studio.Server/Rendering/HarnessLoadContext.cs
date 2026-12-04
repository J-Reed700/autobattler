using System.Reflection;
using System.Runtime.Loader;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Collectible <see cref="AssemblyLoadContext"/> loading <c>Harness.dll</c> and its dependencies from memory streams
/// so <c>build.sh</c> can overwrite assemblies on disk cleanly without file locks.
/// </summary>
public sealed class HarnessLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;
    private readonly string _baseDirectory;

    /// <summary>Initializes a collectible load context rooted at <paramref name="harnessDllPath"/>.</summary>
    public HarnessLoadContext(string harnessDllPath)
        : base(nameof(HarnessLoadContext), isCollectible: true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(harnessDllPath);
        _resolver = new AssemblyDependencyResolver(harnessDllPath);
        _baseDirectory = Path.GetDirectoryName(harnessDllPath)
            ?? throw new DirectoryNotFoundException($"Invalid harness path '{harnessDllPath}'.");
    }

    /// <summary>Loads the root <c>Harness</c> assembly from disk bytes into memory.</summary>
    public Assembly LoadMainAssembly(string harnessDllPath) => LoadFromBytes(harnessDllPath);

    /// <inheritdoc />
    protected override Assembly? Load(AssemblyName assemblyName)
    {
        ArgumentNullException.ThrowIfNull(assemblyName);
        string? resolved = _resolver.ResolveAssemblyToPath(assemblyName);
        if (resolved is not null && File.Exists(resolved))
        {
            return LoadFromBytes(resolved);
        }

        if (assemblyName.Name is not null)
        {
            string sibling = Path.Combine(_baseDirectory, assemblyName.Name + ".dll");
            if (File.Exists(sibling))
            {
                return LoadFromBytes(sibling);
            }
        }

        return null;
    }

    private Assembly LoadFromBytes(string assemblyPath)
    {
        byte[] dllBytes = File.ReadAllBytes(assemblyPath);
        string pdbPath = Path.ChangeExtension(assemblyPath, ".pdb");
        if (File.Exists(pdbPath))
        {
            byte[] pdbBytes = File.ReadAllBytes(pdbPath);
            using var dllStream = new MemoryStream(dllBytes);
            using var pdbStream = new MemoryStream(pdbBytes);
            return LoadFromStream(dllStream, pdbStream);
        }

        using var stream = new MemoryStream(dllBytes);
        return LoadFromStream(stream);
    }
}
