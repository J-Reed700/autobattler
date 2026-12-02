using System.Collections.Concurrent;
using System.Collections.Immutable;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Orchestrates in-process UnitForge renders, applies saved or draft <c>.pfo.json</c> overrides,
/// caches raw channel buffers for binary streaming, and reports anchor drift.
/// </summary>
public sealed class StudioRenderService
{
    private const int MaxCachedFrames = 64;
    private static readonly ImmutableArray<string> ChannelNames =
        ["final", "base", "composite", "cutout", "tonemap", "material", "group", "normal", "depth", "occlusion", "shadow"];

    private readonly HarnessAssemblyHost _harness;
    private readonly UnitForgeApiExecutor _apiExecutor;
    private readonly HarnessPipelineExecutor _executor;
    private readonly AssetCatalogService _catalog;
    private readonly OverrideStore _overrideStore;
    private readonly DiagnosticEncoder _encoder;
    private readonly ConcurrentDictionary<string, CachedRenderFrame> _frames = new(StringComparer.Ordinal);
    private readonly ConcurrentQueue<string> _frameOrder = new();

    /// <summary>Initializes the render service.</summary>
    public StudioRenderService(
        HarnessAssemblyHost harness,
        UnitForgeApiExecutor apiExecutor,
        HarnessPipelineExecutor executor,
        AssetCatalogService catalog,
        OverrideStore overrideStore,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(apiExecutor);
        ArgumentNullException.ThrowIfNull(executor);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(encoder);
        _harness = harness;
        _apiExecutor = apiExecutor;
        _executor = executor;
        _catalog = catalog;
        _overrideStore = overrideStore;
        _encoder = encoder;
    }

    /// <summary>Renders the requested unit/tier and caches binary channels for subsequent fetches.</summary>
    public async Task<RenderResponse> RenderAsync(RenderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string unitId = request.UnitId.Trim();
        string spec = string.IsNullOrWhiteSpace(request.Spec) ? _catalog.ResolveSpec(unitId) : request.Spec.Trim();
        string tier = NormalizeTier(request.Tier);
        int size = request.Size ?? (tier == "board" ? 96 : 150);

        OverrideDocument? savedOverride = _overrideStore.Load(unitId);
        OverrideDocument? activeOverride = request.OverrideDraft ?? savedOverride;

        (HarnessRenderResult main, HarnessRenderResult? board) = await _harness.RunAsync(
            ctx => RenderBoth(ctx, request, spec, tier, size, activeOverride),
            cancellationToken).ConfigureAwait(false);

        string frameId = StoreFrame(main);
        string? boardFrameId = board is null ? null : StoreFrame(board);
        PfoAnchorData? savedAnchor = ResolveTierData(savedOverride, tier)?.Anchor;
        return BuildRenderResponse(unitId, tier, frameId, boardFrameId, main, board, savedAnchor);
    }

    private RenderResponse BuildRenderResponse(
        string unitId,
        string tier,
        string frameId,
        string? boardFrameId,
        HarnessRenderResult main,
        HarnessRenderResult? board,
        PfoAnchorData? savedAnchor) =>
        new()
        {
            FrameId = frameId,
            BoardFrameId = boardFrameId,
            UnitId = unitId,
            Tier = tier,
            Width = main.Width,
            Height = main.Height,
            BoardWidth = board?.Width ?? 0,
            BoardHeight = board?.Height ?? 0,
            Channels = ChannelNames,
            PixelScale = new PixelScaleDto
            {
                PixelWorldSize = main.PixelWorldSize,
                PixelsPerMeter = main.PixelWorldSize > 0f ? 1f / main.PixelWorldSize : 0f,
            },
            Anchor = main.Anchor,
            Palette = main.Palette,
            ToneGridBase64 = Convert.ToBase64String(main.ToneGrid),
            FaceCheck = main.FaceCheck,
            LintFlags = main.LintFlags,
            DriftInfo = _encoder.ComputeDrift(main.Anchor, savedAnchor),
        };

    /// <summary>Attempts to retrieve raw RGBA8 channel bytes for a previously rendered <paramref name="frameId"/>.</summary>
    public bool TryGetChannel(string frameId, string channel, out CachedRenderFrame frame, out byte[] bytes)
    {
        bytes = [];
        if (!_frames.TryGetValue(frameId, out frame!))
        {
            return false;
        }

        return frame.TryGetChannel(channel, out bytes);
    }

    private (HarnessRenderResult Main, HarnessRenderResult? Board) RenderBoth(
        HarnessPipelineContext ctx,
        RenderRequest request,
        string spec,
        string tier,
        int size,
        OverrideDocument? activeOverride)
    {
        PfoProceduralTweaks? tweaks = request.ProceduralTweaks ?? activeOverride?.ProceduralTweaks;
        PfoTierData? tierOverride = ResolveTierData(activeOverride, tier);
        HarnessRenderResult main = RenderSingle(ctx, request.UnitId.Trim(), spec, tier, size, tweaks, tierOverride);
        HarnessRenderResult? board = null;
        if (request.IncludeBoard && tier != "board")
        {
            PfoTierData? boardOverride = ResolveTierData(activeOverride, "board_96");
            board = RenderSingle(ctx, request.UnitId.Trim(), spec, "board", 96, tweaks, boardOverride);
        }

        return (main, board);
    }

    private HarnessRenderResult RenderSingle(
        HarnessPipelineContext ctx,
        string unitId,
        string spec,
        string tier,
        int size,
        PfoProceduralTweaks? tweaks,
        PfoTierData? tierOverride)
    {
        bool hasProceduralTweaks = HasProceduralTweaks(tweaks);
        if (!hasProceduralTweaks && _apiExecutor.TryRenderFrame(ctx, unitId, spec, tier, size, tierOverride) is { } apiResult)
        {
            return apiResult;
        }

        return _executor.RenderFrame(ctx, spec, tier, size, tweaks, tierOverride);
    }

    private static bool HasProceduralTweaks(PfoProceduralTweaks? tweaks)
    {
        if (tweaks is null)
        {
            return false;
        }

        bool nonDefaultMood = !string.IsNullOrWhiteSpace(tweaks.LightMood) &&
            !string.Equals(tweaks.LightMood, "Portrait", StringComparison.OrdinalIgnoreCase);
        return MathF.Abs(tweaks.ExtraYawDeg) > 0.001f ||
            tweaks.PosePhase is not null ||
            tweaks.PaletteOverrides.Count > 0 ||
            nonDefaultMood;
    }

    private string StoreFrame(HarnessRenderResult result)
    {
        string frameId = Guid.NewGuid().ToString("N");
        _frames[frameId] = new CachedRenderFrame(result.Width, result.Height, result.Channels);
        _frameOrder.Enqueue(frameId);

        while (_frames.Count > MaxCachedFrames && _frameOrder.TryDequeue(out string? oldest))
        {
            _frames.TryRemove(oldest, out _);
        }

        return frameId;
    }

    private static string NormalizeTier(string? tier) => (tier ?? "standard").Trim().ToLowerInvariant() switch
    {
        "elite" => "elite",
        "champion" => "champion",
        "board" or "board_96" => "board",
        _ => "standard",
    };

    private static PfoTierData? ResolveTierData(OverrideDocument? doc, string tier)
    {
        if (doc is null || doc.Tiers.Count == 0)
        {
            return null;
        }

        string key = tier == "board" ? "board_96" : tier;
        return doc.Tiers.TryGetValue(key, out PfoTierData? found) ? found : null;
    }
}
