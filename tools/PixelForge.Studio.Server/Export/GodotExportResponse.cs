namespace PixelForge.Studio.Server.Export;

/// <summary>Response payload returned by <c>POST /api/export/godot</c>.</summary>
public sealed class GodotExportResponse
{
    /// <summary>Repo-relative (or absolute if external) Godot units asset directory.</summary>
    public string ExportDir { get; init; } = string.Empty;

    /// <summary>Path to the generated <c>manifest.json</c>.</summary>
    public string ManifestPath { get; init; } = string.Empty;

    /// <summary>Number of units exported (baked plus reused from cache).</summary>
    public int ExportedUnits { get; init; }

    /// <summary>Number of units freshly rendered and written in this run.</summary>
    public int BakedUnits { get; init; }

    /// <summary>Number of unchanged units reused via content-hash cache.</summary>
    public int CachedUnits { get; init; }

    /// <summary>Total wall-clock duration of the export in milliseconds.</summary>
    public long ElapsedMs { get; init; }

    /// <summary>Paths of all exported PNG files.</summary>
    public IReadOnlyList<string> Files { get; init; } = [];
}
