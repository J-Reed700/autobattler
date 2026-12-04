using System.Text.Json;
using System.Text.Json.Serialization;

namespace PixelForge.Studio.Server.Web;

/// <summary>Shared JSON serializer option presets for PixelForge Studio Server.</summary>
public static class StudioJson
{
    /// <summary>Compact camelCase JSON options for API and WebSocket payloads.</summary>
    public static JsonSerializerOptions CamelCase { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Indented camelCase JSON options for persisted manifests, overrides, and review files.</summary>
    public static JsonSerializerOptions CamelCaseIndented { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
    };
}
