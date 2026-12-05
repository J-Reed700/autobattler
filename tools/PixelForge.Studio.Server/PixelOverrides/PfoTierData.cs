using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Override layers and framing anchor for one unit tier.</summary>
public sealed class PfoTierData
{
    /// <summary>The canvas the layers were painted on.</summary>
    public required CanvasSize CanvasSize { get; init; }

    /// <summary>Framing anchor recorded when the overrides were authored.</summary>
    public PfoAnchorData? Anchor { get; init; }

    /// <summary>Ordered list of semantic <c>ToneMap</c> override layers.</summary>
    public List<PfoSemanticLayer> SemanticLayers { get; init; } = [];

    /// <summary>Ordered list of final-mile RGBA paint layers.</summary>
    public List<PfoRgbaLayer> RgbaLayers { get; init; } = [];
}
