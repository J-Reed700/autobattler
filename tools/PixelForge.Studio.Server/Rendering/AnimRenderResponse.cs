namespace PixelForge.Studio.Server.Rendering;

/// <summary>Response returned by <c>POST /api/render/anim</c> containing cached frame IDs.</summary>
public sealed class AnimRenderResponse
{
    /// <summary>Rendered unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Rendered tier name.</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Animation clip actually rendered.</summary>
    public string Clip { get; init; } = string.Empty;

    /// <summary>Common selectable animation clip names.</summary>
    public IReadOnlyList<string> AvailableClips { get; init; } = [];

    /// <summary>Frame width in native pixels.</summary>
    public int Width { get; init; }

    /// <summary>Frame height in native pixels.</summary>
    public int Height { get; init; }

    /// <summary>Total frame count.</summary>
    public int Frames { get; init; }

    /// <summary>Normalized phase values in <c>[0, 1)</c> for each frame.</summary>
    public IReadOnlyList<float> Phases { get; init; } = [];

    /// <summary>Cached frame IDs fetchable via <c>GET /api/render/{frameId}/final</c>.</summary>
    public IReadOnlyList<string> FrameIds { get; init; } = [];

    /// <summary>Optional fallback warning when the requested clip was unavailable.</summary>
    public string? Warning { get; init; }
}
