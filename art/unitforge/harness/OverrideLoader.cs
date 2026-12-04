using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using PixelForge.Imaging;
using PixelForge.Passes;
using PixelForge.Sdf;
using PixelForge.Shading;
using UnitForge.Harness;

/// <summary>Loads optional non-destructive <c>.pfo.json</c> override files from <c>art/unitforge/overrides/</c>.</summary>
public static partial class OverrideLoader
{
    private static readonly Regex SafeIdPattern = SafeIdRegex();
    private static readonly IReadOnlyDictionary<string, PixelOverrideSet> EmptyMap =
        new Dictionary<string, PixelOverrideSet>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Maps a <see cref="Tier"/> and target canvas size to its <c>.pfo.json</c> tier key.</summary>
    public static string TierKey(Tier tier, int size = 150) =>
        size == 96 && tier == Tier.Standard ? "board_96" : tier.ToString().ToLowerInvariant();

    /// <summary>Resolves the expected <c>.pfo.json</c> path for <paramref name="unitId"/>, or <c>null</c> if invalid.</summary>
    public static string? ResolvePath(string unitId, string? overridesDir = null)
    {
        if (string.IsNullOrWhiteSpace(unitId) || !SafeIdPattern.IsMatch(unitId))
        {
            return null;
        }

        string fileName = $"{unitId}.pfo.json";
        if (!string.IsNullOrWhiteSpace(overridesDir))
        {
            return Path.Combine(overridesDir, fileName);
        }

        return HarnessPaths.ResolveUnitForgePath(
            null,
            Path.Combine("..", "overrides", fileName),
            Path.Combine("overrides", fileName));
    }

    /// <summary>Loads overrides for one <paramref name="src"/> when it belongs to an authored unit; otherwise <c>null</c>.</summary>
    public static PixelOverrideSet? LoadForSource(Source src, int size = 150, string? overridesDir = null)
    {
        ArgumentNullException.ThrowIfNull(src);
        return string.IsNullOrEmpty(src.UnitId) ? null : LoadForTier(src.UnitId, src.UnitTier, size, overridesDir);
    }

    /// <summary>Loads the override set for a specific <paramref name="unitId"/> and <paramref name="tier"/>, or <c>null</c> when absent.</summary>
    public static PixelOverrideSet? LoadForTier(string unitId, Tier tier, int size = 150, string? overridesDir = null) =>
        LoadForTier(unitId, TierKey(tier, size), overridesDir);

    /// <summary>Loads the override set for a specific <paramref name="unitId"/> and tier key, or <c>null</c> when absent.</summary>
    public static PixelOverrideSet? LoadForTier(string unitId, string tierKey, string? overridesDir = null)
    {
        IReadOnlyDictionary<string, PixelOverrideSet> all = LoadAllTiers(unitId, overridesDir);
        if (all.Count == 0 || !all.TryGetValue(tierKey, out PixelOverrideSet? set) || set.IsEmpty)
        {
            return null;
        }

        return set;
    }

