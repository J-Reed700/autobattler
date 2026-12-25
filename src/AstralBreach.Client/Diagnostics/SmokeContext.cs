using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Everything a smoke step needs: the screens, a read-only run probe, coverage, screenshots, step logging and
/// frame-based waiting. Waits use wall-clock time because the driver speeds up engine time for battles.
/// </summary>
public sealed class SmokeContext
{
    // GameApp swaps screens synchronously, so any transition still pending after this long is stuck.
    private const double TransitionTimeoutSeconds = 10.0;

    private readonly Node _driver;
    private readonly Func<bool> _isFinished;

    public SmokeContext(Node driver, SmokeTestOptions options, ClientScreens screens, RunProbe probe, Func<bool> isFinished)
    {
        ArgumentNullException.ThrowIfNull(options);
        _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        _isFinished = isFinished ?? throw new ArgumentNullException(nameof(isFinished));
        Screens = screens ?? throw new ArgumentNullException(nameof(screens));
        Probe = probe ?? throw new ArgumentNullException(nameof(probe));
        Seed = options.Seed;
        Screenshots = new ScreenshotRecorder(driver, options.ScreenshotDirectory);
    }

    public ulong Seed { get; }
    public ClientScreens Screens { get; }
    public RunProbe Probe { get; }
    public ScreenCoverage Coverage { get; } = new();
    public ScreenshotRecorder Screenshots { get; }

    /// <summary>The most recent step, quoted in failure reasons so a timeout says where the run was.</summary>
    public string LastStep { get; private set; } = "starting";

    public static void Require(bool condition, string failureReason)
    {
        if (!condition)
        {
            throw new SmokeTestFailure(failureReason);
        }
    }

    public void Step(string description)
    {
        LastStep = description;
        GD.Print($"SMOKE STEP: {description}");
    }

    /// <summary>Records <paramref name="checkpoint"/> and, on its first visit, saves a screenshot.</summary>
    public async Task ReachAsync(SmokeCheckpoint checkpoint, string screenshotLabel)
    {
        if (Coverage.IsCovered(checkpoint))
        {
            return;
        }

        Coverage.Mark(checkpoint);

        string? path = await Screenshots.CaptureAsync(screenshotLabel);
        if (path is not null)
        {
            Step($"screenshot {path}");
        }
    }

    public async Task NextFrameAsync()
    {
        await _driver.ToSignal(_driver.GetTree(), SceneTree.SignalName.ProcessFrame);
        if (_isFinished())
        {
            // The watchdog already reported the run; stop the scenario instead of acting on a quitting tree.
            throw new OperationCanceledException("The smoke run has already finished.");
        }
    }

    public async Task WaitUntilAsync(Func<bool> condition, string what)
    {
        ArgumentNullException.ThrowIfNull(condition);
        SmokeDeadline deadline = SmokeDeadline.After(TransitionTimeoutSeconds);
        while (!condition())
        {
            deadline.ThrowIfPassed(what);
            await NextFrameAsync();
        }
    }

    public Task WaitForScreenAsync(PrimaryScreen screen) =>
        WaitUntilAsync(() => Screens.Current == screen, $"the {screen} screen");

    /// <summary>Sends a key press and release through Godot's input pipeline, as a keyboard would.</summary>
    public static void PressKey(Key key)
    {
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
    }
}
