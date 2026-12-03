namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Root <c>.pfo.json</c> version 1 document storing non-destructive overrides for one asset.</summary>
public sealed class OverrideDocument
{
    /// <summary>Schema version (currently <c>1</c>).</summary>
    public int SchemaVersion { get; init; } = 1;

    /// <summary>Asset kind (<c>unitforge</c> or <c>sdf</c>).</summary>
    public string AssetKind { get; init; } = "unitforge";

    /// <summary>Unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>UnitForge render specification string.</summary>
    public string Spec { get; init; } = string.Empty;

    /// <summary>ISO-8601 UTC timestamp of the last save.</summary>
    public string UpdatedAt { get; init; } = string.Empty;

    /// <summary>Optional procedural parameter overrides.</summary>
    public PfoProceduralTweaks? ProceduralTweaks { get; init; }

    /// <summary>Per-tier override stacks keyed by <c>standard</c>, <c>elite</c>, <c>champion</c>, or <c>board_96</c>.</summary>
    public Dictionary<string, PfoTierData> Tiers { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
