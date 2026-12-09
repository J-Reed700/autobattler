namespace PixelForge.Shading;

/// <summary>The role a pixel plays in the finished sprite; decides which ramp (and how) colours it.</summary>
public enum ToneKind
{
    Empty = 0,
    Surface,
    Glint,
    Rim,
    Outline,
    InnerLine,
    Glow,
}
