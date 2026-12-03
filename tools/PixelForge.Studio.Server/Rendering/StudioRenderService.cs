using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Reflection;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Orchestrates in-process UnitForge and SDF renders, applies saved or draft <c>.pfo.json</c> overrides,
/// caches raw channel buffers for binary streaming, and reports anchor drift.
/// </summary>
public sealed class StudioRenderService
{
    private const int MaxCachedFrames = 128;
    private static readonly ImmutableArray<string> ChannelNames =
        ["final", "base", "composite", "cutout", "tonemap", "material", "group", "normal", "depth", "occlusion", "shadow"];
    private static readonly ImmutableArray<string> CommonClips =
        ["Idle_Loop", "Sword_Idle", "Sword_Attack", "Spell_Simple_Idle_Loop", "Pistol_Aim_Neutral", "Jump_Land", "Idle"];

    private readonly HarnessAssemblyHost _harness;
    private readonly UnitForgeApiExecutor _apiExecutor;
    private readonly HarnessPipelineExecutor _executor;
    private readonly SdfAssetRenderService _sdfRenderer;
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
        SdfAssetRenderService sdfRenderer,
        AssetCatalogService catalog,
        OverrideStore overrideStore,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(apiExecutor);
        ArgumentNullException.ThrowIfNull(executor);
        ArgumentNullException.ThrowIfNull(sdfRenderer);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(encoder);
        _harness = harness;
        _apiExecutor = apiExecutor;
        _executor = executor;
        _sdfRenderer = sdfRenderer;
        _catalog = catalog;
        _overrideStore = overrideStore;
        _encoder = encoder;
    }

    /// <summary>Renders the requested unit or SDF asset and caches binary channels for subsequent fetches.</summary>
    public async Task<RenderResponse> RenderAsync(RenderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (IsSdfKind(request.AssetKind))
        {
            return await _sdfRenderer.RenderAsync(request, StoreFrame, cancellationToken).ConfigureAwait(false);
        }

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

    /// <summary>Renders an evenly-spaced animation strip of <c>4..16</c> frames and caches them.</summary>
    public async Task<AnimRenderResponse> RenderAnimAsync(AnimRenderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string unitId = request.UnitId.Trim();
        string defaultSpec = string.IsNullOrWhiteSpace(request.Spec) ? _catalog.ResolveSpec(unitId) : request.Spec.Trim();
        string defaultClip = ExtractClip(defaultSpec);
        string requestedClip = string.IsNullOrWhiteSpace(request.Clip) ? defaultClip : request.Clip.Trim();
        string tier = NormalizeTier(request.Tier);
        int count = Math.Clamp(request.Frames, 4, 16);
        int size = request.Size ?? 150;
        PfoTierData? tierOverride = ResolveTierData(_overrideStore.Load(unitId), tier);

        AnimRenderJob job = new(defaultSpec, defaultClip, requestedClip, tier, size, count, tierOverride);
        (List<HarnessRenderResult> results, string usedClip, string? warning) = await _harness.RunAsync(
            ctx => RenderAnimFrames(ctx, job),
            cancellationToken).ConfigureAwait(false);

        List<string> frameIds = [.. results.Select(StoreFrame)];
        List<float> phases = [.. Enumerable.Range(0, count).Select(i => i / (float)count)];
        return new AnimRenderResponse
        {
            UnitId = unitId,
            Tier = tier,
            Clip = usedClip,
            AvailableClips = BuildAvailableClips(defaultClip),
            Width = results[0].Width,
            Height = results[0].Height,
            Frames = count,
            Phases = phases,
            FrameIds = frameIds,
            Warning = warning,
        };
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

    private string StoreFrame(HarnessRenderResult result) =>
        StoreFrame(result.Width, result.Height, result.Channels);

    private string StoreFrame(int width, int height, IDictionary<string, byte[]> channels)
    {
        string frameId = Guid.NewGuid().ToString("N");
        _frames[frameId] = new CachedRenderFrame(width, height, channels);
        _frameOrder.Enqueue(frameId);

        while (_frames.Count > MaxCachedFrames && _frameOrder.TryDequeue(out string? oldest))
        {
            _frames.TryRemove(oldest, out _);
        }

        return frameId;
    }

    private (List<HarnessRenderResult> Results, string UsedClip, string? Warning) RenderAnimFrames(
        HarnessPipelineContext ctx,
        AnimRenderJob job)
    {
        string spec = ReplaceClip(job.DefaultSpec, job.RequestedClip);
        try
        {
            return (RenderPhaseSequence(ctx, spec, job), job.RequestedClip, null);
        }
        catch (Exception ex) when (ex is TargetInvocationException or InvalidOperationException or KeyNotFoundException)
        {
            if (string.Equals(job.RequestedClip, job.DefaultClip, StringComparison.Ordinal))
            {
                throw;
            }

            string warning = $"Clip '{job.RequestedClip}' is not available for this rig; fell back to '{job.DefaultClip}'.";
            return (RenderPhaseSequence(ctx, job.DefaultSpec, job), job.DefaultClip, warning);
        }
    }

    private List<HarnessRenderResult> RenderPhaseSequence(
        HarnessPipelineContext ctx,
        string spec,
        AnimRenderJob job)
    {
        List<HarnessRenderResult> list = new(job.Count);
        for (int i = 0; i < job.Count; i++)
        {
            float phase = i / (float)job.Count;
            list.Add(_executor.RenderFrame(ctx, spec, job.Tier, job.Size, new PfoProceduralTweaks { PosePhase = phase }, job.TierOverride));
        }

        return list;
    }

    private sealed record AnimRenderJob(
        string DefaultSpec,
        string DefaultClip,
        string RequestedClip,
        string Tier,
        int Size,
        int Count,
        PfoTierData? TierOverride);

    private static string ExtractClip(string spec)
    {
        string[] parts = spec.Split(':');
        return parts.Length > 2 && !string.IsNullOrWhiteSpace(parts[2]) ? parts[2] : "Idle";
    }

    private static string ReplaceClip(string spec, string clip)
    {
        string[] parts = spec.Split(':');
        if (parts.Length < 3 || !spec.StartsWith("u:", StringComparison.Ordinal))
        {
            return spec;
        }

        parts[2] = clip;
        return string.Join(':', parts);
    }

    private static List<string> BuildAvailableClips(string defaultClip)
    {
        List<string> clips = [defaultClip];
        foreach (string c in CommonClips)
        {
            if (!clips.Contains(c, StringComparer.Ordinal))
            {
                clips.Add(c);
            }
        }

        return clips;
    }

    private static bool IsSdfKind(string? assetKind) =>
        (assetKind ?? "unitforge").Trim().ToLowerInvariant() is "emblem" or "card" or "backdrop";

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
