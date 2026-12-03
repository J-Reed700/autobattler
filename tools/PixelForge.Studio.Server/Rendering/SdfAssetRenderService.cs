using System.Collections.Immutable;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Renders <c>AstralBreach.Art</c> SDF assets (emblems, cards, 3-layer backdrops) with RGBA overrides.</summary>
public sealed class SdfAssetRenderService
{
    private static readonly ImmutableArray<string> StandardChannels = ["final", "base", "composite", "cutout"];
    private static readonly ImmutableArray<string> BackdropChannels = ["final", "base", "composite", "cutout", "sky", "far", "near"];

    private readonly HarnessAssemblyHost _harness;
    private readonly OverrideStore _overrideStore;
    private readonly OverrideApplier _overrideApplier;
    private readonly DiagnosticEncoder _encoder;

    /// <summary>Initializes the SDF asset render service.</summary>
    public SdfAssetRenderService(
        HarnessAssemblyHost harness,
        OverrideStore overrideStore,
        OverrideApplier overrideApplier,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(overrideApplier);
        ArgumentNullException.ThrowIfNull(encoder);
        _harness = harness;
        _overrideStore = overrideStore;
        _overrideApplier = overrideApplier;
        _encoder = encoder;
    }

    /// <summary>Renders an SDF asset (<c>emblem</c>, <c>card</c>, or <c>backdrop</c>) and stores its channels in <paramref name="registerFrame"/>.</summary>
    public async Task<RenderResponse> RenderAsync(
        RenderRequest request,
        Func<int, int, IDictionary<string, byte[]>, string> registerFrame,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(registerFrame);
        string kind = request.AssetKind.Trim().ToLowerInvariant();
        string key = request.UnitId.Trim();
        string tier = NormalizeSdfTier(kind, request.Tier);

        OverrideDocument? saved = _overrideStore.Load(key, kind);
        OverrideDocument? active = request.OverrideDraft ?? saved;

        SdfRenderedData rendered = await _harness.RunAsync(
            ctx => RenderOnHarness(ctx, kind, key, tier, request.Size, active),
            cancellationToken).ConfigureAwait(false);

        string frameId = registerFrame(rendered.Width, rendered.Height, rendered.Channels);
        PfoAnchorData anchor = new()
        {
            Mode = "sdf_canvas",
            PixelWorldSize = 1f,
            FaceCenterPx = [rendered.Width / 2, rendered.Height / 2],
            SilhouetteBboxPx = [0, 0, rendered.Width, rendered.Height],
        };

        return new RenderResponse
        {
            FrameId = frameId,
            UnitId = key,
            Tier = tier,
            Width = rendered.Width,
            Height = rendered.Height,
            Channels = kind == "backdrop" ? BackdropChannels : StandardChannels,
            PixelScale = new PixelScaleDto { PixelWorldSize = 1f, PixelsPerMeter = 1f },
            Anchor = anchor,
        };
    }

    private SdfRenderedData RenderOnHarness(
        HarnessPipelineContext ctx,
        string kind,
        string key,
        string tier,
        int? requestedSize,
        OverrideDocument? activeOverride) => kind switch
        {
            "emblem" => RenderEmblem(ctx, key, tier, requestedSize ?? 64, activeOverride),
            "card" => RenderCard(ctx, key, tier, activeOverride),
            "backdrop" => RenderBackdrop(ctx, key, tier, activeOverride),
            _ => throw new ArgumentException($"Unsupported SDF assetKind '{kind}'.", nameof(kind)),
        };

    private SdfRenderedData RenderEmblem(
        HarnessPipelineContext ctx,
        string key,
        string tier,
        int size,
        OverrideDocument? activeOverride)
    {
        MethodInfo render = ctx.MapEmblemRendererType.GetMethod("Render")!;
        object canvas = render.Invoke(null, [key, size])!;
        byte[] baseRgba = _encoder.ExtractCanvasRgba(ctx, canvas);
        byte[] finalRgba = ApplyTierRgba(baseRgba, size, size, activeOverride, tier);
        return BuildSingleLayerData(size, size, baseRgba, finalRgba);
    }