    /// <summary>Parses all tiers in <c>art/unitforge/overrides/&lt;unitId&gt;.pfo.json</c>; returns empty when absent.</summary>
    public static IReadOnlyDictionary<string, PixelOverrideSet> LoadAllTiers(string unitId, string? overridesDir = null)
    {
        string? path = ResolvePath(unitId, overridesDir);
        if (path is null || !File.Exists(path))
        {
            return EmptyMap;
        }

        using FileStream stream = File.OpenRead(path);
        using JsonDocument doc = JsonDocument.Parse(stream);
        if (!doc.RootElement.TryGetProperty("tiers", out JsonElement tiers) || tiers.ValueKind != JsonValueKind.Object)
        {
            return EmptyMap;
        }

        var result = new Dictionary<string, PixelOverrideSet>(StringComparer.OrdinalIgnoreCase);
        foreach (JsonProperty prop in tiers.EnumerateObject())
        {
            if (prop.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            PixelOverrideSet parsed = ParseTierElement(prop.Value);
            if (!parsed.IsEmpty)
            {
                result[prop.Name] = parsed;
            }
        }

        return result;
    }

    /// <summary>Parses a single tier JSON object into a <see cref="PixelOverrideSet"/>.</summary>
    public static PixelOverrideSet ParseTierElement(JsonElement tierElement)
    {
        if (tierElement.ValueKind != JsonValueKind.Object)
        {
            return PixelOverrideSet.Empty;
        }

        ImmutableArray<SemanticOverrideLayer> semantic = ParseSemanticLayers(tierElement);
        ImmutableArray<RgbaOverrideLayer> rgba = ParseRgbaLayers(tierElement);
        return new PixelOverrideSet(semantic, rgba);
    }

    private static ImmutableArray<SemanticOverrideLayer> ParseSemanticLayers(JsonElement tierElement)
    {
        if (!tierElement.TryGetProperty("semanticLayers", out JsonElement arr) || arr.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var builder = ImmutableArray.CreateBuilder<SemanticOverrideLayer>();
        foreach (JsonElement el in arr.EnumerateArray())
        {
            if (el.ValueKind == JsonValueKind.Object)
            {
                builder.Add(ParseSemanticLayer(el));
            }
        }

        return builder.ToImmutable();
    }

    private static SemanticOverrideLayer ParseSemanticLayer(JsonElement el)
    {
        string id = ReadString(el, "id");
        string name = ReadString(el, "name");
        OverrideStage stage = ReadString(el, "stage").Equals("post_outline", StringComparison.OrdinalIgnoreCase)
            ? OverrideStage.PostOutline
            : OverrideStage.PreOutline;
        bool visible = ReadBool(el, "visible", true);
        bool locked = ReadBool(el, "locked", false);

        var ops = ImmutableArray.CreateBuilder<SemanticOverrideOp>();
        if (el.TryGetProperty("ops", out JsonElement opsEl) && opsEl.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement opEl in opsEl.EnumerateArray())
            {
                if (TryParseSemanticOp(opEl, out SemanticOverrideOp op))
                {
                    ops.Add(op);
                }
            }
        }

        return new SemanticOverrideLayer(id, name, stage, visible, locked, ops.ToImmutable());
    }

    private static bool TryParseSemanticOp(JsonElement el, out SemanticOverrideOp op)
    {
        op = default;
        if (el.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        int x = ReadInt(el, "x");
        int y = ReadInt(el, "y");
        string kindText = ReadString(el, "op", "set").ToLowerInvariant();
        switch (kindText)
        {
            case "erase":
                op = SemanticOverrideOp.Erase(x, y);
                return true;
            case "delta":
                op = SemanticOverrideOp.Delta(x, y, ReadInt(el, "toneDelta"));
                return true;
            case "set":
                ToneKind toneKind = ReadEnum(el, "kind", ToneKind.Surface);
                MaterialSlot material = ReadEnum(el, "material", MaterialSlot.None);
                int tone = ReadInt(el, "tone");
                op = SemanticOverrideOp.Set(x, y, toneKind, material, tone);
                return true;
            default:
                return false;
        }
    }

    private static ImmutableArray<RgbaOverrideLayer> ParseRgbaLayers(JsonElement tierElement)
    {
        if (!tierElement.TryGetProperty("rgbaLayers", out JsonElement arr) || arr.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var builder = ImmutableArray.CreateBuilder<RgbaOverrideLayer>();
        foreach (JsonElement el in arr.EnumerateArray())
        {
            if (el.ValueKind == JsonValueKind.Object)
            {
                builder.Add(ParseRgbaLayer(el));
            }
        }

        return builder.ToImmutable();
    }

    private static RgbaOverrideLayer ParseRgbaLayer(JsonElement el)
    {
        string id = ReadString(el, "id");
        string name = ReadString(el, "name");
        bool visible = ReadBool(el, "visible", true);
        bool locked = ReadBool(el, "locked", false);
        float opacity = ReadFloat(el, "opacity", 1f);
        RgbaBlendMode blendMode = ParseBlendMode(ReadString(el, "blendMode", "normal"));

        var pixels = ImmutableArray.CreateBuilder<RgbaOverridePixel>();
        if (el.TryGetProperty("pixels", out JsonElement pxEl) && pxEl.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in pxEl.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                string rawColor = item.TryGetProperty("rgba", out _)
                    ? ReadString(item, "rgba")
                    : ReadString(item, "hex");
                if (TryParseHexRgba(rawColor, out Rgba32 color))
                {
                    pixels.Add(new RgbaOverridePixel(ReadInt(item, "x"), ReadInt(item, "y"), color));
                }
            }
        }

        return new RgbaOverrideLayer(id, name, visible, locked, opacity, blendMode, pixels.ToImmutable());
    }

    public static RgbaBlendMode ParseBlendMode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return RgbaBlendMode.Normal;
        }

        return raw.Trim().ToLowerInvariant() switch
        {
            "normal" => RgbaBlendMode.Normal,
            "multiply" => RgbaBlendMode.Multiply,
            "add" or "screen" => RgbaBlendMode.Add,
            _ => throw new InvalidDataException($"Unknown RGBA blendMode '{raw}'."),
        };
    }

    private static bool TryParseHexRgba(string hex, out Rgba32 color)
    {
        color = default;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        ReadOnlySpan<char> span = hex.AsSpan().Trim();
        if (span.StartsWith('#'))
        {
            span = span[1..];
        }

        if (span.Length is not (6 or 8))
        {
            return false;
        }

        foreach (char c in span)
        {
            if (!char.IsAsciiHexDigit(c))
            {
                return false;
            }
        }

        if (!byte.TryParse(span[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r)
            || !byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g)
            || !byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
        {
            return false;
        }

        byte a = 255;
        if (span.Length == 8 && !byte.TryParse(span[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
        {
            return false;
        }

        color = new Rgba32(r, g, b, a);
        return true;
    }

    [GeneratedRegex("^[A-Za-z0-9_-]+$")]
    private static partial Regex SafeIdRegex();

    private static string ReadString(JsonElement el, string prop, string fallback = "") =>
        el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
            ? val.GetString() ?? fallback
            : fallback;

    private static bool ReadBool(JsonElement el, string prop, bool fallback) =>
        el.TryGetProperty(prop, out JsonElement val) && val.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? val.GetBoolean()
            : fallback;

    private static int ReadInt(JsonElement el, string prop, int fallback = 0) =>
        el.TryGetProperty(prop, out JsonElement val) && val.TryGetInt32(out int n) ? n : fallback;

    private static float ReadFloat(JsonElement el, string prop, float fallback = 0f) =>
        el.TryGetProperty(prop, out JsonElement val) && val.TryGetSingle(out float f) ? f : fallback;

    private static TEnum ReadEnum<TEnum>(JsonElement el, string prop, TEnum fallback) where TEnum : struct, Enum =>
        el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
        && Enum.TryParse<TEnum>(val.GetString(), ignoreCase: true, out TEnum parsed)
            ? parsed
            : fallback;
}
