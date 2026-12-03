using AstralBreach.Domain.Primitives;
using AstralBreach.Art.Backdrops;
using AstralBreach.Art.Props.Banners;
using AstralBreach.Art.Props.Emblems;
using AstralBreach.Art.Units;
using Godot;
using PixelForge.Scenery;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Thread-safe cache for generated art (PixelForge unit portraits, map emblems, card banners, backdrops), .gdshader
/// resources and the bundled SIL OFL fonts. No raster art is loaded from disk.
/// </summary>
public static class ArtRegistry
{
    private const string FontDir = "res://Assets/Fonts";

    /// <summary>PixelForge portraits are 80 px; two-times nearest-neighbour keeps them crisp at card and token sizes.</summary>
    private const int PortraitUpscale = 2;

    /// <summary>Map emblems are 64 px; three-times gives the 192 px medallion texture the star chart expects.</summary>
    private const int EmblemUpscale = 3;

    /// <summary>Card banners are 160×80; two-times gives a 320×160 banner (and 640×100 strips).</summary>
    private const int BannerUpscale = 2;

    /// <summary>Texture metadata: the wide strip render of a portrait or diorama, for banners much wider than 2:1.</summary>
    private const string StripMeta = "pixelforge_strip";

    private static readonly object CacheLock = new();
    private static readonly Dictionary<string, Texture2D?> TextureCache = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, Shader?> ShaderCache = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, Font?> FontCache = new(StringComparer.Ordinal);

    public static Font? DisplayFont => LoadFontSafe("ChakraPetch-SemiBold.ttf");
    public static Font? DisplayBoldFont => LoadFontSafe("ChakraPetch-Bold.ttf");
    public static Font? BodyFont => LoadFontSafe("Barlow-Regular.ttf");
    public static Font? BodyMediumFont => LoadFontSafe("Barlow-Medium.ttf");
    public static Font? BodySemiBoldFont => LoadFontSafe("Barlow-SemiBold.ttf");
    public static Font? MonoFont => LoadFontSafe("IBMPlexMono-Medium.ttf");
    public static Font? MonoBoldFont => LoadFontSafe("IBMPlexMono-SemiBold.ttf");

    /// <summary>Returns the cached PixelForge portrait for a domain <see cref="UnitDefId"/> at standard tier.</summary>
    public static Texture2D? GetUnitPortrait(UnitDefId unitDefId) =>
        GetUnitPortrait(unitDefId, tier: 1);

    /// <summary>Returns the cached PixelForge portrait for a domain <see cref="UnitDefId"/> and <paramref name="tier"/>.</summary>
    public static Texture2D? GetUnitPortrait(UnitDefId unitDefId, int tier) =>
        string.IsNullOrWhiteSpace(unitDefId.Value) ? null : GetUnitPortrait(unitDefId.Value, tier);

    /// <summary>
    /// Returns the cached PixelForge portrait for a raw unit definition id at standard tier: prefers baked
    /// UnitForge assets under <c>res://Assets/Units</c>, falling back to the runtime SDF renderer.
    /// </summary>
    public static Texture2D? GetUnitPortrait(string unitDefId) =>
        GetUnitPortrait(unitDefId, tier: 1);

    /// <summary>
    /// Returns the cached PixelForge portrait for a raw unit definition id and <paramref name="tier"/> (<c>1..3</c>).
    /// </summary>
    public static Texture2D? GetUnitPortrait(string unitDefId, int tier)
    {
        if (string.IsNullOrWhiteSpace(unitDefId))
        {
            return null;
        }

        string id = unitDefId.Trim();
        int clampedTier = Math.Clamp(tier, 1, 3);
        return GetOrGenerateTexture($"pixelforge:unit:{id}:t{clampedTier}", () => Portrait(id, clampedTier));
    }

