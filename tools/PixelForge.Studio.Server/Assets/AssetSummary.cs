namespace PixelForge.Studio.Server.Assets;

/// <summary>Summary metadata for a UnitForge or SDF asset returned by <c>GET /api/assets</c>.</summary>
public sealed class AssetSummary
{
    /// <summary>Asset pipeline kind (<c>unitforge</c> or <c>sdf</c>).</summary>
    public string AssetKind { get; init; } = "unitforge";

    /// <summary>Unique unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Human-readable display name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Full UnitForge render spec from <c>units.txt</c>.</summary>
    public string Spec { get; init; } = string.Empty;

    /// <summary>Primary faction or group label.</summary>
    public string Faction { get; init; } = "Neutral";

    /// <summary>Unit class from <c>data/units.json</c> when available.</summary>
    public string UnitClass { get; init; } = string.Empty;

    /// <summary>Traits and tags associated with the unit.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>Whether a saved <c>.pfo.json</c> override file exists for this unit.</summary>
    public bool HasOverride { get; init; }

    /// <summary>Native canvas width in pixels of an SDF asset; a unit's size is known only once it renders.</summary>
    public int? Width { get; init; }

    /// <summary>Native canvas height in pixels of an SDF asset; a unit's size is known only once it renders.</summary>
    public int? Height { get; init; }

    /// <summary>Selectable tier or layer keys for this asset.</summary>
    public IReadOnlyList<string> Layers { get; init; } = ["standard", "elite", "champion"];
}
