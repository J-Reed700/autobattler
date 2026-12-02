using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// A wall-clock deadline. The driver speeds up engine time for battles, so timeouts must not be measured in
/// frame delta or engine time.
/// </summary>
public readonly record struct SmokeDeadline(ulong ExpiresAtMsec, double Seconds)
{
    private const double MillisecondsPerSecond = 1000.0;

    public static SmokeDeadline After(double seconds) =>
        new(Time.GetTicksMsec() + (ulong)(seconds * MillisecondsPerSecond), seconds);

    public bool HasPassed => Time.GetTicksMsec() > ExpiresAtMsec;

    public void ThrowIfPassed(string what)
    {
        if (HasPassed)
        {
            throw new SmokeTestFailure($"timed out after {Seconds:0.#} s waiting for {what}");
        }
    }
}
