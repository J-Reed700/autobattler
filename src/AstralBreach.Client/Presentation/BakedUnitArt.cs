using System.Collections.Frozen;
using System.Text.Json;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The unit portraits and card strips the unit forge baked into the build. The forge's export manifest names the
/// units it baked, and each of them has a standard, an elite and a champion portrait and a strip. A unit id matches
/// regardless of case, as the art catalog matches it, and its files are found under the manifest's own id, so every
/// platform finds the same file. A missing manifest, or a file the manifest promises that will not load, is a broken
/// build and throws.
/// </summary>
internal sealed class BakedUnitArt
{
    private readonly Lazy<FrozenDictionary<string, string>> _bakedIds;
    private readonly Func<string, int, ImageTexture> _loadTexture;

    public BakedUnitArt()
        : this(() => BundledFiles.LoadText(UnitForgeAssetPaths.ManifestResPath), CreateUpscaledTexture)
    {
    }

    internal BakedUnitArt(Func<string> readManifestJson, Func<string, int, ImageTexture> loadTexture)
    {
        ArgumentNullException.ThrowIfNull(readManifestJson);
        ArgumentNullException.ThrowIfNull(loadTexture);
        _bakedIds = new Lazy<FrozenDictionary<string, string>>(() => ReadManifest(readManifestJson()));
        _loadTexture = loadTexture;
    }

    /// <summary>
    /// The id the forge baked <paramref name="unitDefId"/>'s art under, matched regardless of case; null when the
    /// forge baked none for it.
    /// </summary>
    public string? BakedId(string unitDefId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        return _bakedIds.Value.GetValueOrDefault(unitDefId.Trim());
    }

    /// <summary>
    /// The portrait baked under <paramref name="bakedId"/> at <paramref name="tier"/> (1 to 3), scaled up
    /// <paramref name="upscale"/> times by nearest neighbour.
    /// </summary>
    public ImageTexture Portrait(string bakedId, int tier, int upscale) =>
        _loadTexture(UnitForgeAssetPaths.PortraitResPath(bakedId, tier), upscale);

    /// <summary>The card strip baked under <paramref name="bakedId"/>, scaled up <paramref name="upscale"/> times by nearest neighbour.</summary>
    public ImageTexture Strip(string bakedId, int upscale) =>
        _loadTexture(UnitForgeAssetPaths.StripResPath(bakedId), upscale);

    private static ImageTexture CreateUpscaledTexture(string resPath, int upscale)
    {
        Image image = BundledFiles.LoadImage(resPath);
        if (upscale > 1)
        {
            image.Resize(image.GetWidth() * upscale, image.GetHeight() * upscale, Image.Interpolation.Nearest);
        }

        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    // Keyed regardless of case, so two ids that differ only in case are one unit, and the manifest listing both throws.
    private static FrozenDictionary<string, string> ReadManifest(string json)
    {
        using JsonDocument manifest = JsonDocument.Parse(json);
        return manifest.RootElement.GetProperty("units").EnumerateArray()
            .Select(unit =>
            {
                string? id = unit.GetProperty("unitId").GetString();
                return string.IsNullOrWhiteSpace(id)
                    ? throw new InvalidOperationException($"{UnitForgeAssetPaths.ManifestResPath} lists a unit with no id.")
                    : id;
            })
            .ToFrozenDictionary(id => id, id => id, StringComparer.OrdinalIgnoreCase);
    }
}
