using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Inputs for one <c>UnitForgeApi.RenderStudioFrame</c> invocation.</summary>
public sealed record UnitForgeRenderJob(
    string UnitId,
    string Spec,
    string Tier,
    int Size,
    PfoProceduralTweaks? Tweaks,
    PfoTierData? TierOverride)
{
    /// <summary>Optional <c>board_96</c> override data when rendering the board preview alongside the main tier.</summary>
    public PfoTierData? BoardOverride { get; init; }

    /// <summary>Whether to also produce the 96px board preview in the same harness invocation.</summary>
    public bool IncludeBoard { get; init; }
}
