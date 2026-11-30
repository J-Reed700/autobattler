using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// The <see cref="SfxPlayPlanner.VoicePoolSize"/> players under one node, so overlapping cues mix instead of cutting
/// each other off. It only applies plans; which voice plays what is <see cref="SfxPlayPlanner"/>'s decision.
/// </summary>
public sealed class SfxVoicePool
{
    private readonly IReadOnlyList<AudioStreamPlayer> _players;

    private SfxVoicePool(IReadOnlyList<AudioStreamPlayer> players) => _players = players;

    /// <summary>
    /// Creates the players as children of <paramref name="owner"/>. They start at Godot's default volume: every play
    /// sets its own before it sounds.
    /// </summary>
    public static SfxVoicePool AttachTo(Node owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        var players = new List<AudioStreamPlayer>(SfxPlayPlanner.VoicePoolSize);
        for (int i = 0; i < SfxPlayPlanner.VoicePoolSize; i++)
        {
            var player = new AudioStreamPlayer { Name = $"SfxVoice_{i}" };
            owner.AddChild(player);
            players.Add(player);
        }

        return new SfxVoicePool(players);
    }

    public bool IsBusy(int voice) => _players[voice].Playing;

    /// <summary>Plays <paramref name="stream"/> on the planned voice, cutting off a cue it was stolen from mid-sound.</summary>
    public void Play(SfxPlayPlan plan, AudioStream stream)
    {
        AudioStreamPlayer voice = _players[plan.Voice];

        // Setting the stream stops whatever the voice was sounding (Godot's documented behavior), so a stolen voice
        // needs no Stop of its own first.
        voice.Stream = stream;
        voice.VolumeDb = plan.VolumeDb;
        voice.PitchScale = plan.PitchScale;
        voice.Play();
    }
}
