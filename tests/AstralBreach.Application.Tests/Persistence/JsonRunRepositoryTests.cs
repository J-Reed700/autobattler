using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class JsonRunRepositoryTests : IDisposable
{
    private const ulong Seed = 4242UL;
    private const string SaveFileName = "run_save.json";

    private readonly TempSaveDirectory _directory = new();
    private readonly JsonContentCatalog _catalog = TestHelpers.LoadRealCatalog();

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
        Assert.Equal(saved.Memento.RunId, result.Value.Memento.RunId);
        Assert.Equal(saved.Memento.Seed, result.Value.Memento.Seed);
        Assert.Equal(saved.Memento.CommanderId, result.Value.Memento.CommanderId);
        Assert.Equal(saved.Memento.Deck, result.Value.Memento.Deck);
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

    [Theory]
    [InlineData("{ this is not json !!!")]
    [InlineData("")]
    [InlineData("[1, 2, 3]")]
    [InlineData("""{ "schemaVersion": 1, "run": null, "map": null }""")]
    [InlineData("""{ "schemaVersion": 1 }""")]
    public void GarbageIsCorrupt(string json)
    {
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, json);

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Diagnostic));
    }

    [Fact]
    public void MapWithDanglingEdgeIsCorrupt()
    {
        string path = _directory.PathFor(SaveFileName);
        StartRun(new JsonRunRepository(path));
        JsonNode root = JsonNode.Parse(File.ReadAllText(path))!;
        root["map"]!["nodes"]![0]!["nextNodeIds"] = new JsonArray(JsonValue.Create(int.MaxValue));
        File.WriteAllText(path, root.ToJsonString());

        Assert.Equal(SaveLoadStatus.Corrupt, new JsonRunRepository(path).Load().Status);
    }

    private RunSession StartRun(IRunRepository repository) => RunSession.StartNewRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        repository);
}
