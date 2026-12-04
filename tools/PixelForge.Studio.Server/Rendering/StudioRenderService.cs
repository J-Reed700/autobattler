using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Reflection;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Orchestrates in-process UnitForge and SDF renders via the unified <see cref="UnitForgeApiExecutor"/>,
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
        SdfAssetRenderService sdfRenderer,
        AssetCatalogService catalog,
        OverrideStore overrideStore,
        DiagnosticEncoder encoder)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(apiExecutor);
        ArgumentNullException.ThrowIfNull(sdfRenderer);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(overrideStore);
        ArgumentNullException.ThrowIfNull(encoder);
        _harness = harness;
        _apiExecutor = apiExecutor;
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

        string unitId = SafePathGuard.ValidateId(request.UnitId, nameof(request.UnitId));
        string spec = string.IsNullOrWhiteSpace(request.Spec)
            ? await _catalog.ResolveSpecAsync(unitId, cancellationToken).ConfigureAwait(false)
            : request.Spec.Trim();
        string tier = NormalizeUnitTier(request.Tier);
        int size = request.Size ?? (tier == "board" ? 96 : 150);

        OverrideDocument? savedOverride = _overrideStore.Load(unitId);
        OverrideDocument? activeOverride = request.OverrideDraft ?? savedOverride;
        PfoProceduralTweaks? tweaks = request.ProceduralTweaks ?? activeOverride?.ProceduralTweaks;
        PfoTierData? tierOverride = ResolveTierData(activeOverride, tier);
        PfoTierData? boardOverride = request.IncludeBoard && tier != "board" ? ResolveTierData(activeOverride, "board_96") : null;
        UnitForgeRenderJob job = new(unitId, spec, tier, size, tweaks, tierOverride)
        {
            BoardOverride = boardOverride,
            IncludeBoard = request.IncludeBoard && tier != "board",
        };

        (HarnessRenderResult main, HarnessRenderResult? board) = await _harness.RunAsync(
            ctx => _apiExecutor.RenderFrame(ctx, job),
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
        string unitId = SafePathGuard.ValidateId(request.UnitId, nameof(request.UnitId));
        string defaultSpec = string.IsNullOrWhiteSpace(request.Spec)
            ? await _catalog.ResolveSpecAsync(unitId, cancellationToken).ConfigureAwait(false)
            : request.Spec.Trim();
        string defaultClip = ExtractClip(defaultSpec);
        string requestedClip = string.IsNullOrWhiteSpace(request.Clip) ? defaultClip : request.Clip.Trim();
        string tier = NormalizeUnitTier(request.Tier);
        int count = Math.Clamp(request.Frames, 4, 16);
        int size = request.Size ?? 150;
        OverrideDocument? saved = _overrideStore.Load(unitId);
        PfoTierData? tierOverride = ResolveTierData(saved, tier);

        AnimRenderJob job = new(unitId, defaultSpec, defaultClip, requestedClip, tier, size, count)
        {
            BaseTweaks = saved?.ProceduralTweaks,
            TierOverride = tierOverride,
        };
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
            PfoProceduralTweaks phaseTweaks = new()
            {
                ExtraYawDeg = job.BaseTweaks?.ExtraYawDeg ?? 0f,
                PosePhase = phase,
                LightMood = job.BaseTweaks?.LightMood ?? "Portrait",
                PaletteOverrides = job.BaseTweaks?.PaletteOverrides ?? new(StringComparer.OrdinalIgnoreCase),
            };
            UnitForgeRenderJob renderJob = new(job.UnitId, spec, job.Tier, job.Size, phaseTweaks, job.TierOverride);
            list.Add(_apiExecutor.RenderFrame(ctx, renderJob).Main);
        }

        return list;
    }

    private sealed record AnimRenderJob(
        string UnitId,
        string DefaultSpec,
        string DefaultClip,
        string RequestedClip,
        string Tier,
        int Size,
        int Count)
    {
        public PfoProceduralTweaks? BaseTweaks { get; init; }

        public PfoTierData? TierOverride { get; init; }
    }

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

    private static string NormalizeUnitTier(string? tier) => (tier ?? "standard").Trim().ToLowerInvariant() switch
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
