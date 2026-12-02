using System.Collections.Immutable;

namespace AstralBreach.Audio.Synthesis;

/// <summary>A rendered sound: raw PCM bytes and the <see cref="PcmFormat"/> that says how to read them.</summary>
public sealed class PcmClip
{
    public PcmClip(PcmFormat format, ImmutableArray<byte> data)
    {
        ArgumentNullException.ThrowIfNull(format);
        if (data.IsDefault)
        {
            throw new ArgumentException("PCM data must be initialized.", nameof(data));
        }

        if (data.Length % format.BytesPerFrame != 0)
        {
            throw new ArgumentException($"{data.Length} bytes is not a whole number of {format.BytesPerFrame}-byte frames.", nameof(data));
        }

        Format = format;
        Data = data;
    }

    public PcmFormat Format { get; }

    public ImmutableArray<byte> Data { get; }

    public int FrameCount => Data.Length / Format.BytesPerFrame;
}
