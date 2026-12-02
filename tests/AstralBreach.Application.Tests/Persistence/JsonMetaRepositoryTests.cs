using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class JsonMetaRepositoryTests : IDisposable
{
    private const string MetaFileName = "meta_profile.json";

    private static readonly CommanderDefId Vaelis = new("vaelis");

    private static readonly JsonContentCatalog Catalog = TestHelpers.LoadRealCatalog();

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void SaveWritesVersionedEnvelopeAndRoundTrips()
    {
        string path = _directory.PathFor(MetaFileName);
        var cosmetic = new CosmeticDefId("cos_crown_scrapyard_halo");
        MetaProfile profile = MetaProfile.Empty
            .RecordRun(SampleRun())
            .UnlockCosmetic(cosmetic)
            .EquipCosmetic(Vaelis, Catalog.GetCosmetic(cosmetic));

        new JsonMetaRepository(path).Save(profile);
        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load(Catalog);

        Assert.True(result.IsLoaded, result.Diagnostic);
        MetaProfile reloaded = result.Value;
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        Assert.Equal(JsonMetaRepository.CurrentSchemaVersion, root["schemaVersion"]!.GetValue<int>());
        Assert.Equal(profile.TotalRuns, reloaded.TotalRuns);
        Assert.Equal(profile.HighestBreachDepthCleared, reloaded.HighestBreachDepthCleared);
        Assert.Equal(profile.RecentRuns, reloaded.RecentRuns);
        Assert.Equal(profile.HighestDepthByCommander, reloaded.HighestDepthByCommander);
        Assert.Equal([cosmetic], reloaded.UnlockedCosmeticIds);
        Assert.Equal(cosmetic, reloaded.GetEquippedCosmetics(Vaelis)[CosmeticSlot.Crown]);
    }

    [Fact]
    public void MissingFileIsNotFound()
    {
        Assert.Equal(SaveLoadStatus.NotFound, new JsonMetaRepository(_directory.PathFor(MetaFileName)).Load(Catalog).Status);
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 999, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "HighestBreachDepthCleared": 4, "TotalRuns": 9 }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "unrelated": true }""", SaveLoadStatus.Incompatible)]
    [InlineData("{ not json", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "totalRuns": 3 } }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "highestDepthByCommander": {}, "totalRuns": 0, "totalVictories": 0, "recentRuns": [null], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "highestDepthByCommander": {}, "totalRuns": -1, "totalVictories": 0, "recentRuns": [], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 1, "profile": { "highestDepthByCommander": { "": 0 }, "totalRuns": 1, "totalVictories": 1, "recentRuns": [], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    public void UnusableFileIsReportedAndLeftUntouched(string json, SaveLoadStatus expected)
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, json);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path).Load(Catalog);

        Assert.Equal(expected, result.Status);
        Assert.Null(result.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
        Assert.Equal(json, File.ReadAllText(path));
    }

    /// <summary>An unusable profile stays where it is, untouched, until a save replaces it; no copy is kept aside.</summary>
    [Fact]
    public void SavingOverAnUnusableFileReplacesItInPlace()
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, "{ damaged");
        var repository = new JsonMetaRepository(path);
        Assert.Equal(SaveLoadStatus.Corrupt, repository.Load(Catalog).Status);

        repository.Save(MetaProfile.Empty.RecordRun(SampleRun()));

        Assert.Equal(1, repository.Load(Catalog).Value?.TotalRuns);
        Assert.Equal([MetaFileName], Directory.GetFiles(Path.GetDirectoryName(path)!).Select(Path.GetFileName));
    }

    private static RunHistoryEntry SampleRun() => new(
        RunId: RunIds.For(99UL, Vaelis, TestHelpers.RunStamp),
        Seed: 99UL,
        CommanderId: Vaelis,
        CommanderName: "Vaelis",
        Mode: BattleModeKind.TacticalClash,
        BreachDepth: 2,
        Victory: true,
        ActReached: 3,
        BattlesWon: 9,
        ElitesDefeated: 1,
        CompletedAtUtc: new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.Zero));
}
