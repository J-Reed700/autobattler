using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class JsonMetaRepositoryTests : IDisposable
{
    private const string MetaFileName = "meta_profile.json";

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void SaveWritesVersionedEnvelopeAndRoundTrips()
    {
        string path = _directory.PathFor(MetaFileName);
        var cosmetic = new CosmeticDefId("cosmetic_sample");
        MetaProfile profile = MetaProfile.Empty.RecordRun(SampleRun()) with
        {
            UnlockedCosmeticIds = [cosmetic],
            EquippedCosmeticsByCommander = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>
            {
                ["vaelis"] = new Dictionary<string, CosmeticDefId> { ["Helm"] = cosmetic }
            }
        };

        new JsonMetaRepository(path).Save(profile);
        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load();

        Assert.True(result.IsLoaded, result.Diagnostic);
        MetaProfile reloaded = result.Value;
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        Assert.Equal(JsonMetaRepository.CurrentSchemaVersion, root["schemaVersion"]!.GetValue<int>());
        Assert.Equal(profile.TotalRuns, reloaded.TotalRuns);
        Assert.Equal(profile.HighestBreachDepthCleared, reloaded.HighestBreachDepthCleared);
        Assert.Equal(profile.RecentRuns, reloaded.RecentRuns);
        Assert.Equal([cosmetic], reloaded.SafeUnlockedCosmeticIds);
        Assert.Equal(cosmetic, reloaded.SafeEquippedCosmeticsByCommander["vaelis"]["helm"]);
    }

    [Fact]
    public void MissingFileIsNotFound()
    {
        Assert.Equal(SaveLoadStatus.NotFound, new JsonMetaRepository(_directory.PathFor(MetaFileName)).Load().Status);
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 999, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "HighestBreachDepthCleared": 4, "TotalRuns": 9 }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "unrelated": true }""", SaveLoadStatus.Incompatible)]
    [InlineData("{ not json", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "totalRuns": 3 } }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "highestBreachDepthCleared": 0, "highestDepthByCommander": {}, "totalRuns": 0, "totalVictories": 0, "recentRuns": [null], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    public void UnusableFileIsReportedAndLeftUntouched(string json, SaveLoadStatus expected)
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, json);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load();

        Assert.Equal(expected, result.Status);
        Assert.Null(result.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
        Assert.Equal(json, File.ReadAllText(path));
    }

    [Fact]
    public void PreserveUnreadableSaveMovesFileAsideReplacingOlderCopy()
    {
        string path = _directory.PathFor(MetaFileName);
        string preservedPath = path + ".unreadable";
        File.WriteAllText(preservedPath, "older unreadable copy");
        File.WriteAllText(path, "{ damaged");
        var repository = new JsonMetaRepository(path);

        repository.PreserveUnreadableSave();
        repository.Save(MetaProfile.Empty.RecordRun(SampleRun()));

        Assert.Equal("{ damaged", File.ReadAllText(preservedPath));
        Assert.Equal(1, repository.Load().Value?.TotalRuns);
    }

    [Fact]
    public void PreserveUnreadableSaveWithNoFileDoesNothing()
    {
        string path = _directory.PathFor(MetaFileName);

        new JsonMetaRepository(path).PreserveUnreadableSave();

        Assert.False(File.Exists(path + ".unreadable"));
    }

    private static RunHistoryEntry SampleRun() => new(
        RunId: "run-meta-sample",
        Seed: 99UL,
        CommanderId: new CommanderDefId("vaelis"),
        CommanderName: "Vaelis",
        Mode: BattleModeKind.TacticalClash,
        BreachDepth: 2,
        Victory: true,
        ActReached: 3,
        BattlesWon: 9,
        ElitesDefeated: 1,
        CompletedAtUtc: new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.Zero));
}
