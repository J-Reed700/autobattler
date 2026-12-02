using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Request payload for <c>POST /api/render</c>.</summary>
public sealed class RenderRequest
{
    /// <summary>Asset kind (<c>unitforge</c> or <c>sdf</c>).</summary>
    public string AssetKind { get; init; } = "unitforge";

    /// <summary>Unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Optional explicit spec string; defaults to lookup from <c>units.txt</c>.</summary>
    public string? Spec { get; init; }

    /// <summary>Target tier (<c>standard</c>, <c>elite</c>, <c>champion</c>, or <c>board</c>).</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Output square size in pixels (defaults to 150, or 96 for <c>board</c>).</summary>
    public int? Size { get; init; }

    /// <summary>Whether to also render and cache the 96x96 board composite.</summary>
    public bool IncludeBoard { get; init; } = true;

    /// <summary>Optional procedural tweaks applied for this render.</summary>
    public PfoProceduralTweaks? ProceduralTweaks { get; init; }

    /// <summary>Optional unsaved draft <c>.pfo.json</c> overrides to preview live.</summary>
    public OverrideDocument? OverrideDraft { get; init; }
}
