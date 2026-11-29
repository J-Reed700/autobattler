using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file persistence adapter for MetaProfile supporting atomic writes and strongly-typed ID round-trips.
/// </summary>
public sealed class JsonMetaRepository : IMetaRepository
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private readonly string _metaFilePath;

    public JsonMetaRepository(string metaFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(metaFilePath);
        _metaFilePath = Path.GetFullPath(metaFilePath);
    }

    public MetaProfile Load()
    {
        if (!File.Exists(_metaFilePath))
        {
            return MetaProfile.Empty;
        }

        try
        {
            string json = File.ReadAllText(_metaFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return MetaProfile.Empty;
            }

            MetaProfile? loaded = JsonSerializer.Deserialize<MetaProfile>(json, JsonOptions);
            if (loaded is null)
            {
                return MetaProfile.Empty;
            }

            IReadOnlyDictionary<string, int> byCommander = loaded.HighestDepthByCommander is not null
                ? new Dictionary<string, int>(loaded.HighestDepthByCommander, StringComparer.Ordinal)
                : new Dictionary<string, int>(StringComparer.Ordinal);
            IReadOnlyList<RunHistoryEntry> recentRuns = loaded.RecentRuns ?? [];
            IReadOnlyList<CosmeticDefId> unlockedCosmetics = loaded.UnlockedCosmeticIds ?? [];
            var equippedByCommander = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);
            if (loaded.EquippedCosmeticsByCommander is not null)
            {
                foreach ((string cmdKey, IReadOnlyDictionary<string, CosmeticDefId> slotMap) in loaded.EquippedCosmeticsByCommander)
                {
                    if (slotMap is not null)
                    {
                        equippedByCommander[cmdKey] = new Dictionary<string, CosmeticDefId>(slotMap, StringComparer.OrdinalIgnoreCase);
                    }
                }
            }

            return loaded with
            {
                HighestDepthByCommander = byCommander,
                RecentRuns = recentRuns,
                UnlockedCosmeticIds = unlockedCosmetics,
                EquippedCosmeticsByCommander = equippedByCommander
            };
        }
        catch (IOException)
        {
            return MetaProfile.Empty;
        }
        catch (UnauthorizedAccessException)
        {
            return MetaProfile.Empty;
        }
        catch (JsonException)
        {
            return MetaProfile.Empty;
        }
    }

    public void Save(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        string? directory = Path.GetDirectoryName(_metaFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = $"{_metaFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            string json = JsonSerializer.Serialize(profile, JsonOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _metaFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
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
