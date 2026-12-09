using PixelForge.Sdf;

namespace PixelForge.Passes;

/// <summary>
/// Parameterized specification for mathematically symmetric, horizontally mirrored pixel-art eye and visor stamps
/// with exact inter-eye spacing and centered framing.
/// </summary>
public sealed record EyeSpec
{
    public int EyeWidth { get; init; } = 2;

    public int EyeHeight { get; init; } = 2;

    public int InterEyeGap { get; init; } = 3;

    public StampCell EyeCell { get; init; } = StampCell.Ink;

    public StampCell GlintCell { get; init; } = StampCell.Highlight;

    public bool ShowBrow { get; init; }

    public bool AngledBrow { get; init; }

    public bool VisorBridge { get; init; }

    public int MouthWidth { get; init; }

    public MaterialSlot Material { get; init; } = MaterialSlot.Energy;

    public float DepthBias { get; init; } = 0.22f;
}
