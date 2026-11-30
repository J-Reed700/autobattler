using AstralBreach.Audio.Cues;
using AstralBreach.Audio.Synthesis;
using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Every cue's stream, resolved once: its recorded override when the project ships one, else its synthesized clip.</summary>
public sealed class SfxStreamBank
{
    private readonly Dictionary<SfxCueId, AudioStream> _streams;

    private SfxStreamBank(Dictionary<SfxCueId, AudioStream> streams) => _streams = streams;

    /// <summary>Resolves the cues in table order; a cue is only synthesized when it has no override.</summary>
    public static SfxStreamBank LoadOrBake()
    {
        var streams = new Dictionary<SfxCueId, AudioStream>();
        foreach (SfxCue cue in SfxCueTable.All)
        {
            AudioStream? recorded = SfxOverrides.TryLoad(cue.OverrideName);
            streams[cue.Id] = recorded ?? PcmAudioStream.From(SfxRenderer.Render(cue.CreateRecipe));
        }

        return new SfxStreamBank(streams);
    }

    public AudioStream StreamFor(SfxCueId id) =>
        _streams.TryGetValue(id, out AudioStream? stream) ? stream : throw new KeyNotFoundException($"No stream resolved for {id}.");
}
