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

    /// <summary>Returns the cached PixelForge portrait for a domain <see cref="UnitDefId"/>.</summary>
    public static Texture2D? GetUnitPortrait(UnitDefId unitDefId) =>
        string.IsNullOrWhiteSpace(unitDefId.Value) ? null : GetUnitPortrait(unitDefId.Value);

    /// <summary>
    /// Returns the cached PixelForge portrait for a raw unit definition id: the unit's 3D recipe raymarched and
    /// shaded as 2.5D pixel art on its faction backdrop.
    /// </summary>
    public static Texture2D? GetUnitPortrait(string unitDefId) =>
        string.IsNullOrWhiteSpace(unitDefId)
            ? null
            : GetOrGenerateTexture($"pixelforge:unit:{unitDefId.Trim()}", () => Portrait(unitDefId.Trim()));

    /// <summary>
    /// Returns the cached PixelForge vista for a backdrop key as its three parallax layers. The layers stay at
    /// native resolution; <see cref="ProceduralBackdropLibrary"/> draws them with nearest filtering.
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
        var textures = new BackdropTextures(PixelArtTexture.From(backdrop.Sky, 1), PixelArtTexture.From(backdrop.Far, 1), PixelArtTexture.From(backdrop.Near, 1));
        lock (CacheLock)
        {
            TextureCache[prefix + "sky"] = textures.Sky;
            TextureCache[prefix + "far"] = textures.Far;
            TextureCache[prefix + "near"] = textures.Near;
        }

        return textures;
    }

    /// <summary>Returns the cached PixelForge medallion for a map node icon key: the node's 3D emblem on a coin face.</summary>
    public static Texture2D? GetMapIcon(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? null
            : GetOrGenerateTexture($"pixelforge:map:{name.Trim()}", () => PixelArtTexture.From(MapEmblemRenderer.Render(name.Trim()), EmblemUpscale));

    /// <summary>Returns the cached PixelForge diorama banner for a card or relic art key.</summary>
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

    private static Texture2D Portrait(string unitDefId)
    {
        ImageTexture texture = PixelArtTexture.From(UnitPortraitRenderer.RenderPortrait(unitDefId), PortraitUpscale);
        texture.SetMeta(StripMeta, PixelArtTexture.From(UnitPortraitRenderer.RenderStrip(unitDefId), BannerUpscale));
        return texture;
    }

    private static Texture2D CardArt(string key)
    {
        ImageTexture texture = PixelArtTexture.From(CardArtRenderer.Render(key), BannerUpscale);
        texture.SetMeta(StripMeta, PixelArtTexture.From(CardArtRenderer.Render(key, CardArtFormat.Strip), BannerUpscale));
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
    /// Safely loads and caches a <see cref="Texture2D"/> from disk first via <see cref="Image.Load"/>
    /// (with mipmaps generated), then falls back to <see cref="ResourceLoader"/>.
    /// </summary>
    public static Texture2D? LoadTextureSafe(string resPath)
    {
        if (string.IsNullOrWhiteSpace(resPath))
        {
            return null;
        }

        lock (CacheLock)
        {
            if (TextureCache.TryGetValue(resPath, out Texture2D? cached))
            {
                return cached;
            }
        }

        Texture2D? loaded = LoadTextureUncached(resPath);

        lock (CacheLock)
        {
            if (TextureCache.TryGetValue(resPath, out Texture2D? existing))
            {
                return existing;
            }

            TextureCache[resPath] = loaded;
            return loaded;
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

    private static Texture2D? LoadTextureUncached(string resPath)
    {
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (!string.IsNullOrEmpty(absPath) && File.Exists(absPath))
        {
            var img = new Image();
            if (img.Load(absPath) == Error.Ok)
            {
                img.GenerateMipmaps();
                return ImageTexture.CreateFromImage(img);
            }
        }

        return ResourceLoader.Exists(resPath)
            ? ResourceLoader.Load<Texture2D>(resPath)
            : null;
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
