using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// The decisions behind <see cref="SfxManager"/>: whether this display can make sound at all, whether a play is
/// muted, and when the output starts. Sound is optional: a headless display (the smoke run, CI) never starts the
/// output, so it never bakes, and a start that fails, whatever it throws, is reported once and leaves the session
/// silent, so a failed start never throws into the game. After a successful start, the only play that could throw
/// is one for a cue the bank never resolved, which the engine check rules out by playing every cue.
/// </summary>
public sealed class SfxController
{
    private const string HeadlessDisplayServer = "headless";

    private readonly Func<string> _displayServerName;
    private readonly Func<ISfxOutput> _startOutput;
    private readonly Action<Exception> _reportStartFailure;
    private ISfxOutput? _output;

    /// <param name="displayServerName">Reads the display server's name; asked once, by the one start attempt.</param>
    /// <param name="startOutput">Starts real playback (voices and baking); only called for a display that can play.</param>
    /// <param name="reportStartFailure">Told, once, why <paramref name="startOutput"/> failed.</param>
    public SfxController(Func<string> displayServerName, Func<ISfxOutput> startOutput, Action<Exception> reportStartFailure)
    {
        ArgumentNullException.ThrowIfNull(displayServerName);
        ArgumentNullException.ThrowIfNull(startOutput);
        ArgumentNullException.ThrowIfNull(reportStartFailure);
        _displayServerName = displayServerName;
        _startOutput = startOutput;
        _reportStartFailure = reportStartFailure;
    }

    /// <summary>When <c>true</c>, every play is dropped, and a play before the start does not start the output.</summary>
    public bool Muted { get; set; }

    /// <summary>
    /// Decides once whether sound can play and, if it can, starts the output. Whatever that one attempt ends in,
    /// headless, started or failed, holds for the rest of the session: a failed start is never retried, so a
    /// broken bake is not repeated on every click.
    /// </summary>
    public void EnsureStarted() => _output ??= Start();

    public void Play(SfxCueId id)
    {
        if (Muted)
        {
            return;
        }

        ISfxOutput output = _output ??= Start();
        output.Play(id);
    }

    private ISfxOutput Start()
    {
        if (string.Equals(_displayServerName(), HeadlessDisplayServer, StringComparison.OrdinalIgnoreCase))
        {
            return new SilentOutput();
        }

        try
        {
            return _startOutput();
        }
        catch (Exception failure)
        {
            // Any failure, whatever its type: a game that cannot make sound must still play.
            _reportStartFailure(failure);
            return new SilentOutput();
        }
    }

    /// <summary>Drops every cue: there is no display to hear it, or playback could not start.</summary>
    private sealed class SilentOutput : ISfxOutput
    {
        public void Play(SfxCueId id)
        {
        }
    }
}
