using System.Globalization;

namespace AstralBreach.Gate.Running;

/// <summary>
/// How many processes the gate may run at once across every gate run on the machine, and how many of them may be
/// Godot, whose headless runs stall past their watchdogs when too many share the cores.
/// </summary>
internal sealed record GateLimits(int Jobs, int GodotJobs)
{
    public const string JobsVariable = "GATE_JOBS";
    public const string GodotJobsVariable = "GATE_GODOT_JOBS";

    /// <summary>Godot runs at once unless <see cref="GodotJobsVariable"/> says otherwise; three ran side by side cleanly under load.</summary>
    private const int DefaultGodotJobs = 3;

    public static GateLimits FromEnvironment() =>
        new(Read(JobsVariable, Math.Max(1, Environment.ProcessorCount / 2)), Read(GodotJobsVariable, DefaultGodotJobs));

    private static int Read(string variable, int unset)
    {
        string? text = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrEmpty(text))
        {
            return unset;
        }

        return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value > 0
            ? value
            : throw new GateException($"{variable}={text} is not a positive whole number.");
    }
}
