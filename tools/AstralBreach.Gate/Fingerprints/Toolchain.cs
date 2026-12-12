using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Fingerprints;

/// <summary>
/// The versions of the tools a result depends on beyond the repository's files. Godot's is asked for only when a
/// Godot step's fingerprint needs it, since a run that touches no Godot step should not need Godot installed.
/// </summary>
internal sealed class Toolchain(string dotnetVersion, Func<string> godotVersion)
{
    private const string VersionOption = "--version";
    private readonly Lazy<string> _godot = new(godotVersion);

    public string Dotnet { get; } = dotnetVersion;

    public string Godot => _godot.Value;

    /// <summary>Asks the tools the gate runs with, from the repository root, where a global.json would pin the SDK.</summary>
    public static Toolchain Probe(GateTools tools, string repositoryRoot)
    {
        ArgumentNullException.ThrowIfNull(tools);
        return new Toolchain(
            CapturedProcess.Run(tools.Dotnet, repositoryRoot, [VersionOption]).Trim(),
            () => CapturedProcess.Run(tools.Godot, repositoryRoot, [VersionOption]).Trim());
    }
}
