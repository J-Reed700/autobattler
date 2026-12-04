namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Request payload for <c>POST /api/overrides/{unitId}/align</c>.</summary>
public sealed class AlignOverridesRequest
{
    /// <summary>Target tier key (<c>standard</c>, <c>elite</c>, <c>champion</c>, or <c>board_96</c>).</summary>
    public string Tier { get; init; } = "standard";

    /// <summary>Horizontal pixel shift to apply to existing override coordinates.</summary>
    public int Dx { get; init; }

    /// <summary>Vertical pixel shift to apply to existing override coordinates.</summary>
    public int Dy { get; init; }

    /// <summary>Optional updated anchor metadata from the latest render.</summary>
    public PfoAnchorData? NewAnchor { get; init; }
}
