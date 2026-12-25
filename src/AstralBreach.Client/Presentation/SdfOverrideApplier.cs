using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using PixelForge.Imaging;
using PixelForge.Passes;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Stateless reader that applies PixelForge Studio <c>.pfo.json</c> RGBA pixel overrides onto
/// procedurally generated SDF canvases (<c>emblem</c>, <c>card</c>, <c>backdrop</c>) when present on disk.
/// </summary>
public static partial class SdfOverrideApplier
{
    private static readonly Regex SafeIdPattern = SafeIdRegex();

    /// <summary>Applies any saved RGBA overrides for (<paramref name="kind"/>, <paramref name="key"/>, <paramref name="tierKey"/>) to <paramref name="canvas"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="kind"/> or <paramref name="key"/> contains unsupported characters or is blank.</exception>
    /// <exception cref="DirectoryNotFoundException">An explicit <paramref name="overridesRoot"/> does not exist.</exception>
    /// <exception cref="InvalidDataException">The override file is malformed.</exception>
    public static bool ApplyIfPresent(
        PixelCanvas canvas,
        string kind,
        string key,
        string tierKey = "default",
        string? overridesRoot = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        RequireSafeIdentifier(kind, nameof(kind));
        RequireSafeIdentifier(key, nameof(key));

        string? root = ResolveOverridesRoot(overridesRoot);
        if (root is null)
        {
            return false;
        }

        string file = UnitForgeAssetPaths.OverrideFilePath(root, kind, key);
        if (!File.Exists(file))
        {
            return false;
        }

        PixelOverrideSet? set = TryLoadTierOverride(file, tierKey);
        if (set is null || set.IsEmpty)
        {
            return false;
        }

        OverridePass.ApplyRgba(canvas, set);
        return true;
    }

