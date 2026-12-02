using System.Globalization;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Smoke-test settings, read from the user arguments Godot passes through after <c>--</c>
/// (for example <c>godot-mono --headless --path src/AstralBreach.Client -- --smoke-test --smoke-seed=7</c>).
/// </summary>
public sealed record SmokeTestOptions(ulong Seed, string? ScreenshotDirectory)
{
    public const string EnableFlag = "--smoke-test";

    /// <summary>
    /// Fixed so every smoke run walks the same map and meets the same encounters. Seed 7 was picked because its act
    /// one map puts every room type on one winnable route, so a single run reaches every screen including the act
    /// transition. Content changes can alter that; the run still passes, and its last step lists what was missed.
    /// </summary>
    public const ulong DefaultSeed = 7UL;

    private const string OptionPrefix = "--smoke-";
    private const string SeedPrefix = "--smoke-seed=";
    private const string ScreenshotPrefix = "--smoke-screenshots=";

    /// <summary>True when the launch asked for smoke-test mode.</summary>
    public static bool IsRequested(IReadOnlyList<string> userArgs)
    {
        ArgumentNullException.ThrowIfNull(userArgs);
        return userArgs.Contains(EnableFlag, StringComparer.Ordinal);
    }

    /// <summary>
    /// Parses the smoke options. Unknown or malformed <c>--smoke-*</c> arguments throw, so a typo cannot
    /// silently fall back to defaults and make a run test something other than what was asked for.
    /// </summary>
    public static SmokeTestOptions Parse(IReadOnlyList<string> userArgs)
    {
        ArgumentNullException.ThrowIfNull(userArgs);
        ulong seed = DefaultSeed;
        string? screenshotDirectory = null;

        foreach (string arg in userArgs)
        {
            if (arg == EnableFlag || !arg.StartsWith(OptionPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            if (arg.StartsWith(SeedPrefix, StringComparison.Ordinal))
            {
                seed = ParseSeed(arg[SeedPrefix.Length..]);
            }
            else if (arg.StartsWith(ScreenshotPrefix, StringComparison.Ordinal))
            {
                screenshotDirectory = ParseDirectory(arg[ScreenshotPrefix.Length..]);
            }
            else
            {
                throw new ArgumentException($"Unknown smoke-test option '{arg}'.", nameof(userArgs));
            }
        }

        return new SmokeTestOptions(seed, screenshotDirectory);
    }

    private static ulong ParseSeed(string text)
    {
        // The title screen treats seed 0 as "no seed entered", so it is rejected here too.
        if (!ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong seed) || seed == 0)
        {
            throw new ArgumentException($"--smoke-seed expects a positive integer, got '{text}'.");
        }

        return seed;
    }

    private static string ParseDirectory(string text)
    {
        if (!Path.IsPathFullyQualified(text))
        {
            throw new ArgumentException($"--smoke-screenshots expects an absolute directory, got '{text}'.");
        }

        return text;
    }
}
