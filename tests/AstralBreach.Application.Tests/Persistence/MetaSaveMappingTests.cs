using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>Meta files whose JSON is valid but which can't become a profile must be reported, not thrown.</summary>
public sealed class MetaSaveMappingTests : IDisposable
{
    private const string MetaFileName = "meta_profile.json";

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    /// <summary>
    /// Slot names are case-insensitive in the profile, so slots that differ only in case can't both be kept;
    /// a file can still hold them (the JSON is case-sensitive), and it is a damaged file, not a crash.
    /// </summary>
    [Fact]
    public void CosmeticSlotsDifferingOnlyInCaseAreCorrupt()
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, """
            { "schemaVersion": 1, "profile": { "highestBreachDepthCleared": 0, "highestDepthByCommander": {}, "totalRuns": 0,
              "totalVictories": 0, "recentRuns": [], "unlockedCosmeticIds": [],
              "equippedCosmeticsByCommander": { "vaelis": { "Crown": "a", "crown": "b" } } } }
            """);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.Contains("vaelis", result.Diagnostic, StringComparison.Ordinal);
    }
}
