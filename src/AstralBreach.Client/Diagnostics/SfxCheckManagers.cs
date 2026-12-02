using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Audio;
using Godot;
using static AstralBreach.Client.Diagnostics.SfxCheck;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The <see cref="SfxManager"/>s the engine check plays through: built on a stand-in display, added to the scene
/// tree as GameApp adds the game's, and their voices read back.
/// </summary>
internal static class SfxCheckManagers
{
    // The check runs headless, where SfxManager rightly never starts; this stands in for a display that can play.
    private const string StandInDisplay = "sfx-engine-check";

    /// <summary>The game's manager, production start included; only the display name is the check's.</summary>
    public static SfxManager Production() => new(() => StandInDisplay);

    /// <summary>A manager whose playback <paramref name="startPlayback"/> starts.</summary>
    public static SfxManager StartedBy(Func<Node, ISfxOutput> startPlayback) => new(() => StandInDisplay, startPlayback);

    /// <summary>
    /// Adds <paramref name="manager"/> under <paramref name="host"/>: its _Ready starts playback, which attaches
    /// the voices under it. Returns those voices, after checking there is the full pool and none is playing yet.
    /// </summary>
    public static AudioStreamPlayer[] AttachWithVoices(Node host, SfxManager manager)
    {
        ArgumentNullException.ThrowIfNull(host);
        host.AddChild(manager);
        Node[] children = [.. manager.GetChildren()];
        Require(
            children.Length == SfxPlayPlanner.VoicePoolSize,
            $"SfxManager holds {children.Length} children, not its {SfxPlayPlanner.VoicePoolSize} voices.");
        Require(children.All(child => child is AudioStreamPlayer), "Not every child of SfxManager is an AudioStreamPlayer.");
        AudioStreamPlayer[] voices = [.. children.Cast<AudioStreamPlayer>()];
        Require(voices.All(voice => !voice.Playing), "A voice is playing before any cue was played.");
        return voices;
    }

    /// <summary>Stops every voice: a cue still sounding when the engine quits leaks its stream and playback.</summary>
    public static void StopAll(IEnumerable<AudioStreamPlayer> voices)
    {
        foreach (AudioStreamPlayer voice in voices)
        {
            voice.Stop();
        }
    }
}
