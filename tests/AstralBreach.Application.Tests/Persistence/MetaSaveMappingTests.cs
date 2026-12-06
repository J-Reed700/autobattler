using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>Meta files whose JSON is valid but which can't become a profile must be reported, not thrown.</summary>
public sealed class MetaSaveMappingTests : IDisposable
{
    private const string MetaFileName = "meta_profile.json";

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    /// <summary>
    /// The profile writes each cosmetic slot by its exact name, so a key in another case, or one naming no slot, is a
    /// damaged file, not a crash and not a slot quietly dropped.
    /// </summary>
    [Theory]
    [InlineData("crown")]
    [InlineData("Helm")]
    [InlineData("0")]
    public void ACosmeticSlotNotNamedExactlyIsCorrupt(string slotName)
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, $$"""
            { "schemaVersion": 3, "profile": { "commanderRecords": {}, "modeRecords": {},
              "streaks": { "current": 0, "best": 0 },
              "careerRecords": { "highestScore": null, "deepestVictory": null, "mostElites": null, "cleanestVictory": null, "leanestVictory": null, "biggestRelicHoard": null, "highestSalvage": null },
              "recordedRuns": [], "unlockedCosmeticIds": ["a"],
              "equippedCosmeticsByCommander": { "vaelis": { "{{slotName}}": "a" } } } }
            """);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load(ShippedContent.Catalog);

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.Contains("vaelis", result.Diagnostic, StringComparison.Ordinal);
        Assert.Contains(slotName, result.Diagnostic, StringComparison.Ordinal);
    }
}
