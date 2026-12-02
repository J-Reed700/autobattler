namespace AstralBreach.Audio.Synthesis;

/// <summary>The layout of a <see cref="PcmClip"/>'s bytes: interleaved signed little-endian integer samples.</summary>
public sealed record PcmFormat
{
    public PcmFormat(int sampleRateHertz, int channels, int bitsPerSample)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRateHertz);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(channels);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsPerSample);
        if (bitsPerSample % 8 != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bitsPerSample), bitsPerSample, "Samples must be whole bytes.");
        }

        SampleRateHertz = sampleRateHertz;
        Channels = channels;
        BitsPerSample = bitsPerSample;
    }

    public int SampleRateHertz { get; }

    public int Channels { get; }

    public int BitsPerSample { get; }

    /// <summary>Bytes in one frame: one sample for every channel.</summary>
    public int BytesPerFrame => Channels * (BitsPerSample / 8);
}
