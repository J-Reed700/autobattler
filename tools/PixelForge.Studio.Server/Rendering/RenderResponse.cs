using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Response metadata returned by <c>POST /api/render</c>.</summary>
public sealed class RenderResponse
{
    /// <summary>Cached frame ID for fetching binary channels.</summary>
    public string FrameId { get; init; } = string.Empty;

    /// <summary>Cached 96x96 board frame ID, if rendered.</summary>
    public string? BoardFrameId { get; init; }

    /// <summary>Rendered unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Rendered tier name.</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Width in native art pixels.</summary>
    public int Width { get; init; }

    /// <summary>Height in native art pixels.</summary>
    public int Height { get; init; }

    /// <summary>Board preview width in native pixels.</summary>
    public int BoardWidth { get; init; }

    /// <summary>Board preview height in native pixels.</summary>
    public int BoardHeight { get; init; }

    /// <summary>Available binary channel names on <c>GET /api/render/{frameId}/{channel}</c>.</summary>
    public IReadOnlyList<string> Channels { get; init; } = [];

    /// <summary>Pixel scale metrics.</summary>
    public PixelScaleDto PixelScale { get; init; } = new();

    /// <summary>Framing anchor for drift detection.</summary>
    public PfoAnchorData Anchor { get; init; } = new();

    /// <summary>Resolved OKLCH ramps for materials in the scene palette.</summary>
    public IReadOnlyList<PaletteRampDto> Palette { get; init; } = [];

    /// <summary>Base64-encoded <c>Width * Height * 3</c> byte grid of <c>[ToneKind, MaterialSlot, Tone]</c>.</summary>
    public string ToneGridBase64 { get; init; } = string.Empty;

    /// <summary>Face mark landing summary.</summary>
    public FaceCheckDto FaceCheck { get; init; } = new();

    /// <summary>Automated pixel lint flags with native coordinates.</summary>
    public IReadOnlyList<LintFlagDto> LintFlags { get; init; } = [];

    /// <summary>Anchor drift comparison against saved overrides.</summary>
    public DriftInfoDto DriftInfo { get; init; } = new();
}
