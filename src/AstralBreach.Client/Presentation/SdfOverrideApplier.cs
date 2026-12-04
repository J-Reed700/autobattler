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
    public static bool ApplyIfPresent(
        PixelCanvas canvas,
        string kind,
        string key,
        string tierKey = "default",
        string? overridesRoot = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (!IsSafeIdentifier(kind) || !IsSafeIdentifier(key))
        {
            return false;
        }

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

    private static bool IsSafeIdentifier(string? value) =>
        !string.IsNullOrWhiteSpace(value) && SafeIdPattern.IsMatch(value);

    private static PixelOverrideSet? TryLoadTierOverride(string filePath, string tierKey)
    {
        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(filePath));
        if (!doc.RootElement.TryGetProperty("tiers", out JsonElement tiers) || tiers.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (!TryGetTierElement(tiers, tierKey, out JsonElement tierEl)
            || !tierEl.TryGetProperty("rgbaLayers", out JsonElement layersEl)
            || layersEl.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        ImmutableArray<RgbaOverrideLayer>.Builder layers = ImmutableArray.CreateBuilder<RgbaOverrideLayer>();
        foreach (JsonElement layerEl in layersEl.EnumerateArray())
        {
            layers.Add(ParseLayer(layerEl));
        }

        return layers.Count == 0 ? null : new PixelOverrideSet([], layers.ToImmutable());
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

    private static RgbaOverrideLayer ParseLayer(JsonElement layerEl)
    {
        string id = ReadString(layerEl, "id", "rgba-1");
        string name = ReadString(layerEl, "name", "RGBA");
        bool visible = !layerEl.TryGetProperty("visible", out JsonElement visEl) || visEl.GetBoolean();
        bool locked = layerEl.TryGetProperty("locked", out JsonElement lckEl) && lckEl.GetBoolean();
        float opacity = layerEl.TryGetProperty("opacity", out JsonElement opEl) ? opEl.GetSingle() : 1f;
        RgbaBlendMode blend = ParseBlendMode(ReadString(layerEl, "blendMode", "normal"));

        ImmutableArray<RgbaOverridePixel>.Builder pixels = ImmutableArray.CreateBuilder<RgbaOverridePixel>();
        if (layerEl.TryGetProperty("pixels", out JsonElement pxArray) && pxArray.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement pxEl in pxArray.EnumerateArray())
            {
                if (TryParsePixel(pxEl, out RgbaOverridePixel pixel))
                {
                    pixels.Add(pixel);
                }
            }
        }

        return new RgbaOverrideLayer(id, name, visible, locked, opacity, blend, pixels.ToImmutable());
    }

    private static bool TryParsePixel(JsonElement pxEl, out RgbaOverridePixel pixel)
    {
        pixel = default;
        if (!pxEl.TryGetProperty("x", out JsonElement xEl) || !pxEl.TryGetProperty("y", out JsonElement yEl))
        {
            return false;
        }

        string raw = pxEl.TryGetProperty("rgba", out JsonElement rgbaEl)
            ? rgbaEl.GetString() ?? string.Empty
            : ReadString(pxEl, "hex", string.Empty);
        if (!TryParseHexRgba(raw, out Rgba32 color))
        {
            return false;
        }

        pixel = new RgbaOverridePixel(xEl.GetInt32(), yEl.GetInt32(), color);
        return true;
    }

    private static bool TryParseHexRgba(string raw, out Rgba32 color)
    {
        color = default;
        ReadOnlySpan<char> s = raw.AsSpan().Trim();
        if (s.StartsWith('#'))
        {
            s = s[1..];
        }

        if (s.Length is not 6 and not 8 || !AllHexDigits(s))
        {
            return false;
        }

        if (!byte.TryParse(s[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r)
            || !byte.TryParse(s[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g)
            || !byte.TryParse(s[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
        {
            return false;
        }

        byte a = 255;
        if (s.Length == 8 && !byte.TryParse(s[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
        {
            return false;
        }

        color = new Rgba32(r, g, b, a);
        return true;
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

    private static RgbaBlendMode ParseBlendMode(string raw)
    {
        string normalized = raw.Trim().ToLowerInvariant();
        return normalized switch
        {
            "" or "normal" => RgbaBlendMode.Normal,
            "multiply" => RgbaBlendMode.Multiply,
            "add" or "screen" => RgbaBlendMode.Add,
            _ => throw new InvalidDataException($"Unknown RGBA blendMode '{raw}'."),
        };
    }

    private static string ReadString(JsonElement el, string prop, string fallback) =>
        el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
            ? val.GetString() ?? fallback
            : fallback;

    private static string? ResolveOverridesRoot(string? explicitRoot)
    {
        if (!string.IsNullOrWhiteSpace(explicitRoot))
        {
            return Directory.Exists(explicitRoot) ? explicitRoot : null;
        }

        foreach (string probe in (string[])[Directory.GetCurrentDirectory(), AppContext.BaseDirectory])
        {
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
