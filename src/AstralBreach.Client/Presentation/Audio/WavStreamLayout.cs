using AstralBreach.Audio.Synthesis;
using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// How a synthesized clip's format maps onto Godot's <c>AudioStreamWav</c>: 16-bit samples only, played at the
/// clip's own rate, stereo exactly when the clip has two channels.
/// </summary>
public readonly record struct WavStreamLayout(AudioStreamWav.FormatEnum Format, int MixRateHertz, bool Stereo)
{
    private const int SupportedBitsPerSample = 16;

    public static WavStreamLayout For(PcmFormat format)
    {
        ArgumentNullException.ThrowIfNull(format);
        if (format.BitsPerSample != SupportedBitsPerSample)
        {
            throw new NotSupportedException($"Only 16-bit PCM is wrapped, not {format.BitsPerSample}-bit.");
        }

        if (format.Channels is not (1 or 2))
        {
            throw new NotSupportedException($"AudioStreamWav holds mono or stereo, not {format.Channels} channels.");
        }

        return new WavStreamLayout(AudioStreamWav.FormatEnum.Format16Bits, format.SampleRateHertz, Stereo: format.Channels == 2);
    }
}
