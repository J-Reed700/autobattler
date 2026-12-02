using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class SfxOverridePathsTests
{
    [Fact]
    public void AnOggInTheAudioAssetsFolderIsTriedBeforeAWav()
    {
        string[] expected = ["res://Assets/Audio/ui_click.ogg", "res://Assets/Audio/ui_click.wav"];

        Assert.Equal(expected, SfxOverridePaths.CandidatesFor("ui_click"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void ABlankNameIsRejected(string overrideName)
    {
        Assert.Throws<ArgumentException>(() => SfxOverridePaths.CandidatesFor(overrideName));
    }
}
