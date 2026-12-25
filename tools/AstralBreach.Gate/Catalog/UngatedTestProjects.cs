using System.Collections.Frozen;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// Test projects under tests/ that docs/ARCHITECTURE.md §4 does not run, each with why. Every other
/// <c>*.csproj</c> under tests/ (except libraries setting <c>&lt;IsTestProject&gt;false&lt;/IsTestProject&gt;</c>)
/// must be a step, so a new test project is never left out of the gate unnoticed.
/// </summary>
internal static class UngatedTestProjects
{
    public static readonly FrozenDictionary<string, string> All = new Dictionary<string, string>
    {
        ["tests/PixelForge.Studio.Server.Tests/PixelForge.Studio.Server.Tests.csproj"] =
            "the art studio's tests, which docs/ARCHITECTURE.md §4 does not run: they build and drive the unit forge under art/, which no check reads",
    }.ToFrozenDictionary(StringComparer.Ordinal);
}
