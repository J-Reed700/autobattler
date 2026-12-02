using AstralBreach.Audio.Cues;
using AstralBreach.Audio.Synthesis;
using AstralBreach.Client.Presentation.Audio;
using Godot;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class WavStreamLayoutTests
{
    [Fact]
    public void ASynthesizedCuePlays16BitMonoAtTheRateItWasRenderedAt()
    {
        PcmFormat rendered = SfxRenderer.Render(SfxCueTable.Get(SfxCueId.UiClick).CreateRecipe).Format;

        Assert.Equal(new WavStreamLayout(AudioStreamWav.FormatEnum.Format16Bits, MixRateHertz: 44_100, Stereo: false), WavStreamLayout.For(rendered));
    }

    [Fact]
    public void ATwoChannelClipPlays16BitStereoAtItsOwnRate()
    {
        var format = new PcmFormat(sampleRateHertz: 48_000, channels: 2, bitsPerSample: 16);

        Assert.Equal(new WavStreamLayout(AudioStreamWav.FormatEnum.Format16Bits, MixRateHertz: 48_000, Stereo: true), WavStreamLayout.For(format));
    }

    [Theory]
    [InlineData(1, 8)]
    [InlineData(1, 24)]
    [InlineData(3, 16)]
    public void AFormatAudioStreamWavCannotHoldIsRejected(int channels, int bitsPerSample)
    {
        var format = new PcmFormat(sampleRateHertz: 44_100, channels, bitsPerSample);

        Assert.Throws<NotSupportedException>(() => WavStreamLayout.For(format));
    }
}
