using System.Buffers;
using System.Collections.Immutable;
using System.Xml.Linq;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>
/// Reads MSBuild files for what a build of them takes from outside the project's folder. Every attribute and text
/// value that could name such a path (<see cref="IsPathLike"/>) is resolved: in a project file against its folder,
/// in a shared build file only when anchored at <c>$(MSBuildThisFileDirectory)</c>, since MSBuild resolves other
/// relative paths there against each project. A value it cannot resolve, a property it does not know or a path outside the
/// repository throws, so the map is extended instead of missing an input. Names (packages, usings, warning codes)
/// are no path and are skipped; the <c>Sdk</c> and <c>Condition</c> attributes are the toolchain's business.
/// </summary>
internal sealed class MsBuildFileReader(RepositorySnapshot snapshot)
{
    private const string ThisFileDirectory = "$(MSBuildThisFileDirectory)";
    private const string ProjectDirectory = "$(MSBuildProjectDirectory)";
    private const string ProjectReference = "ProjectReference";
    private const string Include = "Include";
    private static readonly ImmutableArray<string> UnresolvedExpressions = ["$(", "@(", "%("];
    private static readonly SearchValues<char> Wildcards = SearchValues.Create("*?");

    public ProjectFile ReadProject(string path)
    {
        XDocument document = Load(path);
        string directory = RepositoryPath.ParentOf(path);
        ImmutableArray<string> references = [.. document.Descendants(ProjectReference).Select(item => ReferencedProject(path, item))];
        ImmutableArray<InputSpec> reaches =
        [
            .. PathValues(document)
                .Select(value => ResolveInProject(path, directory, value))
                .Where(resolved => !RepositoryPath.IsUnder(resolved, directory))
                .Select(Spec)
                .Distinct(),
        ];
        return new ProjectFile(path, references, reaches);
    }

    /// <summary>The paths a shared build file (<see cref="BuildFilesInput.MsBuildNames"/>) reaches for every project below it.</summary>
    public ImmutableArray<InputSpec> ReadSharedFile(string path) =>
        [.. PathValues(Load(path)).Select(value => ResolveShared(path, value)).OfType<string>().Select(Spec).Distinct()];

    private XDocument Load(string path)
    {
        try
        {
            return XDocument.Parse(snapshot.ReadText(path));
        }
        catch (System.Xml.XmlException exception)
        {
            throw new GateException($"{path} is not well-formed MSBuild XML: {exception.Message}", exception);
        }
    }

    private string ReferencedProject(string projectPath, XElement item)
    {
        string include = (string?)item.Attribute(Include)
            ?? throw new GateException($"{projectPath} has a ProjectReference with no Include.");
        RejectExpressions(projectPath, include);
        if (!RepositoryPath.TryResolve(RepositoryPath.ParentOf(projectPath), include, out string referenced) || !snapshot.Contains(referenced))
        {
            throw new GateException($"{projectPath} references {include}, which is not a file in the repository.");
        }

        return referenced;
    }

    /// <summary>Every value that could name a path, split at ';' as MSBuild lists are.</summary>
    private static IEnumerable<string> PathValues(XDocument document)
    {
        IEnumerable<string> attributes = document.Descendants()
            .Where(element => element.Name.LocalName != ProjectReference)
            .SelectMany(element => element.Attributes())
            .Where(attribute => attribute.Name.LocalName is not ("Sdk" or "Condition"))
            .Select(attribute => attribute.Value);
        IEnumerable<string> texts = document.Descendants().Where(element => !element.HasElements).Select(element => element.Value);
        return attributes.Concat(texts)
            .SelectMany(value => value.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            .Where(IsPathLike);
    }

    /// <summary>
    /// Whether a value can name a file outside the project's folder: only one with a separator or a directory
    /// property can, since a bare name resolves inside the folder the project already reads whole. URLs are no path.
    /// </summary>
    private static bool IsPathLike(string value) =>
        (value.Contains('/', StringComparison.Ordinal) || value.Contains('\\', StringComparison.Ordinal)
            || value.Contains(ThisFileDirectory, StringComparison.Ordinal) || value.Contains(ProjectDirectory, StringComparison.Ordinal))
        && !value.Contains("://", StringComparison.Ordinal);

    /// <summary>In a project file both directory properties name the project's folder.</summary>
    private static string ResolveInProject(string projectPath, string directory, string value)
    {
        string relative = Anchored(value);
        RejectExpressions(projectPath, relative);
        return Resolve(projectPath, directory, relative);
    }

    private static string? ResolveShared(string sharedPath, string value)
    {
        if (value.StartsWith(ThisFileDirectory, StringComparison.Ordinal))
        {
            string relative = value[ThisFileDirectory.Length..];
            RejectExpressions(sharedPath, relative);
            return Resolve(sharedPath, RepositoryPath.ParentOf(sharedPath), relative);
        }

        string projectRelative = value.Replace(ProjectDirectory, ".", StringComparison.Ordinal);
        RejectExpressions(sharedPath, projectRelative);
        bool climbs = projectRelative.Replace('\\', '/').Split('/').Contains("..");
        return climbs || Path.IsPathRooted(projectRelative)
            ? throw new GateException(
                $"{sharedPath} names '{value}', which MSBuild resolves against each project; anchor it at {ThisFileDirectory} so the input map can follow it.")
            : null;
    }

    /// <summary>
    /// Replaces the directory properties with the folder they stand for, written relatively: the file's own folder,
    /// whose property ends with a separator, and the project's, whose property does not.
    /// </summary>
    private static string Anchored(string value) =>
        value.Replace(ThisFileDirectory, "./", StringComparison.Ordinal).Replace(ProjectDirectory, ".", StringComparison.Ordinal);

    private static string Resolve(string file, string directory, string relative)
    {
        if (Path.IsPathRooted(relative) || !RepositoryPath.TryResolve(directory, relative, out string resolved))
        {
            throw new GateException($"{file} reaches '{relative}', outside the repository, which no fingerprint can follow.");
        }

        return resolved;
    }

    private static void RejectExpressions(string file, string value)
    {
        if (UnresolvedExpressions.Any(expression => value.Contains(expression, StringComparison.Ordinal)))
        {
            throw new GateException(
                $"{file} names the path '{value}' through an MSBuild expression the input map cannot resolve; extend {nameof(MsBuildFileReader)}.");
        }
    }

    /// <summary>A path the file reaches: a wildcard reads its folder, a folder all of its files, anything else that one file.</summary>
    private InputSpec Spec(string resolved)
    {
        int wildcard = resolved.AsSpan().IndexOfAny(Wildcards);
        if (wildcard >= 0)
        {
            return new DirectoryInput(RepositoryPath.ParentOf(resolved[..wildcard]));
        }

        return snapshot.FilesUnder(resolved).Any() ? new DirectoryInput(resolved) : new FileInput(resolved);
    }
}
