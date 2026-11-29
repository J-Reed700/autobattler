using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file persistence adapter for RunMemento supporting atomic writes and strongly-typed ID round-trips.
/// </summary>
public sealed class JsonRunRepository : IRunRepository
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private readonly string _saveFilePath;

    public JsonRunRepository(string saveFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(saveFilePath);
        _saveFilePath = Path.GetFullPath(saveFilePath);
    }

    public bool HasSavedRun() => File.Exists(_saveFilePath);

    public void Save(RunMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);

        string? directory = Path.GetDirectoryName(_saveFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = $"{_saveFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            string json = JsonSerializer.Serialize(memento, JsonOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _saveFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    public RunMemento? Load()
    {
        if (!File.Exists(_saveFilePath))
        {
            return null;
        }

        string json = File.ReadAllText(_saveFilePath);
        return JsonSerializer.Deserialize<RunMemento>(json, JsonOptions);
    }

    public void DeleteSave()
    {
        if (File.Exists(_saveFilePath))
        {
            File.Delete(_saveFilePath);
        }
    }

    private static JsonSerializerOptions CreateJsonOptions() => new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false),
            new IntIdConverter<MapNodeId>(static v => new MapNodeId(v), static id => id.Value),
            new StringIdConverter<CardDefId>(static v => new CardDefId(v), static id => id.Value),
            new StringIdConverter<RelicDefId>(static v => new RelicDefId(v), static id => id.Value),
            new StringIdConverter<EnchantmentDefId>(static v => new EnchantmentDefId(v), static id => id.Value),
            new StringIdConverter<CommanderDefId>(static v => new CommanderDefId(v), static id => id.Value),
            new StringIdConverter<AnomalyEventDefId>(static v => new AnomalyEventDefId(v), static id => id.Value),
            new StringIdConverter<ItemDefId>(static v => new ItemDefId(v), static id => id.Value),
            new StringIdConverter<CosmeticDefId>(static v => new CosmeticDefId(v), static id => id.Value)
        }
    };

    private sealed class IntIdConverter<T>(Func<int, T> factory, Func<T, int> selector) : JsonConverter<T>
        where T : struct
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out int value))
            {
                throw new JsonException($"Expected integer token for {typeof(T).Name}.");
            }

            return factory(value);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(selector(value));
    }

    private sealed class StringIdConverter<T>(Func<string, T> factory, Func<T, string> selector) : JsonConverter<T>
        where T : struct
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expected string token for {typeof(T).Name}.");
            }

            string value = reader.GetString()
                ?? throw new JsonException($"Unexpected null string for {typeof(T).Name}.");
            return factory(value);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(selector(value));
    }
}