    private SdfRenderedData RenderCard(
        HarnessPipelineContext ctx,
        string key,
        string tier,
        OverrideDocument? activeOverride)
    {
        string propName = string.Equals(tier, "strip", StringComparison.OrdinalIgnoreCase) ? "Strip" : "Banner";
        object format = ctx.CardArtFormatType.GetProperty(propName, BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
        int w = (int)ctx.CardArtFormatType.GetProperty("Width")!.GetValue(format)!;
        int h = (int)ctx.CardArtFormatType.GetProperty("Height")!.GetValue(format)!;

        MethodInfo render = ctx.CardArtRendererType.GetMethod("Render", [typeof(string), ctx.CardArtFormatType])!;
        object canvas = render.Invoke(null, [key, format])!;
        byte[] baseRgba = _encoder.ExtractCanvasRgba(ctx, canvas);
        byte[] finalRgba = ApplyTierRgba(baseRgba, w, h, activeOverride, tier);
        return BuildSingleLayerData(w, h, baseRgba, finalRgba);
    }

    private SdfRenderedData RenderBackdrop(
        HarnessPipelineContext ctx,
        string key,
        string tier,
        OverrideDocument? activeOverride)
    {
        object backdrop = ctx.BackdropRendererType.GetMethod("Render")!.Invoke(null, [key])!;
        Type bt = backdrop.GetType();
        object skyCanvas = bt.GetProperty("Sky")!.GetValue(backdrop)!;
        object farCanvas = bt.GetProperty("Far")!.GetValue(backdrop)!;
        object nearCanvas = bt.GetProperty("Near")!.GetValue(backdrop)!;

        int w = (int)ctx.PixelCanvasType.GetProperty("Width")!.GetValue(skyCanvas)!;
        int h = (int)ctx.PixelCanvasType.GetProperty("Height")!.GetValue(skyCanvas)!;
        byte[] skyRaw = _encoder.ExtractCanvasRgba(ctx, skyCanvas);
        byte[] farRaw = _encoder.ExtractCanvasRgba(ctx, farCanvas);
        byte[] nearRaw = _encoder.ExtractCanvasRgba(ctx, nearCanvas);

        byte[] skyFinal = ApplyTierRgba(skyRaw, w, h, activeOverride, "sky");
        byte[] farFinal = ApplyTierRgba(farRaw, w, h, activeOverride, "far");
        byte[] nearFinal = ApplyTierRgba(nearRaw, w, h, activeOverride, "near");
        byte[] baseComposite = FlattenLayers(skyRaw, farRaw, nearRaw);
        byte[] finalComposite = ApplyTierRgba(FlattenLayers(skyFinal, farFinal, nearFinal), w, h, activeOverride, "composite");

        (byte[] activeBase, byte[] activeFinal) = tier switch
        {
            "sky" => (skyRaw, skyFinal),
            "far" => (farRaw, farFinal),
            "near" => (nearRaw, nearFinal),
            _ => (baseComposite, finalComposite),
        };

        return new SdfRenderedData(w, h, BuildBackdropChannels(activeFinal, activeBase, finalComposite, skyFinal, farFinal, nearFinal));
    }

    private Dictionary<string, byte[]> BuildBackdropChannels(
        byte[] finalRgba,
        byte[] baseRgba,
        byte[] compositeRgba,
        byte[] skyRgba,
        byte[] farRgba,
        byte[] nearRgba) => new(StringComparer.OrdinalIgnoreCase)
    {
        ["final"] = finalRgba,
        ["base"] = baseRgba,
        ["composite"] = compositeRgba,
        ["cutout"] = _encoder.BuildCutout(finalRgba),
        ["sky"] = skyRgba,
        ["far"] = farRgba,
        ["near"] = nearRgba,
    };

    private byte[] ApplyTierRgba(byte[] source, int w, int h, OverrideDocument? doc, string tierKey)
    {
        byte[] copy = (byte[])source.Clone();
        if (doc is not null && doc.Tiers.TryGetValue(tierKey, out PfoTierData? tierData))
        {
            _overrideApplier.ApplyRgba(copy, w, h, tierData);
        }

        return copy;
    }

    private SdfRenderedData BuildSingleLayerData(int w, int h, byte[] baseRgba, byte[] finalRgba) =>
        new(w, h, new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["final"] = finalRgba,
            ["base"] = baseRgba,
            ["composite"] = (byte[])finalRgba.Clone(),
            ["cutout"] = _encoder.BuildCutout(finalRgba),
        });

    private static byte[] FlattenLayers(byte[] sky, byte[] far, byte[] near)
    {
        byte[] dst = (byte[])sky.Clone();
        BlendOver(dst, far);
        BlendOver(dst, near);
        return dst;
    }

    private static void BlendOver(byte[] dst, byte[] src)
    {
        for (int i = 0; i < src.Length; i += 4)
        {
            byte sa = src[i + 3];
            if (sa == 0)
            {
                continue;
            }

            if (sa == 255)
            {
                dst[i] = src[i];
                dst[i + 1] = src[i + 1];
                dst[i + 2] = src[i + 2];
                dst[i + 3] = 255;
                continue;
            }

            float a = sa / 255f;
            float inv = 1f - a;
            dst[i] = (byte)Math.Clamp((int)MathF.Round((src[i] * a) + (dst[i] * inv)), 0, 255);
            dst[i + 1] = (byte)Math.Clamp((int)MathF.Round((src[i + 1] * a) + (dst[i + 1] * inv)), 0, 255);
            dst[i + 2] = (byte)Math.Clamp((int)MathF.Round((src[i + 2] * a) + (dst[i + 2] * inv)), 0, 255);
            dst[i + 3] = 255;
        }
    }

    private static string NormalizeSdfTier(string kind, string? tier)
    {
        string raw = (tier ?? string.Empty).Trim().ToLowerInvariant();
        if (kind == "backdrop")
        {
            return raw is "sky" or "far" or "near" ? raw : "composite";
        }

        return kind == "card" && raw == "strip" ? "strip" : "default";
    }

    private sealed record SdfRenderedData(int Width, int Height, Dictionary<string, byte[]> Channels);
}
