using System.Collections.Immutable;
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
    private const string TestProjectSuffix = ".Tests.csproj";

    public static void Require(RepositorySnapshot snapshot, ImmutableArray<string> testedProjects)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        string[] left = [.. snapshot.FilesUnder(TestsFolder).Where(IsTestProject).Where(path => !testedProjects.Contains(path) && !UngatedTestProjects.All.ContainsKey(path))];
        if (left.Length > 0)
        {
            throw new GateException(
                $"{string.Join(", ", left)}: a test project no step runs. Add a step for it in {nameof(StepCatalog)}, or list it in {nameof(UngatedTestProjects)} with why.");
        }
    }

    /// <summary>A <c>tests/&lt;folder&gt;/&lt;name&gt;.Tests.csproj</c>, directly inside a project folder of tests/.</summary>
    private static bool IsTestProject(string path) =>
        RepositoryPath.ParentOf(RepositoryPath.ParentOf(path)) == TestsFolder && path.EndsWith(TestProjectSuffix, StringComparison.OrdinalIgnoreCase);
}
