namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Plays a golden scenario one engine frame at a time. The scenario is an iterator: its code between two cues is one
/// step, run within one frame, and each cue says what to record while the frames it asks for pass.
/// </summary>
internal sealed class GoldenSceneRunner
{
    private readonly GoldenRecording _recording;
    private readonly IEnumerator<GoldenCue> _scenario;
    private readonly Func<GoldenState> _capture;
    private GoldenCue? _cue;
    private int _framesLeft;
    private int _frame;

    public GoldenSceneRunner(GoldenRecording recording, IEnumerable<GoldenCue> scenario, Func<GoldenState> capture)
    {
        ArgumentNullException.ThrowIfNull(recording);
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(capture);
        _recording = recording;
        _scenario = scenario.GetEnumerator();
        _capture = capture;
    }

    public bool IsFinished { get; private set; }

    /// <summary>
    /// Plays one frame: once the current cue's frames have passed, records the subject as the cue asks and runs the
    /// scenario's next step. Call it at the start of every frame, from a node the engine processes before the subject.
    /// </summary>
    public void Advance()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("The golden scenario has already finished.");
        }

        _frame++;
        if (_cue is { } cue)
        {
            if (--_framesLeft > 0)
            {
                return;
            }

            Record(cue);
        }

        if (_scenario.MoveNext())
        {
            _cue = _scenario.Current;
            _framesLeft = _scenario.Current.Frames;
        }
        else
        {
            _cue = null;
            IsFinished = true;
        }
    }

    private void Record(GoldenCue cue)
    {
        if (cue.CheckpointLabel is { } label)
        {
            _recording.Checkpoint(label, _frame, _capture());
        }
        else
        {
            _recording.Frame(_frame, _capture());
        }
    }
}
