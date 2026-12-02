using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>The battle golden's sound output: it plays nothing and writes every cue into the recording as it is played.</summary>
internal sealed class RecordedSfx : ISfxOutput
{
    private readonly GoldenRecording _recording;

    public RecordedSfx(GoldenRecording recording)
    {
        _recording = recording;
    }

    public void Play(SfxCueId id) => _recording.Event($"sfx {id}");
}
