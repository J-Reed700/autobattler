namespace PixelForge.Studio.Server.Export;

/// <summary>Request payload for <c>POST /api/export/godot</c>.</summary>
public sealed class GodotExportRequest
{
    /// <summary>Optional single unit ID to export; omitted exports multiple units.</summary>
    public string? UnitId { get; init; }

    /// <summary>When true and <see cref="UnitId"/> is empty, exports only units with saved <c>.pfo.json</c> overrides.</summary>
    public bool OnlyOverridden { get; init; }

    /// <summary>Optional output directory path (defaults to <c>src/AstralBreach.Client/Assets/Units</c>).</summary>
    public string? OutDir { get; init; }

    /// <summary>When true, bypasses the content-hash cache and re-bakes every targeted unit.</summary>
    public bool Force { get; init; }
}
