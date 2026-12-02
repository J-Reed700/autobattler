namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// What a golden scenario waits for after a step. Every cue lets at least one engine frame pass, and the runner
/// records the subject at the start of the frame after the last, before the scenario's next step runs: so a recording
/// always sees the frames' processing and their deferred work (frees, redraws, layout) finished.
/// </summary>
internal readonly record struct GoldenCue
{
    private GoldenCue(string? checkpointLabel, int frames)
    {
        CheckpointLabel = checkpointLabel;
        Frames = frames;
    }

    /// <summary>The label of a full checkpoint, or null for a wait.</summary>
    public string? CheckpointLabel { get; }

    /// <summary>The frames that pass before the scenario's next step.</summary>
    public int Frames { get; }

    /// <summary>One frame passes, then the whole state is written as a full checkpoint.</summary>
    public static GoldenCue Checkpoint(string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        return new GoldenCue(label, 1);
    }

    /// <summary><paramref name="frames"/> frames pass, then the hash of the whole state is written.</summary>
    public static GoldenCue Wait(int frames)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(frames, 1);
        return new GoldenCue(null, frames);
    }
}
