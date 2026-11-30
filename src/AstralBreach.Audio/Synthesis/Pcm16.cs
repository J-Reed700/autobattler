using System.Buffers.Binary;
using AstralBreach.Audio.Dsp;

namespace AstralBreach.Audio.Synthesis;

/// <summary>Mono signed 16-bit little-endian PCM at <see cref="SampleRate.Hertz"/>: the format every cue is baked to.</summary>
internal static class Pcm16
{
    public const int BytesPerSample = 2;

    public static PcmFormat MonoFormat { get; } = new(SampleRate.Hertz, channels: 1, bitsPerSample: 16);

    /// <summary>Quantizes <paramref name="sample"/> (in [-1, 1]) into sample slot <paramref name="index"/> of <paramref name="pcm"/>.</summary>
    public static void Write(Span<byte> pcm, int index, double sample)
    {
        short value = (short)Math.Round(sample * short.MaxValue);
        BinaryPrimitives.WriteInt16LittleEndian(pcm[(index * BytesPerSample)..], value);
    }
}
