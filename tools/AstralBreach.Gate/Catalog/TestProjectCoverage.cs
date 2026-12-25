using System.Collections.Immutable;
using System.Xml;
using System.Xml.Linq;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// Requires every test project under tests/ to be run by a step or listed in <see cref="UngatedTestProjects"/>. The
/// architecture tests claim every file under tests/, so a new test project would otherwise select only them and
/// never have its own tests run.
/// </summary>
internal static class TestProjectCoverage
{
    private const string TestsFolder = "tests";
    private const string ProjectExtension = ".csproj";

    public static void Require(RepositorySnapshot snapshot, ImmutableArray<string> testedProjects)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        string[] left =
        [
            .. snapshot.FilesUnder(TestsFolder)
                .Where(path => IsTestProject(snapshot, path))
                .Where(path => !testedProjects.Contains(path) && !UngatedTestProjects.All.ContainsKey(path)),
        ];
        if (left.Length > 0)
        {
            throw new GateException(
                $"{string.Join(", ", left)}: a test project no step runs. Add a step for it in {nameof(StepCatalog)}, or list it in {nameof(UngatedTestProjects)} with why.");
        }
    }

    /// <summary>Any <c>*.csproj</c> under tests/ unless it explicitly sets <c>&lt;IsTestProject&gt;false&lt;/IsTestProject&gt;</c>.</summary>
    private static bool IsTestProject(RepositorySnapshot snapshot, string path)
    {
        if (!path.EndsWith(ProjectExtension, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        XElement root;
        try
        {
            root = XDocument.Parse(snapshot.ReadText(path)).Root
                ?? throw new GateException($"{path}: project file has no root element.");
        }
        catch (XmlException ex)
        {
            throw new GateException($"{path}: project file is not valid XML: {ex.Message}");
        }

        return !root.Descendants().Any(element =>
            element.Name.LocalName == "IsTestProject"
            && element.Parent?.Name.LocalName == "PropertyGroup"
            && string.Equals(element.Value.Trim(), "false", StringComparison.OrdinalIgnoreCase));
    }
}
