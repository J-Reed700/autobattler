using PixelForge.Studio.Server.Imaging;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Applies <see cref="PfoTierData"/> RGBA override layers to rendered SDF buffers.</summary>
public sealed class OverrideApplier
{
    /// <summary>Composites visible <see cref="PfoRgbaLayer"/> entries onto <paramref name="rgbaBytes"/> in-place.</summary>
    public void ApplyRgba(byte[] rgbaBytes, int width, int height, PfoTierData? tierData)
    {
        ArgumentNullException.ThrowIfNull(rgbaBytes);
        if (tierData is null || tierData.RgbaLayers.Count == 0 || width <= 0 || height <= 0)
        {
            return;
        }

        foreach (PfoRgbaLayer layer in tierData.RgbaLayers)
        {
            if (!layer.Visible || layer.Opacity <= 0f)
            {
                continue;
            }

            foreach (PfoRgbaPixel px in layer.Pixels)
            {
                RgbaBlending.BlendHexPixel(rgbaBytes, width, px.X, px.Y, px.Rgba, layer.Opacity, layer.BlendMode);
            }
        }
    }
}
