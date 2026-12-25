using AstralBreach.Application.Services;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// End-to-end smoke test of the real client, enabled only by the user argument <c>--smoke-test</c>
/// (run it with tools/smoke.sh). It plays a deterministic run through the actual screens, prints
/// <c>SMOKE STEP:</c> lines, and quits with <c>SMOKE PASS</c> (exit 0) or <c>SMOKE FAIL: reason</c> (exit 1).
/// <para>
/// Seams the driver relies on; keep them working when refactoring the client:
/// <list type="bullet">
/// <item>GameApp calls <see cref="AttachIfRequested"/> once its screens exist, passing a getter for the current
/// <see cref="RunSession"/>. The driver only reads snapshots from it (<see cref="RunProbe"/>).</item>
/// <item>One node of each screen type exists under GameApp (<see cref="ClientScreens"/>), and exactly one primary
/// screen is visible whenever the driver looks.</item>
/// <item>The internal <c>Smoke*</c> members on the screens, each doing exactly what the matching control does.</item>
/// <item>Esc closes the deck viewer and the glossary overlay; a glossary request opens the glossary.</item>
/// <item>Battles advance on frame delta, so <see cref="Engine.TimeScale"/> speeds them up.</item>
/// </list>
/// </para>
/// </summary>
public sealed partial class SmokeTestDriver : Node
{
    // Generous for a run that takes well under a minute, while still catching hangs that no step timeout sees.
    private const double WatchdogSeconds = 180.0;

    // Battles advance on frame delta; speeding up engine time resolves clash pulses quickly without battle hooks.
    private const double EngineTimeScale = 20.0;

    private const int PassExitCode = 0;
    private const int FailExitCode = 1;

    private SmokeTestOptions _options = null!;
    private Func<RunSession?> _currentSession = null!;
    private SmokeContext? _context;
    private SmokeDeadline _watchdog;
    private bool _finished;

    /// <summary>
    /// Attaches the driver under <paramref name="host"/> when the launch passed <c>--smoke-test</c>; otherwise
    /// does nothing, so normal play is unaffected.
    /// </summary>
    public static void AttachIfRequested(Node host, Func<RunSession?> currentSession)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(currentSession);
        string[] userArgs = OS.GetCmdlineUserArgs();
        if (!SmokeTestOptions.IsRequested(userArgs))
        {
            return;
        }

        SmokeTestOptions options;
        try
        {
            options = SmokeTestOptions.Parse(userArgs);
        }
        catch (ArgumentException ex)
        {
            GD.PrintErr($"SMOKE FAIL: {ex.Message}");
            host.GetTree().Quit(FailExitCode);
            return;
        }

        host.AddChild(new SmokeTestDriver
        {
            Name = nameof(SmokeTestDriver),
            ProcessMode = ProcessModeEnum.Always,
            _options = options,
            _currentSession = currentSession
        });
    }

    public override void _Ready()
    {
        _watchdog = SmokeDeadline.After(WatchdogSeconds);
        Engine.TimeScale = EngineTimeScale;
        _ = RunScenarioAsync();
    }

    public override void _Process(double delta)
    {
        if (!_finished && _watchdog.HasPassed)
        {
            Fail($"watchdog: no SMOKE PASS within {WatchdogSeconds:0} s");
        }
    }

    private async Task RunScenarioAsync()
    {
        try
        {
            string userData = UserDataGuard.RequireThrowawayUserData();
            var screens = new ClientScreens(GetParent());
            _context = new SmokeContext(this, _options, screens, new RunProbe(_currentSession), () => _finished);
            _context.Step($"smoke run started: seed {_options.Seed}, user data {userData}");
            await new SmokeScenario(_context).RunAsync();
            Finish(PassExitCode, "SMOKE PASS");
        }
        catch (OperationCanceledException) when (_finished)
        {
            // The watchdog already reported the failure; the scenario just noticed and stopped.
            GD.Print("smoke scenario stopped after finish.");
        }
        catch (SmokeTestFailure failure)
        {
            // Before the general handler: a smoke failure is an expected verdict and needs no stack trace.
            Fail(failure.Message);
        }
        catch (Exception ex)
        {
            // Anything the client throws into a smoke step is a failure to report, never a crash to hide.
            GD.PrintErr(ex.ToString());
            Fail($"{ex.GetType().Name}: {ex.Message}");
        }
    }

    private void Fail(string reason) =>
        Finish(FailExitCode, $"SMOKE FAIL: {reason} (last step: {_context?.LastStep ?? "starting"})");

    private void Finish(int exitCode, string line)
    {
        if (_finished)
        {
            return;
        }

        _finished = true;
        if (exitCode == PassExitCode)
        {
            GD.Print(line);
        }
        else
        {
            GD.PrintErr(line);
        }

        GetTree().Quit(exitCode);
    }
}
