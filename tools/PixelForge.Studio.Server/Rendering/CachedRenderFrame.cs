using System.Collections.Frozen;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Stores pre-encoded RGBA8 channel buffers for a rendered frame.</summary>
public sealed class CachedRenderFrame
{
    private readonly FrozenDictionary<string, byte[]> _channels;

    /// <summary>Initializes a cached frame with its dimensions and channel buffers.</summary>
    public CachedRenderFrame(int width, int height, IDictionary<string, byte[]> channels)
    {
        Width = width;
        Height = height;
        _channels = channels.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Frame width in pixels.</summary>
    public int Width { get; }

    /// <summary>Frame height in pixels.</summary>
    public int Height { get; }

    /// <summary>Attempts to retrieve the RGBA8 buffer for <paramref name="channel"/>.</summary>
    public bool TryGetChannel(string channel, out byte[] bytes) =>
        _channels.TryGetValue(channel, out bytes!);
}
