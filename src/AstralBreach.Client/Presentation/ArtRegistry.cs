using System.Collections.Generic;
using System.IO;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Thread-safe static cache for unit portraits, backdrops, custom .gdshader resources,
/// and bundled SIL OFL tactical typography fonts.
/// Loads files directly from disk before falling back to <see cref="ResourceLoader"/>
/// so newly added assets work immediately under godot-mono without .import metadata.
/// </summary>
public static class ArtRegistry
{
    private const string TokenPortraitDir = "res://Assets/Tokens";
    private const string BackdropDir = "res://Assets/Backgrounds";
    private const string FontDir = "res://Assets/Fonts";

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

    /// <summary>
    /// Returns the cached portrait texture for a domain <see cref="UnitDefId"/>, or <c>null</c> if unavailable.
    /// </summary>
    public static Texture2D? GetUnitPortrait(UnitDefId unitDefId)
    {
        return string.IsNullOrWhiteSpace(unitDefId.Value)
            ? null
            : GetUnitPortrait(unitDefId.Value);
    }

    /// <summary>
    /// Returns the cached portrait texture for a raw unit definition id, or <c>null</c> if unavailable.
    /// </summary>
    public static Texture2D? GetUnitPortrait(string unitDefId)
    {
        if (string.IsNullOrWhiteSpace(unitDefId))
        {
            return null;
        }

        string trimmed = unitDefId.Trim();
        string fileName = trimmed.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"{trimmed}.png";

        return LoadTextureSafe($"{TokenPortraitDir}/{fileName}");
    }

    /// <summary>
    /// Returns a cached backdrop texture from <c>res://Assets/Backgrounds/{name}.png</c>.
    /// </summary>
    public static Texture2D? GetBackdrop(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        string trimmed = name.Trim();
        string fileName = trimmed.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"{trimmed}.png";

        return LoadTextureSafe($"{BackdropDir}/{fileName}");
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
