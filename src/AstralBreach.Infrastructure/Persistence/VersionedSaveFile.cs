using System.Globalization;
using System.Text.Json;
using AstralBreach.Application.Ports;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// One JSON save file holding a versioned envelope. Shared by every repository so atomic writes,
/// schema-version checks and error classification exist exactly once.
/// </summary>
internal sealed class VersionedSaveFile
{
    /// <summary>Name of the top-level JSON member every envelope must carry.</summary>
    public const string SchemaVersionPropertyName = "schemaVersion";

    private static readonly JsonSerializerOptions JsonOptions = SaveJsonOptions.Create();
    private static readonly JsonDocumentOptions DocumentOptions = new()
    {
        AllowDuplicateProperties = false
    };

    private readonly string _filePath;
    private readonly int _currentSchemaVersion;

    public VersionedSaveFile(string filePath, int currentSchemaVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(currentSchemaVersion);
        _filePath = Path.GetFullPath(filePath);
        _currentSchemaVersion = currentSchemaVersion;
    }

    /// <summary>Reads and deserializes the envelope. Never throws for a missing or bad file.</summary>
    public SaveLoadResult<TEnvelope> Read<TEnvelope>()
        where TEnvelope : class
    {
        if (!File.Exists(_filePath))
        {
            return SaveLoadResult.NotFound<TEnvelope>();
        }

        string json;
        try
        {
            json = File.ReadAllText(_filePath);
        }
        catch (IOException ex)
        {
            return SaveLoadResult.Unusable<TEnvelope>(SaveLoadStatus.Corrupt, $"Save could not be read: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            return SaveLoadResult.Unusable<TEnvelope>(SaveLoadStatus.Corrupt, $"Save could not be read: {ex.Message}");
        }

        return Parse<TEnvelope>(json);
    }

    /// <summary>
    /// Writes through a temp file and a rename so a crash mid-write never leaves a half-written save behind.
    /// </summary>
    public void Write<TEnvelope>(TEnvelope envelope)
        where TEnvelope : class
    {
        ArgumentNullException.ThrowIfNull(envelope);

        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string tempPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            string json = JsonSerializer.Serialize(envelope, JsonOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    public void Delete()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    /// <summary>
    /// Moves the file beside itself, to its name stamped with <paramref name="now"/> in UTC (and a count, should that
    /// name be taken), where no later write replaces it.
    /// </summary>
    /// <returns>The path the file now has.</returns>
    /// <exception cref="IOException">The file couldn't be moved.</exception>
    /// <exception cref="UnauthorizedAccessException">The file couldn't be moved.</exception>
    public string SetAside(DateTimeOffset now)
    {
        string stamped = $"{_filePath}.unusable-{now.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture)}";
        string setAside = stamped;
        for (int copy = 2; Path.Exists(setAside); copy++)
        {
            setAside = $"{stamped}-{copy}";
        }

        File.Move(_filePath, setAside);
        return setAside;
    }

    private SaveLoadResult<TEnvelope> Parse<TEnvelope>(string json)
        where TEnvelope : class
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(json, DocumentOptions);
            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException($"Save root is a JSON {root.ValueKind}, not an object.");
            }

            if (!root.TryGetProperty(SchemaVersionPropertyName, out JsonElement versionElement))
            {
                return SaveLoadResult.Unusable<TEnvelope>(SaveLoadStatus.Incompatible, "Save has no schema version.");
            }

            string? incompatibility = DescribeVersionMismatch(versionElement);
            if (incompatibility is not null)
            {
                return SaveLoadResult.Unusable<TEnvelope>(SaveLoadStatus.Incompatible, incompatibility);
            }

            TEnvelope envelope = root.Deserialize<TEnvelope>(JsonOptions)
                ?? throw new JsonException("Save envelope is null.");
            return SaveLoadResult.Loaded(envelope);
        }
        catch (JsonException ex)
        {
            return SaveLoadResult.Unusable<TEnvelope>(SaveLoadStatus.Corrupt, $"Save is not valid: {ex.Message}");
        }
    }

    /// <summary>
    /// Checks the version before deserializing the payload, so a file from another schema is reported as
    /// incompatible rather than as corrupt just because its shape differs.
    /// </summary>
    private string? DescribeVersionMismatch(JsonElement versionElement)
    {
        if (versionElement.ValueKind != JsonValueKind.Number || !versionElement.TryGetInt32(out int version))
        {
            return $"Save schema version is a JSON {versionElement.ValueKind}, not an integer.";
        }

        return version == _currentSchemaVersion
            ? null
            : $"Save schema version {version} is not supported; this build reads version {_currentSchemaVersion}.";
    }
}
