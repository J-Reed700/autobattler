using System.Runtime.Versioning;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class JsonMetaRepositoryTests : IDisposable
{
    private const string MetaFileName = "meta_profile.json";

    /// <summary>What a file set aside at <see cref="SetAsideAt"/> has added to its name: the moment in UTC.</summary>
    private const string SetAsideSuffix = ".unusable-20261201T143000Z";

    private const string EmptyCareerRecordsJson = """
        { "highestScore": null, "deepestVictory": null, "mostElites": null, "cleanestVictory": null, "leanestVictory": null, "biggestRelicHoard": null, "highestSalvage": null }
        """;

    private static readonly DateTimeOffset SetAsideAt = new(2026, 12, 1, 9, 30, 0, TimeSpan.FromHours(-5));

    private static readonly CommanderDefId Vaelis = new("vaelis");

    private static readonly JsonContentCatalog Catalog = ShippedContent.Catalog;

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void SaveWritesVersionedEnvelopeAndRoundTrips()
    {
        string path = _directory.PathFor(MetaFileName);
        var cosmetic = new CosmeticDefId("cos_crown_scrapyard_halo");
        MetaProfile profile = MetaProfile.Empty
            .RecordRun(SampleRun(), Catalog)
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
        Assert.Equal(profile.Career, reloaded.Career);
        Assert.Equal(profile.UnlockedCosmeticIds, reloaded.UnlockedCosmeticIds);
        Assert.Contains(cosmetic, reloaded.UnlockedCosmeticIds);
        Assert.NotEmpty(reloaded.RecentRuns[0].MasteryUnlocks.CosmeticIds);
        Assert.Equal(cosmetic, reloaded.GetEquippedCosmetics(Vaelis)[CosmeticSlot.Crown]);
    }

    [Fact]
    public void SavedProfileWithHistoricalScoreTotalsLoadsWithoutReEvaluatingCurrentWeights()
    {
        string path = _directory.PathFor(MetaFileName);
        RunHistoryEntry sample = SampleRun();
        RunScoreBreakdown legacyScore = new(
            BaseAndMasteryPoints: 3100,
            FeatPoints: 250,
            DepthMultiplierPercent: 140,
            TotalScore: 4690,
            Grade: RunGrade.S,
            Lines: [new RunScoreLine(RunScoreLineKind.VictoryClear, 1, 3100)],
            Feats: [new RunScoreFeat(RunScoreFeatKind.UnbrokenHull, 250)]);
        RunHistoryEntry legacyRun = sample with { Score = legacyScore };
        MetaProfile legacyProfile = MetaProfile.Empty.RecordRun(legacyRun, Catalog);

        new JsonMetaRepository(path).Save(legacyProfile);
        SaveLoadResult<MetaProfile> reloaded = new JsonMetaRepository(path).Load(Catalog);

        Assert.True(reloaded.IsLoaded, reloaded.Diagnostic);
        Assert.Equal(4690, reloaded.Value!.BestScore);
        Assert.Equal(RunGrade.S, reloaded.Value.BestGrade);
        Assert.Equal(legacyScore, reloaded.Value.RecordedRuns[0].Score);
    }

    [Fact]
    public void MissingFileIsNotFound()
    {
        Assert.Equal(SaveLoadStatus.NotFound, new JsonMetaRepository(_directory.PathFor(MetaFileName)).Load(Catalog).Status);
    }

    [Theory]
    [InlineData("""{ "schemaVersion": 999, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "schemaVersion": 2, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "schemaVersion": 3, "profile": {} }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "HighestBreachDepthCleared": 4, "TotalRuns": 9 }""", SaveLoadStatus.Incompatible)]
    [InlineData("""{ "unrelated": true }""", SaveLoadStatus.Incompatible)]
    [InlineData("{ not json", SaveLoadStatus.Corrupt)]
    [InlineData("""{ "schemaVersion": 4, "profile": { "totalRuns": 3 } }""", SaveLoadStatus.Corrupt)]
    [InlineData($$"""{ "schemaVersion": 4, "profile": { "commanderRecords": {}, "modeRecords": {}, "streaks": { "current": 0, "best": 0 }, "careerRecords": {{EmptyCareerRecordsJson}}, "recordedRuns": [null], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    [InlineData($$"""{ "schemaVersion": 4, "profile": { "commanderRecords": {}, "modeRecords": {}, "streaks": { "current": -1, "best": 0 }, "careerRecords": {{EmptyCareerRecordsJson}}, "recordedRuns": [], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    [InlineData($$"""{ "schemaVersion": 4, "profile": { "commanderRecords": { "": { "runs": 1, "victories": 1, "clearedDepths": [0], "bestScore": 100, "bestGrade": "d", "totalBattlesWon": 1, "totalElitesDefeated": 0 } }, "modeRecords": {}, "streaks": { "current": 1, "best": 1 }, "careerRecords": {{EmptyCareerRecordsJson}}, "recordedRuns": [], "unlockedCosmeticIds": [], "equippedCosmeticsByCommander": {} } }""", SaveLoadStatus.Corrupt)]
    public void UnusableFileIsReportedAndSetAsideUntouched(string json, SaveLoadStatus expected)
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, json);

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path, new FixedClock(SetAsideAt)).Load(Catalog);

        Assert.Equal(expected, result.Status);
        Assert.Null(result.Value);
        Assert.False(File.Exists(path));
        Assert.Equal(json, File.ReadAllText(path + SetAsideSuffix));
        Assert.EndsWith($"Set aside as {path}{SetAsideSuffix}.", result.Diagnostic, StringComparison.Ordinal);
    }

    /// <summary>
    /// The fresh profile's first save writes the profile's own file, and the unusable one, set aside as it loaded, stays
    /// beside it as it was.
    /// </summary>
    [Fact]
    public void TheFreshProfilesFirstSaveLeavesTheSetAsideFileAsItWas()
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, "{ damaged");
        var repository = new JsonMetaRepository(path, new FixedClock(SetAsideAt));
        Assert.Equal(SaveLoadStatus.Corrupt, repository.Load(Catalog).Status);

        repository.Save(MetaProfile.Empty.RecordRun(SampleRun(), Catalog));

        Assert.Equal(1, repository.Load(Catalog).Value?.TotalRuns);
        Assert.Equal("{ damaged", File.ReadAllText(path + SetAsideSuffix));
        Assert.Equal(
            [MetaFileName, MetaFileName + SetAsideSuffix],
            Directory.GetFiles(_directory.Root).Select(Path.GetFileName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void FilesSetAsideAtTheSameMomentAreAllKept()
    {
        string path = _directory.PathFor(MetaFileName);
        var repository = new JsonMetaRepository(path, new FixedClock(SetAsideAt));
        File.WriteAllText(path, "{ first");
        Assert.Equal(SaveLoadStatus.Corrupt, repository.Load(Catalog).Status);
        File.WriteAllText(path, "{ second");

        SaveLoadResult<MetaProfile> second = repository.Load(Catalog);

        Assert.Equal("{ first", File.ReadAllText(path + SetAsideSuffix));
        Assert.Equal("{ second", File.ReadAllText(path + SetAsideSuffix + "-2"));
        Assert.EndsWith($"Set aside as {path}{SetAsideSuffix}-2.", second.Diagnostic, StringComparison.Ordinal);
    }

    /// <summary>
    /// An unusable file that can't be moved is still reported, not thrown, and stays where it is. This one's name is too
    /// long to take the stamp, which fails the move on every file system.
    /// </summary>
    [Fact]
    public void AnUnusableFileThatCantBeSetAsideIsStillReported()
    {
        string path = _directory.PathFor(new string('m', 240) + ".json");
        File.WriteAllText(path, "{ damaged");

        SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path, new FixedClock(SetAsideAt)).Load(Catalog);

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.Contains("It could not be set aside", result.Diagnostic, StringComparison.Ordinal);
        Assert.Equal("{ damaged", File.ReadAllText(path));
    }

    /// <summary>
    /// The same holds when the move is refused rather than impossible: this file's folder is read-only (0555), so the
    /// process may not rename anything in it.
    /// </summary>
    [UnixPermissionsFact]
    [UnsupportedOSPlatform("windows")]
    public void AnUnusableFileInAReadOnlyFolderIsStillReported()
    {
        string path = _directory.PathFor(MetaFileName);
        File.WriteAllText(path, "{ damaged");
        UnixFileMode writable = File.GetUnixFileMode(_directory.Root);
        File.SetUnixFileMode(_directory.Root, UnixFileMode.UserRead | UnixFileMode.UserExecute
            | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
        try
        {
            SaveLoadResult<MetaProfile> result = new JsonMetaRepository(path, new FixedClock(SetAsideAt)).Load(Catalog);

            Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
            Assert.Contains("It could not be set aside", result.Diagnostic, StringComparison.Ordinal);
            Assert.Equal("{ damaged", File.ReadAllText(path));
        }
        finally
        {
            File.SetUnixFileMode(_directory.Root, writable);
        }
    }

    private static RunHistoryEntry SampleRun()
    {
        var cmd = Catalog.GetCommander(Vaelis);
        return RunHistoryEntry.Create(
            new RunIdentity(
                RunId: RunIds.For(99UL, Vaelis, TestHelpers.RunStamp),
                Seed: 99UL,
                CommanderId: Vaelis,
                Mode: BattleModeKind.TacticalClash,
                BreachDepth: 2),
            new RunOutcome(Victory: true, ActReached: 3, BattlesWon: 9, ElitesDefeated: 1, FloorsCleared: 18),
            new RunPerformance(60, 75, 120, cmd.StartingKit.DeckCardIds.Count, 2, 1, 1),
            new RunBuildSummary([cmd.StartingKit.RelicId], cmd.StartingKit.DeckCardIds),
            new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.Zero));
    }
}
