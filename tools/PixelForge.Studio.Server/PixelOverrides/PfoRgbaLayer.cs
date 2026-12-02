namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>A named layer of straight-alpha RGBA pixel overrides.</summary>
public sealed class PfoRgbaLayer
{
    /// <summary>Layer identifier.</summary>
    public string Id { get; init; } = "rgba-1";

    /// <summary>Human-readable layer name.</summary>
    public string Name { get; init; } = "RGBA Polish";

    /// <summary>Whether the layer is composited during rendering.</summary>
    public bool Visible { get; init; } = true;

    /// <summary>Whether editing is locked in the Studio UI.</summary>
    public bool Locked { get; init; }

    /// <summary>Layer opacity in <c>[0, 1]</c>.</summary>
    public float Opacity { get; init; } = 1f;

    /// <summary>Compositing blend mode (<c>normal</c>, <c>multiply</c>, <c>add</c>).</summary>
    public string BlendMode { get; init; } = "normal";

    /// <summary>Sparse override pixels in this layer.</summary>
    public List<PfoRgbaPixel> Pixels { get; init; } = [];
}
