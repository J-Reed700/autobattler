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
internal static class BakedUnitArt
{
    private static readonly Lazy<FrozenDictionary<string, string>> BakedIds = new(ReadManifest);

    /// <summary>
    /// The id the forge baked <paramref name="unitDefId"/>'s art under, matched regardless of case; null when the
    /// forge baked none for it.
    /// </summary>
    public static string? BakedId(string unitDefId) => BakedIds.Value.GetValueOrDefault(unitDefId);

    /// <summary>
    /// The portrait baked under <paramref name="bakedId"/> at <paramref name="tier"/> (1 to 3), scaled up
    /// <paramref name="upscale"/> times by nearest neighbour.
    /// </summary>
    public static ImageTexture Portrait(string bakedId, int tier, int upscale) =>
        Load(UnitForgeAssetPaths.PortraitResPath(bakedId, tier), upscale);

    /// <summary>The card strip baked under <paramref name="bakedId"/>, scaled up <paramref name="upscale"/> times by nearest neighbour.</summary>
    public static ImageTexture Strip(string bakedId, int upscale) =>
        Load(UnitForgeAssetPaths.StripResPath(bakedId), upscale);

    private static ImageTexture Load(string resPath, int upscale)
    {
        var image = new Image();
        Error loaded = image.Load(ProjectSettings.GlobalizePath(resPath));
        if (loaded != Error.Ok)
        {
            throw new InvalidOperationException($"The unit forge's manifest promises {resPath}, which did not load: {loaded}.");
        }

        image.Resize(image.GetWidth() * upscale, image.GetHeight() * upscale, Image.Interpolation.Nearest);
        return ImageTexture.CreateFromImage(image);
    }

    // Keyed regardless of case, so two ids that differ only in case are one unit, and the manifest listing both throws.
    private static FrozenDictionary<string, string> ReadManifest()
    {
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath(UnitForgeAssetPaths.ManifestResPath)));
        return manifest.RootElement.GetProperty("units").EnumerateArray()
            .Select(unit => unit.GetProperty("unitId").GetString()
                ?? throw new InvalidOperationException($"{UnitForgeAssetPaths.ManifestResPath} lists a unit with no id."))
            .ToFrozenDictionary(id => id, id => id, StringComparer.OrdinalIgnoreCase);
    }
}
