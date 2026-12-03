using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Raw output produced by executing the UnitForge render pipeline for one frame.</summary>
public sealed class HarnessRenderResult
{
    /// <summary>Frame width in pixels.</summary>
    public int Width { get; init; }

    /// <summary>Frame height in pixels.</summary>
    public int Height { get; init; }

    /// <summary>Pre-encoded channel byte buffers keyed by channel name.</summary>
    public Dictionary<string, byte[]> Channels { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Raw 3-byte-per-pixel <c>[ToneKind, MaterialSlot, Tone]</c> grid.</summary>
    public byte[] ToneGrid { get; init; } = [];

    /// <summary>Pixel world size in meters per pixel.</summary>
    public float PixelWorldSize { get; init; }

    /// <summary>Resolved OKLCH palette ramps.</summary>
    public IReadOnlyList<PaletteRampDto> Palette { get; init; } = [];

    /// <summary>Computed anchor metadata.</summary>
    public PfoAnchorData Anchor { get; init; } = new();

    /// <summary>Face check audit summary.</summary>
    public FaceCheckDto FaceCheck { get; init; } = new();

    /// <summary>Live pixel lint findings for this frame.</summary>
    public IReadOnlyList<LintFlagDto> LintFlags { get; init; } = [];
}