    /// <summary>
    /// Returns the cached PixelForge vista for a backdrop key as its three parallax layers (with any saved
    /// Studio <c>.pfo.json</c> overrides applied).
    /// </summary>
    public static BackdropTextures GetBackdrop(string key)
    {
        string prefix = $"pixelforge:backdrop:{key}:";
        lock (CacheLock)
        {
            if (TextureCache.TryGetValue(prefix + "sky", out Texture2D? sky) && sky is not null)
            {
                return new BackdropTextures(sky, TextureCache[prefix + "far"]!, TextureCache[prefix + "near"]!);
            }
        }

        PixelBackdrop backdrop = BackdropRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(backdrop.Sky, "backdrop", key, "sky");
        SdfOverrideApplier.ApplyIfPresent(backdrop.Far, "backdrop", key, "far");
        SdfOverrideApplier.ApplyIfPresent(backdrop.Near, "backdrop", key, "near");
        var textures = new BackdropTextures(PixelArtTexture.From(backdrop.Sky, 1), PixelArtTexture.From(backdrop.Far, 1), PixelArtTexture.From(backdrop.Near, 1));
        lock (CacheLock)
        {
            TextureCache[prefix + "sky"] = textures.Sky;
            TextureCache[prefix + "far"] = textures.Far;
            TextureCache[prefix + "near"] = textures.Near;
        }

        return textures;
    }

