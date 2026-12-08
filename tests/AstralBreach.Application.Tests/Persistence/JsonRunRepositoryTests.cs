using System.Globalization;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class JsonRunRepositoryTests : IDisposable
{
    private const ulong Seed = 4242UL;
    private const string SaveFileName = "run_save.json";

    private readonly TempSaveDirectory _directory = new();
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    public void Dispose() => _directory.Dispose();

    [Fact]
    public void SaveThenLoadReturnsSameMementoAndMap()
    {
        var started = new InMemoryRunRepository();
        StartRun(started);
        SavedRun saved = TestHelpers.LoadSavedRun(started);
        var repository = new JsonRunRepository(_directory.PathFor(SaveFileName));

        repository.Save(saved);
        SaveLoadResult<SavedRun> result = repository.Load();

        Assert.True(result.IsLoaded, result.Diagnostic);
        Assert.Null(result.Diagnostic);
        Assert.Equal(saved.Memento.Identity.RunId, result.Value.Memento.Identity.RunId);
        Assert.Equal(saved.Memento.Identity.Seed, result.Value.Memento.Identity.Seed);
        Assert.Equal(saved.Memento.Identity.CommanderId, result.Value.Memento.Identity.CommanderId);
        // Records compare their item lists by reference, so the deck is compared member by member.
        Assert.Equivalent(saved.Memento.Deck, result.Value.Memento.Deck, strict: true);
        MapAssertions.Equal(saved.Map, result.Value.Map);
    }

    [Fact]
    public void MissingFileIsNotFound()
    {
        var repository = new JsonRunRepository(_directory.PathFor(SaveFileName));

        Assert.Equal(SaveLoadStatus.NotFound, repository.Load().Status);
    }

    [Theory]
    [InlineData("""{ "RunId": "unversioned-run", "Seed": 1, "CommanderId": "vaelis" }""")]
    [InlineData("""{ "schemaVersion": 999, "run": {}, "map": {} }""")]
    [InlineData("""{ "schemaVersion": "1", "run": {}, "map": {} }""")]
    public void MissingOrUnknownSchemaVersionIsIncompatible(string json)
    {
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, json);

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Incompatible, result.Status);
        Assert.Null(result.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
    }

    [Fact]
    public void AnOlderSchemaVersionIsIncompatible()
    {
        string path = _directory.PathFor(SaveFileName);
        string older = (JsonRunRepository.CurrentSchemaVersion - 1).ToString(CultureInfo.InvariantCulture);
        File.WriteAllText(path, $$"""{ "schemaVersion": {{older}}, "run": {}, "map": {} }""");

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Incompatible, result.Status);
        Assert.Null(result.Value);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
    }

    [Theory]
    [InlineData("{ this is not json !!!")]
    [InlineData("")]
    [InlineData("[1, 2, 3]")]
    [InlineData("""{ "schemaVersion": CURRENT, "run": null, "map": null }""")]
    [InlineData("""{ "schemaVersion": CURRENT }""")]
    public void GarbageIsCorrupt(string json)
    {
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, json.Replace("CURRENT", JsonRunRepository.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal));

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
    }

    /// <summary>
    /// A save of this version is read strictly, so one holding a member this build doesn't write is damaged rather than
    /// half-read. Here the member is the claim flag earlier builds wrote for a reward's cosmetic, which is now collected
    /// when the battle completes.
    /// </summary>
    [Fact]
    public void AMemberThisBuildDoesNotWriteMakesTheSaveCorrupt()
    {
        GeneratedSave atReward = SaveAtAReward();
        JsonObject root = atReward.Root();
        root["run"]!["pendingReward"]!["cosmeticClaimed"] = false;
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, atReward.Json);
        Assert.Equal(SaveLoadStatus.Loaded, new JsonRunRepository(path).Load().Status);
        File.WriteAllText(path, root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.Contains("cosmeticClaimed", result.Diagnostic, StringComparison.Ordinal);
    }

    /// <summary>
    /// A save an earlier build wrote, of schema version 1 and still holding the reward's cosmetic claim, is incompatible
    /// rather than damaged: the run format has changed shape since.
    /// </summary>
    [Fact]
    public void AnEarlierBuildsSaveIsIncompatibleRatherThanCorrupt()
    {
        JsonObject root = SaveAtAReward().Root();
        root["schemaVersion"] = 1;
        root["run"]!["pendingReward"]!["cosmeticClaimed"] = false;
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Incompatible, result.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
    }

    /// <summary>
    /// The save an earlier build of this schema's predecessor wrote lacks the fields this build requires, so it is reported as
    /// incompatible, naming both versions, rather than read as damaged.
    /// </summary>
    [Fact]
    public void ASaveOfThePreviousSchemaVersionIsIncompatibleAndNamesBothVersions()
    {
        int previous = JsonRunRepository.CurrentSchemaVersion - 1;
        JsonObject root = SaveAtAReward().Root();
        root["schemaVersion"] = previous;
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Incompatible, result.Status);
        Assert.Contains(previous.ToString(CultureInfo.InvariantCulture), result.Diagnostic, StringComparison.Ordinal);
        Assert.Contains(JsonRunRepository.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture), result.Diagnostic, StringComparison.Ordinal);
    }

    private static GeneratedSave SaveAtAReward() =>
        GeneratedSaveSet.OfKind(SaveFileKind.Run).First(static save => save.Root()["run"]?["pendingReward"] is JsonObject);

    private RunSession StartRun(IRunRepository repository) => TestHelpers.StartRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        repository);
}
