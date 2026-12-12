using System.Collections.Immutable;

namespace AstralBreach.Gate.Running;

/// <summary>
/// The watchdogs of the Godot scripts, loosened for the gate: it plays several scenes at once on a machine other
/// work also loads, where a healthy run can go quiet for longer than the scripts' own defaults allow. A variable
/// already set wins, so a caller can tighten or loosen any of them.
/// </summary>
internal static class GodotPatience
{
    private static readonly ImmutableArray<(string Variable, string Seconds)> Defaults =
    [
        ("CLIENT_GOLDENS_STALL_SECONDS", "600"),
        ("CLIENT_GOLDENS_TIMEOUT_SECONDS", "3600"),
        ("SMOKE_TIMEOUT_SECONDS", "900"),
        ("SFX_GOLDEN_TIMEOUT_SECONDS", "600"),
    ];

    /// <summary>The watchdog settings a Godot step runs with: each variable as the caller set it, or the gate's default.</summary>
    public static ImmutableDictionary<string, string> Environment() =>
        Defaults.ToImmutableDictionary(
            entry => entry.Variable,
            entry => System.Environment.GetEnvironmentVariable(entry.Variable) is { Length: > 0 } set ? set : entry.Seconds,
            StringComparer.Ordinal);
}
