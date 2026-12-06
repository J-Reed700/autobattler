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
    private readonly Func<string, ImageTexture> _loadTexture;

    public BakedUnitArt()
        : this(() => BundledFiles.LoadText(UnitForgeAssetPaths.ManifestResPath), CreateMipmappedTexture)
    {
    }

    internal BakedUnitArt(Func<string> readManifestJson, Func<string, ImageTexture> loadTexture)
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

    /// <summary>The portrait baked under <paramref name="bakedId"/> at <paramref name="tier"/> (1 to 3).</summary>
    public ImageTexture Portrait(string bakedId, int tier) =>
        _loadTexture(UnitForgeAssetPaths.PortraitResPath(bakedId, tier));

    /// <summary>The transparent cutout sprite baked under <paramref name="bakedId"/> at <paramref name="tier"/> (1 to 3).</summary>
    public ImageTexture Cutout(string bakedId, int tier) =>
        _loadTexture(UnitForgeAssetPaths.CutoutResPath(bakedId, tier));

    /// <summary>The card strip baked under <paramref name="bakedId"/>.</summary>
    public ImageTexture Strip(string bakedId) =>
        _loadTexture(UnitForgeAssetPaths.StripResPath(bakedId));

    // Mipmapped so the baked art stays smooth when a card or token draws it far below its baked size.
    private static ImageTexture CreateMipmappedTexture(string resPath)
    {
        Image image = BundledFiles.LoadImage(resPath);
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
