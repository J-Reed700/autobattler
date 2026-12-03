namespace PixelForge.Studio.Server.Rendering;

/// <summary>Request payload for <c>POST /api/render/anim</c>.</summary>
public sealed class AnimRenderRequest
{
    /// <summary>UnitForge unit identifier.</summary>
    public string UnitId { get; init; } = string.Empty;

    /// <summary>Optional explicit render spec.</summary>
    public string? Spec { get; init; }

    /// <summary>Target tier (<c>standard</c>, <c>elite</c>, or <c>champion</c>).</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Optional animation clip name override.</summary>
    public string? Clip { get; init; }

    /// <summary>Number of evenly-spaced frames in <c>[0, 1)</c> (clamped <c>4..16</c>).</summary>
    public int Frames { get; init; } = 8;

    /// <summary>Square frame size in native pixels (defaults to <c>150</c>).</summary>
    public int? Size { get; init; }
}
