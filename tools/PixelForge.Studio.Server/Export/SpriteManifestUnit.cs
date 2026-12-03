namespace PixelForge.Studio.Server.Export;

/// <summary>Per-unit entry inside <c>sprites_manifest.json</c>.</summary>
public sealed class SpriteManifestUnit
{
    /// <summary>Unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>UnitForge spec string.</summary>
    public string Spec { get; init; } = string.Empty;

    /// <summary>Whether saved <c>.pfo.json</c> overrides were applied.</summary>
    public bool HasOverride { get; init; }

    /// <summary>Exported PNG paths keyed by tier (<c>standard</c>, <c>elite</c>, <c>champion</c>, <c>board</c>).</summary>
    public Dictionary<string, string> Files { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
