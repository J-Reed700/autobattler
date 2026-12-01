namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>Where a bark is in its life: waiting out its delay, then on screen until its display time runs out.</summary>
internal sealed class BarkTimeline
{
    private float _delayRemaining;

    /// <summary>Whether a bark is waiting or showing.</summary>
    public bool IsRunning { get; private set; }

    /// <summary>Whether the bark is still waiting out its delay.</summary>
    public bool IsWaiting => _delayRemaining > 0.0f;

    /// <summary>Whether the bark has been on screen for its whole display time.</summary>
    public bool IsOver => Elapsed >= BarkMotion.DisplayDurationSeconds;

    /// <summary>The seconds the bark has been on screen.</summary>
    public float Elapsed { get; private set; }

    /// <summary>Starts a bark that waits <paramref name="delaySeconds"/> before it shows; none for a negative delay.</summary>
    public void Start(float delaySeconds)
    {
        IsRunning = true;
        _delayRemaining = MathF.Max(0.0f, delaySeconds);
        Elapsed = 0.0f;
    }

    /// <summary>Ends the bark.</summary>
    public void Stop()
    {
        IsRunning = false;
        _delayRemaining = 0.0f;
        Elapsed = 0.0f;
    }

    /// <summary>
    /// Moves the bark on by <paramref name="seconds"/>: its delay first, and the frame its delay runs out in counts
    /// whole toward its time on screen.
    /// </summary>
    public void Advance(float seconds)
    {
        if (_delayRemaining > 0.0f)
        {
            _delayRemaining = MathF.Max(0.0f, _delayRemaining - seconds);
            if (_delayRemaining > 0.0f)
            {
                return;
            }
        }

        Elapsed += seconds;
    }
}
