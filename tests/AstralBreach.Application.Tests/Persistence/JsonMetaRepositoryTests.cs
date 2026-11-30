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
    public void LegacyFileWrittenBeforeVersioningLoadsEveryField()
    {
        string path = CopyLegacyFixture();

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load();

        // Values come from the profile the fixture was generated from with the c9b6430 repository.
        Assert.True(result.IsLoaded, result.Diagnostic);
        MetaProfile profile = result.Value;
        Assert.Equal(2, profile.HighestBreachDepthCleared);
        Assert.Equal(2, profile.HighestDepthByCommander["vaelis"]);
        Assert.Equal(2, profile.TotalRuns);
        Assert.Equal(1, profile.TotalVictories);
        Assert.Equal(["legacy-run-2", "legacy-run-1"], profile.RecentRuns.Select(static r => r.RunId));
        RunHistoryEntry kaelenRun = profile.RecentRuns[0];
        Assert.Equal(new CommanderDefId("kaelen"), kaelenRun.CommanderId);
        Assert.Equal(BattleModeKind.RealtimeBlitz, kaelenRun.Mode);
        Assert.Equal(777UL, kaelenRun.Seed);
        Assert.Equal(new DateTimeOffset(2026, 11, 21, 18, 45, 0, TimeSpan.Zero), kaelenRun.CompletedAtUtc);
        Assert.True(profile.IsCosmeticUnlocked(new CosmeticDefId("cos_crown_scrapyard_halo")));
        Assert.True(profile.IsCosmeticUnlocked(new CosmeticDefId("cos_aura_hex_shards")));
        Assert.Equal(new CosmeticDefId("cos_crown_scrapyard_halo"), profile.SafeEquippedCosmeticsByCommander["vaelis"]["crown"]);
    }

    [Fact]
    public void LegacyFileIsRewrittenAsCurrentVersionOnNextSave()
    {
        string path = CopyLegacyFixture();
        var repository = new JsonMetaRepository(path);
        MetaProfile upgraded = repository.Load().Value!;

        repository.Save(upgraded);

        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        Assert.Equal(JsonMetaRepository.CurrentSchemaVersion, root["schemaVersion"]!.GetValue<int>());
        MetaProfile reloaded = new JsonMetaRepository(path).Load().Value!;
        Assert.Equal(upgraded.TotalRuns, reloaded.TotalRuns);
        Assert.Equal(upgraded.RecentRuns, reloaded.RecentRuns);
        Assert.Equal(upgraded.SafeUnlockedCosmeticIds, reloaded.SafeUnlockedCosmeticIds);
    }

    [Fact]
    public void LegacyFileWithNullCollectionsLoadsLikeTheOldReaderDid()
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, """
            { "HighestBreachDepthCleared": 1, "HighestDepthByCommander": null, "TotalRuns": 3,
              "TotalVictories": 1, "RecentRuns": [null], "EquippedCosmeticsByCommander": { "vaelis": null } }
            """);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load();

        Assert.True(result.IsLoaded, result.Diagnostic);
        Assert.Equal(3, result.Value.TotalRuns);
        Assert.Empty(result.Value.RecentRuns);
        Assert.Empty(result.Value.HighestDepthByCommander);
        Assert.Empty(result.Value.SafeEquippedCosmeticsByCommander);
    }

    [Fact]
    public void MissingFileIsNotFound()
    {
        Assert.Equal(SaveLoadStatus.NotFound, new JsonMetaRepository(_directory.PathFor(MetaFileName)).Load().Status);
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 999, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "HighestBreachDepthCleared": 4, "TotalRuns": 9 }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "unrelated": true }""", SaveLoadStatus.Corrupt)]
    [InlineData("{ not json", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "totalRuns": 3 } }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "highestBreachDepthCleared": 0, "highestDepthByCommander": {}, "totalRuns": 0, "totalVictories": 0, "recentRuns": [null] } }""", SaveLoadStatus.Corrupt)]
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

    /// <summary>Copies the checked-in legacy file so tests that save never modify the fixture itself.</summary>
    private string CopyLegacyFixture()
    {
        string fixture = Path.Combine(AppContext.BaseDirectory, "Persistence", "Fixtures", "legacy_meta_profile_v0.json");
        string path = _directory.PathFor(MetaFileName);
        File.Copy(fixture, path);
        return path;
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
