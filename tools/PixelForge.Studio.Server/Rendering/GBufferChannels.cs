namespace PixelForge.Studio.Server.Rendering;

/// <summary>Packed RGBA8 diagnostic channels extracted from a PixelForge <c>GBuffer</c>.</summary>
public sealed class GBufferChannels
{
    /// <summary>Initializes the six diagnostic channel buffers.</summary>
    public GBufferChannels(int pixelCount, float minDepth, float maxDepth)
    {
        int byteCount = pixelCount * 4;
        Material = new byte[byteCount];
        Group = new byte[byteCount];
        Normal = new byte[byteCount];
        Depth = new byte[byteCount];
        Occlusion = new byte[byteCount];
        Shadow = new byte[byteCount];
        MinDepth = minDepth;
        MaxDepth = maxDepth;
    }

    /// <summary>Minimum hit depth in the buffer.</summary>
    public float MinDepth { get; }

    /// <summary>Maximum hit depth in the buffer.</summary>
    public float MaxDepth { get; }

    /// <summary>False-color <c>MaterialSlot</c> map.</summary>
    public byte[] Material { get; }

    /// <summary>False-color <c>GroupId</c> map.</summary>
    public byte[] Group { get; }

    /// <summary>World-space normal XYZ mapped to RGB8.</summary>
    public byte[] Normal { get; }

    /// <summary>Normalized depth map.</summary>
    public byte[] Depth { get; }

    /// <summary>Ambient occlusion grayscale map.</summary>
    public byte[] Occlusion { get; }

    /// <summary>Shadow visibility grayscale map.</summary>
    public byte[] Shadow { get; }
}
