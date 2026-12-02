namespace PixelForge.Studio.Server.Rendering;

/// <summary>Anchor drift status comparing the live render against saved overrides.</summary>
public sealed class DriftInfoDto
{
    /// <summary>Whether the render drifted beyond threshold from the saved anchor.</summary>
    public bool HasDrift { get; init; }

    /// <summary>Horizontal pixel shift relative to the saved anchor.</summary>
    public int Dx { get; init; }

    /// <summary>Vertical pixel shift relative to the saved anchor.</summary>
    public int Dy { get; init; }

    /// <summary>Percentage change in <c>pixelWorldSize</c>.</summary>
    public float ScaleDeltaPct { get; init; }
}
