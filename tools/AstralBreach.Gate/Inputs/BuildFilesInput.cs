using System.Collections.Frozen;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>
/// The files in one folder that MSBuild, NuGet, the .NET SDK and the analyzers look for in every folder above a
/// project, matched without regard to case because macOS finds them that way. An absent one counts once created.
/// </summary>
internal sealed record BuildFilesInput(string Directory) : InputSpec
{
    /// <summary>The names whose MSBuild content <see cref="BuildInputs"/> also reads for paths they reach.</summary>
    public static readonly FrozenSet<string> MsBuildNames =
        new[] { "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenSet<string> Names =
        MsBuildNames.Concat(["Directory.Build.rsp", "global.json", "nuget.config", ".editorconfig", ".globalconfig"])
            .ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public override bool Claims(string path) =>
        RepositoryPath.ParentOf(path) == Directory && Names.Contains(RepositoryPath.NameOf(path));

    public override IEnumerable<string> FingerprintLines(RepositorySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.FilesIn(Directory).Where(Claims).Select(path => ContentLine(snapshot, path));
    }

    public override string Describe() => Directory.Length == 0 ? "the root's build files" : $"the build files in {Directory}/";
}
