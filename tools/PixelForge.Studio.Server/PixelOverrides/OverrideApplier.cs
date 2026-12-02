using System.Globalization;
using System.Reflection;
using PixelForge.Studio.Server.Rendering;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Applies <see cref="PfoTierData"/> semantic and RGBA override layers to rendered buffers.</summary>
public sealed class OverrideApplier
{
    /// <summary>Applies visible semantic layers matching <paramref name="stage"/> onto <paramref name="toneMap"/>.</summary>
    public void ApplySemantic(
        HarnessPipelineContext ctx,
        object toneMap,
        object scenePalette,
        PfoTierData? tierData,
        string stage)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(toneMap);
        ArgumentNullException.ThrowIfNull(scenePalette);
        if (tierData is null || tierData.SemanticLayers.Count == 0)
        {
            return;
        }

        ToneMapAccessor accessor = new(ctx, toneMap, scenePalette);
        foreach (PfoSemanticLayer layer in tierData.SemanticLayers)
        {
            if (!layer.Visible || !string.Equals(layer.Stage, stage, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (PfoSemanticOp op in layer.Ops)
            {
                ApplyOp(accessor, op);
            }
        }
    }

    /// <summary>Composites visible <see cref="PfoRgbaLayer"/> entries onto <paramref name="rgbaBytes"/> in-place.</summary>
    public void ApplyRgba(byte[] rgbaBytes, int width, int height, PfoTierData? tierData)
    {
        ArgumentNullException.ThrowIfNull(rgbaBytes);
        if (tierData is null || tierData.RgbaLayers.Count == 0)
        {
            return;
        }

        foreach (PfoRgbaLayer layer in tierData.RgbaLayers)
        {
            if (!layer.Visible || layer.Opacity <= 0f)
            {
                continue;
            }

            float opacity = Math.Clamp(layer.Opacity, 0f, 1f);
            foreach (PfoRgbaPixel px in layer.Pixels)
            {
                ApplyRgbaPixel(rgbaBytes, width, height, px, opacity, layer.BlendMode);
            }
        }
    }

    private static void ApplyOp(ToneMapAccessor accessor, PfoSemanticOp op)
    {
        if (op.X < 0 || op.Y < 0 || op.X >= accessor.Width || op.Y >= accessor.Height)
        {
            return;
        }

        if (string.Equals(op.Op, "erase", StringComparison.OrdinalIgnoreCase))
        {
            accessor.SetTexel(op.X, op.Y, accessor.EmptyTexel);
            return;
        }

        if (string.Equals(op.Op, "delta", StringComparison.OrdinalIgnoreCase))
        {
            ApplyDelta(accessor, op);
            return;
        }

        ApplySet(accessor, op);
    }

    private static void ApplyDelta(ToneMapAccessor accessor, PfoSemanticOp op)
    {
        object current = accessor.GetTexel(op.X, op.Y);
        object kind = accessor.GetKind(current);
        if (Convert.ToInt32(kind, CultureInfo.InvariantCulture) == 0)
        {
            return;
        }

        object material = accessor.GetMaterial(current);
        int oldTone = accessor.GetTone(current);
        int maxTone = Math.Max(0, accessor.GetRampCount(material) - 1);
        int newTone = Math.Clamp(oldTone + (op.ToneDelta ?? 0), 0, maxTone);
        accessor.SetTexel(op.X, op.Y, accessor.CreateTexel(kind, material, newTone));
    }

    private static void ApplySet(ToneMapAccessor accessor, PfoSemanticOp op)
    {
        if (!Enum.TryParse(accessor.Context.ToneKindType, op.Kind ?? "Surface", true, out object? kind) ||
            !Enum.TryParse(accessor.Context.MaterialSlotType, op.Material ?? "Armor", true, out object? mat))
        {
            return;
        }

        int maxTone = Math.Max(0, accessor.GetRampCount(mat!) - 1);
        int tone = Math.Clamp(op.Tone ?? 2, 0, maxTone);
        accessor.SetTexel(op.X, op.Y, accessor.CreateTexel(kind!, mat!, tone));
    }

    private static void ApplyRgbaPixel(
        byte[] rgbaBytes,
        int width,
        int height,
        PfoRgbaPixel px,
        float opacity,
        string blendMode)
    {
        if (px.X < 0 || px.Y < 0 || px.X >= width || px.Y >= height || !TryParseHexRgba(px.Rgba, out byte sr, out byte sg, out byte sb, out byte sa))
        {
            return;
        }

        int idx = ((px.Y * width) + px.X) * 4;
        float alpha = (sa / 255f) * opacity;
        if (alpha <= 0f)
        {
            return;
        }

        (byte br, byte bg, byte bb) = BlendChannel(sr, sg, sb, rgbaBytes[idx], rgbaBytes[idx + 1], rgbaBytes[idx + 2], blendMode);
        float da = rgbaBytes[idx + 3] / 255f;
        float outA = alpha + (da * (1f - alpha));
        if (outA <= 0f)
        {
            return;
        }

        rgbaBytes[idx] = ClampByte(((br * alpha) + (rgbaBytes[idx] * da * (1f - alpha))) / outA);
        rgbaBytes[idx + 1] = ClampByte(((bg * alpha) + (rgbaBytes[idx + 1] * da * (1f - alpha))) / outA);
        rgbaBytes[idx + 2] = ClampByte(((bb * alpha) + (rgbaBytes[idx + 2] * da * (1f - alpha))) / outA);
        rgbaBytes[idx + 3] = ClampByte(outA * 255f);
    }

    private static (byte R, byte G, byte B) BlendChannel(byte sr, byte sg, byte sb, byte dr, byte dg, byte db, string blendMode)
    {
        if (string.Equals(blendMode, "multiply", StringComparison.OrdinalIgnoreCase))
        {
            return ((byte)((sr * dr) / 255), (byte)((sg * dg) / 255), (byte)((sb * db) / 255));
        }

        if (string.Equals(blendMode, "add", StringComparison.OrdinalIgnoreCase))
        {
            return ((byte)Math.Min(255, sr + dr), (byte)Math.Min(255, sg + dg), (byte)Math.Min(255, sb + db));
        }

        return (sr, sg, sb);
    }

    private static bool TryParseHexRgba(string hex, out byte r, out byte g, out byte b, out byte a)
    {
        r = g = b = a = 0;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        ReadOnlySpan<char> span = hex.AsSpan().Trim();
        if (span.StartsWith("#", StringComparison.Ordinal))
        {
            span = span[1..];
        }

        if (span.Length is not (6 or 8))
        {
            return false;
        }

        if (!byte.TryParse(span[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) ||
            !byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g) ||
            !byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
        {
            return false;
        }

        a = span.Length == 8 && byte.TryParse(span[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte parsedA)
            ? parsedA
            : byte.MaxValue;
        return true;
    }

    private static byte ClampByte(float v) => (byte)Math.Clamp((int)MathF.Round(v), 0, 255);

    private sealed class ToneMapAccessor
    {
        private readonly PropertyInfo _indexer;
        private readonly PropertyInfo _kindProp;
        private readonly PropertyInfo _materialProp;
        private readonly PropertyInfo _toneProp;
        private readonly ConstructorInfo _texelCtor;
        private readonly MethodInfo _tryGetStyle;
        private readonly PropertyInfo _rampProp;
        private readonly PropertyInfo _countProp;
        private readonly object _toneMap;
        private readonly object _palette;

        public ToneMapAccessor(HarnessPipelineContext ctx, object toneMap, object palette)
        {
            Context = ctx;
            _toneMap = toneMap;
            _palette = palette;
            Width = (int)ctx.ToneMapType.GetProperty("Width")!.GetValue(toneMap)!;
            Height = (int)ctx.ToneMapType.GetProperty("Height")!.GetValue(toneMap)!;
            _indexer = ctx.ToneMapType.GetProperty("Item")!;
            _kindProp = ctx.ToneTexelType.GetProperty("Kind")!;
            _materialProp = ctx.ToneTexelType.GetProperty("Material")!;
            _toneProp = ctx.ToneTexelType.GetProperty("Tone")!;
            _texelCtor = ctx.ToneTexelType.GetConstructor([ctx.ToneKindType, ctx.MaterialSlotType, typeof(int)])!;
            _tryGetStyle = palette.GetType().GetMethod("TryGet")!;
            Type styleType = ctx.PixelForgeAssembly.GetType("PixelForge.Shading.SurfaceStyle", throwOnError: true)!;
            _rampProp = styleType.GetProperty("Ramp")!;
            Type rampType = ctx.PixelForgeAssembly.GetType("PixelForge.Palette.PaletteRamp", throwOnError: true)!;
            _countProp = rampType.GetProperty("Count")!;
            EmptyTexel = Activator.CreateInstance(ctx.ToneTexelType)!;
        }

        public HarnessPipelineContext Context { get; }

        public int Width { get; }

        public int Height { get; }

        public object EmptyTexel { get; }

        public object GetTexel(int x, int y) => _indexer.GetValue(_toneMap, [x, y])!;

        public void SetTexel(int x, int y, object texel) => _indexer.SetValue(_toneMap, texel, [x, y]);

        public object GetKind(object texel) => _kindProp.GetValue(texel)!;

        public object GetMaterial(object texel) => _materialProp.GetValue(texel)!;

        public int GetTone(object texel) => (int)_toneProp.GetValue(texel)!;

        public object CreateTexel(object kind, object material, int tone) => _texelCtor.Invoke([kind, material, tone]);

        public int GetRampCount(object material)
        {
            object?[] args = [material, null];
            bool found = (bool)_tryGetStyle.Invoke(_palette, args)!;
            if (!found || args[1] is null)
            {
                return 6;
            }

            object ramp = _rampProp.GetValue(args[1])!;
            return (int)_countProp.GetValue(ramp)!;
        }
    }
}