    private static void RequireSafeIdentifier(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value) || !SafeIdPattern.IsMatch(value))
        {
            throw new ArgumentException($"Override {paramName} '{value}' must match ^[A-Za-z0-9_-]+$.", paramName);
        }
    }

    private static PixelOverrideSet? TryLoadTierOverride(string filePath, string tierKey)
    {
        using JsonDocument doc = ParseDocument(filePath);
        if (!doc.RootElement.TryGetProperty("tiers", out JsonElement tiers) || tiers.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"Override file '{filePath}' is missing a 'tiers' object.");
        }

        if (!TryGetTierElement(tiers, tierKey, out JsonElement tierEl))
        {
            return null;
        }

        if (!tierEl.TryGetProperty("rgbaLayers", out JsonElement layersEl) || layersEl.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException($"Override tier '{tierKey}' in '{filePath}' is missing an 'rgbaLayers' array.");
        }

        ImmutableArray<RgbaOverrideLayer>.Builder layers = ImmutableArray.CreateBuilder<RgbaOverrideLayer>();
        foreach (JsonElement layerEl in layersEl.EnumerateArray())
        {
            layers.Add(ParseLayer(layerEl, filePath));
        }

        return layers.Count == 0 ? null : new PixelOverrideSet([], layers.ToImmutable());
    }

    private static JsonDocument ParseDocument(string filePath)
    {
        try
        {
            return JsonDocument.Parse(File.ReadAllText(filePath));
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Override file '{filePath}' contains invalid JSON.", ex);
        }
    }

    private static bool TryGetTierElement(JsonElement tiers, string tierKey, out JsonElement tierEl)
    {
        if (tiers.TryGetProperty(tierKey, out tierEl) && tierEl.ValueKind == JsonValueKind.Object)
        {
            return true;
        }

        if (string.Equals(tierKey, "default", StringComparison.OrdinalIgnoreCase)
            && tiers.TryGetProperty("standard", out tierEl)
            && tierEl.ValueKind == JsonValueKind.Object)
        {
            return true;
        }

        tierEl = default;
        return false;
    }

    private static RgbaOverrideLayer ParseLayer(JsonElement layerEl, string filePath)
    {
        if (layerEl.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"Override layer in '{filePath}' must be a JSON object.");
        }

        string id = ReadString(layerEl, "id", "rgba-1");
        string name = ReadString(layerEl, "name", "RGBA");
        bool visible = !layerEl.TryGetProperty("visible", out JsonElement visEl) || visEl.GetBoolean();
        bool locked = layerEl.TryGetProperty("locked", out JsonElement lckEl) && lckEl.GetBoolean();
        float opacity = layerEl.TryGetProperty("opacity", out JsonElement opEl) ? opEl.GetSingle() : 1f;
        RgbaBlendMode blend = ParseBlendMode(ReadString(layerEl, "blendMode", "normal"));
        ImmutableArray<RgbaOverridePixel> pixels = ParsePixels(layerEl, filePath);
        return new RgbaOverrideLayer(id, name, visible, locked, opacity, blend, pixels);
    }

    private static ImmutableArray<RgbaOverridePixel> ParsePixels(JsonElement layerEl, string filePath)
    {
        if (!layerEl.TryGetProperty("pixels", out JsonElement pxArray))
        {
            return [];
        }

        if (pxArray.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException($"Override layer 'pixels' in '{filePath}' must be an array.");
        }

        ImmutableArray<RgbaOverridePixel>.Builder pixels = ImmutableArray.CreateBuilder<RgbaOverridePixel>();
        foreach (JsonElement pxEl in pxArray.EnumerateArray())
        {
            pixels.Add(ParsePixel(pxEl, filePath));
        }

        return pixels.ToImmutable();
    }

    private static RgbaOverridePixel ParsePixel(JsonElement pxEl, string filePath)
    {
        if (pxEl.ValueKind != JsonValueKind.Object
            || !pxEl.TryGetProperty("x", out JsonElement xEl)
            || !pxEl.TryGetProperty("y", out JsonElement yEl))
        {
            throw new InvalidDataException($"Override pixel in '{filePath}' must be an object with integer 'x' and 'y'.");
        }

        string raw = pxEl.TryGetProperty("rgba", out JsonElement rgbaEl) && rgbaEl.ValueKind == JsonValueKind.String
            ? rgbaEl.GetString() ?? string.Empty
            : ReadString(pxEl, "hex", string.Empty);
        Rgba32 color = ParseHexRgba(raw, filePath);
        return new RgbaOverridePixel(xEl.GetInt32(), yEl.GetInt32(), color);
    }

    private static Rgba32 ParseHexRgba(string raw, string filePath)
    {
        ReadOnlySpan<char> s = raw.AsSpan().Trim();
        if (s.StartsWith('#'))
        {
            s = s[1..];
        }

        if (s.Length is not 6 and not 8 || !AllHexDigits(s))
        {
            throw new InvalidDataException($"Invalid RGBA hex '{raw}' in '{filePath}'.");
        }

        byte r = byte.Parse(s[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        byte g = byte.Parse(s[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        byte b = byte.Parse(s[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        byte a = s.Length == 8 ? byte.Parse(s[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture) : (byte)255;
        return new Rgba32(r, g, b, a);
    }

    private static bool AllHexDigits(ReadOnlySpan<char> span)
    {
        foreach (char c in span)
        {
            if (!char.IsAsciiHexDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    private static RgbaBlendMode ParseBlendMode(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "" or "normal" => RgbaBlendMode.Normal,
        "multiply" => RgbaBlendMode.Multiply,
        "add" or "screen" => RgbaBlendMode.Add,
        _ => throw new InvalidDataException($"Unknown RGBA blendMode '{raw}'."),
    };

    private static string ReadString(JsonElement el, string prop, string fallback) =>
        el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
            ? val.GetString() ?? fallback
            : fallback;

    private static string? ResolveOverridesRoot(string? explicitRoot)
    {
        if (!string.IsNullOrWhiteSpace(explicitRoot))
        {
            return Directory.Exists(explicitRoot)
                ? explicitRoot
                : throw new DirectoryNotFoundException($"Override root directory '{explicitRoot}' does not exist.");
        }

        string cwd = Directory.GetCurrentDirectory();
        string baseDir = AppContext.BaseDirectory;
        string?[] probes = string.Equals(cwd, baseDir, StringComparison.Ordinal) ? [cwd] : [cwd, baseDir];
        foreach (string? probe in probes)
        {
            if (probe is null)
            {
                continue;
            }

            for (DirectoryInfo? dir = new(probe); dir is not null; dir = dir.Parent)
            {
                string candidate = Path.Combine(dir.FullName, "data", "art_overrides");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    [GeneratedRegex("^[A-Za-z0-9_-]+$")]
    private static partial Regex SafeIdRegex();
}
