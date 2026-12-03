namespace PixelForge.Studio.Server.Export;

/// <summary>Response payload returned by <c>POST /api/export/sprites</c>.</summary>
public sealed class SpriteExportResponse
{
    /// <summary>Repo-relative (or absolute if external) export directory path.</summary>
    public string ExportDir { get; init; } = string.Empty;

    /// <summary>Path to the generated <c>sprites_manifest.json</c>.</summary>
    public string ManifestPath { get; init; } = string.Empty;

    /// <summary>Number of units exported.</summary>
    public int ExportedUnits { get; init; }

    /// <summary>Paths of all exported PNG sprite files.</summary>
    public IReadOnlyList<string> Files { get; init; } = [];
}
