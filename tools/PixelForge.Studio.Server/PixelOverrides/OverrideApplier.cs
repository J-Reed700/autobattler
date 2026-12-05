using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Applies <see cref="PfoTierData"/> RGBA override layers to rendered SDF buffers.</summary>
public sealed class OverrideApplier
{
    /// <summary>
    /// Composites the visible layers of <paramref name="tierData"/> onto <paramref name="rgbaBytes"/>, a render of
    /// <paramref name="render"/>. Painted pixels are coordinates on the canvas they were painted on, so overrides painted on
    /// another canvas are refused, naming the asset, the tier and both sizes, rather than painted shifted.
    /// </summary>
    public void ApplyRgba(byte[] rgbaBytes, CanvasSize render, PfoTierData tierData, string assetId, string tierKey)
    {
        ArgumentNullException.ThrowIfNull(rgbaBytes);
        ArgumentNullException.ThrowIfNull(render);
        ArgumentNullException.ThrowIfNull(tierData);
        if (tierData.CanvasSize != render)
        {
            throw new ArgumentException(
                $"The overrides of {assetId}'s {tierKey} tier were painted on a {tierData.CanvasSize} canvas, but the render is {render}.");
        }

        foreach (PfoRgbaLayer layer in tierData.RgbaLayers)
        {
            if (!layer.Visible || layer.Opacity <= 0f)
            {
                continue;
            }

            foreach (PfoRgbaPixel px in layer.Pixels)
            {
                RgbaBlending.BlendHexPixel(rgbaBytes, render.Width, px.X, px.Y, px.Rgba, layer.Opacity, layer.BlendMode);
            }
        }
    }
}
