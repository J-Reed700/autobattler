namespace PixelForge.Studio.Server.Export;

/// <summary>Root <c>sprites_manifest.json</c> emitted by <see cref="SpriteExportService"/>.</summary>
public sealed class SpriteManifest
{
    /// <summary>Manifest schema version (currently <c>1</c>).</summary>
    public int SchemaVersion { get; init; } = 1;

    /// <summary>ISO-8601 UTC export timestamp.</summary>
    public string ExportedAt { get; init; } = string.Empty;

    /// <summary>Total units included in this export.</summary>
    public int UnitCount { get; init; }

    /// <summary>Per-unit exported sprite paths.</summary>
    public List<SpriteManifestUnit> Units { get; init; } = [];
}