    /// <summary>Returns the cached PixelForge medallion for a map node icon key (with optional overrides).</summary>
    public static Texture2D? GetMapIcon(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? null
            : GetOrGenerateTexture($"pixelforge:map:{name.Trim()}", () => MapEmblem(name.Trim()));

    /// <summary>Returns the cached PixelForge diorama banner for a card or relic art key (with optional overrides).</summary>
    public static Texture2D? GetCardArt(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? null
            : GetOrGenerateTexture($"pixelforge:card:{name.Trim()}", () => CardArt(name.Trim()));

    /// <summary>The texture a wide banner should show: the art's strip render if it has one, else the texture itself.</summary>
    public static Texture2D WideVariant(Texture2D texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        return texture.HasMeta(StripMeta) ? texture.GetMeta(StripMeta).As<Texture2D>() : texture;
    }

    private static Texture2D Portrait(string unitDefId, int tier)
    {
        ImageTexture? baked = LoadPixelArtTextureUncached(UnitForgeAssetPaths.PortraitResPath(unitDefId, tier), PortraitUpscale)
            ?? (tier != 1 ? LoadPixelArtTextureUncached(UnitForgeAssetPaths.PortraitResPath(unitDefId, 1), PortraitUpscale) : null);
        if (baked is not null)
        {
            ImageTexture strip = LoadPixelArtTextureUncached(UnitForgeAssetPaths.StripResPath(unitDefId), BannerUpscale) ?? baked;
            baked.SetMeta(StripMeta, strip);
            return baked;
        }

        ImageTexture fallback = PixelArtTexture.From(UnitPortraitRenderer.RenderPortrait(unitDefId), PortraitUpscale);
        fallback.SetMeta(StripMeta, PixelArtTexture.From(UnitPortraitRenderer.RenderStrip(unitDefId), BannerUpscale));
        return fallback;
    }

    private static Texture2D MapEmblem(string key)
    {
        PixelForge.Imaging.PixelCanvas canvas = MapEmblemRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", key, "default");
        return PixelArtTexture.From(canvas, EmblemUpscale);
    }

    private static Texture2D CardArt(string key)
    {
        PixelForge.Imaging.PixelCanvas banner = CardArtRenderer.Render(key);
        SdfOverrideApplier.ApplyIfPresent(banner, "card", key, "default");
        ImageTexture texture = PixelArtTexture.From(banner, BannerUpscale);

        PixelForge.Imaging.PixelCanvas strip = CardArtRenderer.Render(key, CardArtFormat.Strip);
        SdfOverrideApplier.ApplyIfPresent(strip, "card", key, "strip");
        texture.SetMeta(StripMeta, PixelArtTexture.From(strip, BannerUpscale));
        return texture;
    }

    private static Texture2D? GetOrGenerateTexture(string key, Func<Texture2D> factory)
    {
        lock (CacheLock)
        {
            if (TextureCache.TryGetValue(key, out Texture2D? cached))
            {
                return cached;
            }
        }

        Texture2D created = factory();
        lock (CacheLock)
        {
            if (TextureCache.TryGetValue(key, out Texture2D? existing))
            {
                return existing;
            }

            TextureCache[key] = created;
            return created;
        }
    }

    /// <summary>
    /// Loads and caches a bundled TTF/OTF <see cref="Font"/> from <c>res://Assets/Fonts/{fileName}</c>.
    /// </summary>
    public static Font? LoadFontSafe(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return ThemeDB.FallbackFont;
        }

        string resPath = fileName.StartsWith("res://", StringComparison.Ordinal)
            ? fileName
            : $"{FontDir}/{fileName.Trim()}";

        lock (CacheLock)
        {
            if (FontCache.TryGetValue(resPath, out Font? cached))
            {
                return cached ?? ThemeDB.FallbackFont;
            }
        }

        Font? loaded = LoadFontUncached(resPath);

        lock (CacheLock)
        {
            if (FontCache.TryGetValue(resPath, out Font? existing))
            {
                return existing ?? ThemeDB.FallbackFont;
            }

            FontCache[resPath] = loaded;
            return loaded ?? ThemeDB.FallbackFont;
        }
    }

    /// <summary>
    /// Loads and caches a <see cref="Shader"/> from its <c>.gdshader</c> source file so it works
    /// reliably in both headless and runtime modes without requiring editor import metadata.
    /// </summary>
    public static Shader? LoadShaderSafe(string resPath)
    {
        if (string.IsNullOrWhiteSpace(resPath))
        {
            return null;
        }

        lock (CacheLock)
        {
            if (ShaderCache.TryGetValue(resPath, out Shader? cached))
            {
                return cached;
            }
        }

        Shader? loaded = LoadShaderUncached(resPath);

        lock (CacheLock)
        {
            if (ShaderCache.TryGetValue(resPath, out Shader? existing))
            {
                return existing;
            }

            ShaderCache[resPath] = loaded;
            return loaded;
        }
    }

    private static ImageTexture? LoadPixelArtTextureUncached(string resPath, int upscale)
    {
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (string.IsNullOrEmpty(absPath) || !File.Exists(absPath))
        {
            return null;
        }

        var img = new Image();
        if (img.Load(absPath) != Error.Ok)
        {
            return null;
        }

        if (upscale > 1)
        {
            img.Resize(img.GetWidth() * upscale, img.GetHeight() * upscale, Image.Interpolation.Nearest);
        }

        return ImageTexture.CreateFromImage(img);
    }

    private static Shader? LoadShaderUncached(string resPath)
    {
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (!string.IsNullOrEmpty(absPath) && File.Exists(absPath))
        {
            string code = File.ReadAllText(absPath);
            if (!string.IsNullOrWhiteSpace(code))
            {
                return new Shader { Code = code };
            }
        }

        return ResourceLoader.Exists(resPath)
            ? ResourceLoader.Load<Shader>(resPath)
            : null;
    }

    private static Font? LoadFontUncached(string resPath)
    {
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (!string.IsNullOrEmpty(absPath) && File.Exists(absPath))
        {
            var fontFile = new FontFile();
            if (fontFile.LoadDynamicFont(absPath) == Error.Ok)
            {
                fontFile.Antialiasing = TextServer.FontAntialiasing.Gray;
                fontFile.SubpixelPositioning = TextServer.SubpixelPositioning.Auto;
                return fontFile;
            }
        }

        return ResourceLoader.Exists(resPath)
            ? ResourceLoader.Load<Font>(resPath)
            : null;
    }
}
