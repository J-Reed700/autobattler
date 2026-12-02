using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Where a cue goes once <see cref="SfxController"/> has decided it should be heard.</summary>
public interface ISfxOutput
{
    void Play(SfxCueId id);
}
