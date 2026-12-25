using System.Text.Json;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Mutant-killing tests for strict enum parsing and duplicate-property rejection in save files.
/// </summary>
public sealed class StrictJsonSafetyTests : IDisposable
{
    private const string SaveFileName = "run_save.json";

    private readonly TempSaveDirectory _directory = new();
    private readonly JsonSerializerOptions _options = SaveJsonOptions.Create();

    public void Dispose() => _directory.Dispose();

    [Theory]
    [InlineData("overclocked, gravityWell")]
    [InlineData("Overclocked")]
    [InlineData("oVeRcLoCkEd")]
    [InlineData("unknownModifier")]
    [InlineData("1")]
    public void SaveEnumConverterRejectsInvalidSingleTokenCasingCommaAndIntegers(string invalidValue)
    {
        string json = JsonSerializer.Serialize(invalidValue);

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SectorModifier>(json, _options));
    }

    [Fact]
    public void SaveEnumConverterRejectsBareIntegerAndUndefinedWrite()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SectorModifier>("1", _options));
        Assert.Throws<JsonException>(() => JsonSerializer.Serialize((SectorModifier)99, _options));
        Assert.Equal("\"overclocked\"", JsonSerializer.Serialize(SectorModifier.Overclocked, _options));
    }

    [Theory]
    [InlineData("\"MapNavigation\"")]
    [InlineData("\"mapNavigation, inBattle\"")]
    [InlineData("\"mApNaViGaTiOn\"")]
    [InlineData("0")]
    public void CorruptRunSaveWithInvalidEnumTokenReportsCorrupt(string invalidPhaseJson)
    {
        JsonObject root = FirstRunSave();
        root["run"]!["phase"] = JsonNode.Parse(invalidPhaseJson);
        string path = WriteSave(root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
    }

    [Fact]
    public void RunSaveWithValidCamelCasePhaseStillLoads()
    {
        JsonObject root = FirstRunSave();
        root["run"]!["phase"] = JsonNamingPolicy.CamelCase.ConvertName(nameof(RunPhase.MapNavigation));
        string path = WriteSave(root.ToJsonString());

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Loaded, result.Status);
    }

    [Fact]
    public void DuplicateTopLevelPropertyInSaveReportsCorrupt()
    {
        JsonObject root = FirstRunSave();
        string raw = root.ToJsonString();
        string duplicated = raw.Replace(
            "\"schemaVersion\":",
            "\"schemaVersion\": 1, \"schemaVersion\":",
            StringComparison.Ordinal);
        Assert.NotEqual(raw, duplicated);
        string path = WriteSave(duplicated);

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
    }

    [Fact]
    public void DuplicateNestedPropertyInSaveReportsCorrupt()
    {
        JsonObject root = FirstRunSave();
        string raw = root.ToJsonString();
        string duplicated = raw.Replace(
            "\"salvage\":",
            "\"salvage\": 0, \"salvage\":",
            StringComparison.Ordinal);
        Assert.NotEqual(raw, duplicated);
        string path = WriteSave(duplicated);

        SaveLoadResult<SavedRun> result = new JsonRunRepository(path).Load();

        Assert.Equal(SaveLoadStatus.Corrupt, result.Status);
    }

    private static JsonObject FirstRunSave() =>
        GeneratedSaveSet.OfKind(SaveFileKind.Run).First().Root();

    private string WriteSave(string json)
    {
        string path = _directory.PathFor(SaveFileName);
        File.WriteAllText(path, json);
        return path;
    }
}
