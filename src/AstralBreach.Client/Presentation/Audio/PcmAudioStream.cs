using AstralBreach.Audio.Synthesis;
using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Wraps a synthesized <see cref="PcmClip"/> in the Godot stream that plays it, laid out as <see cref="WavStreamLayout"/> decides.</summary>
public static class PcmAudioStream
{
    public static AudioStreamWav From(PcmClip clip)
    {
        ArgumentNullException.ThrowIfNull(clip);
        WavStreamLayout layout = WavStreamLayout.For(clip.Format);
        return new AudioStreamWav
        {
            Format = layout.Format,
            MixRate = layout.MixRateHertz,
            Stereo = layout.Stereo,
            Data = clip.Data.ToArray()
        };
    }
}
