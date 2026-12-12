namespace AstralBreach.Gate.Commands;

/// <summary>
/// Refuses to run checks while a variable that changes what the tests do is set: ASTRAL_UPDATE_GOLDEN writes goldens
/// instead of comparing, ASTRAL_UPDATE_ARCH_BASELINE rewrites the architecture baseline, the effect trace variables
/// write traces. A run in any of those modes proves nothing, so it is neither run nor recorded.
/// </summary>
internal static class EnvironmentGuard
{
    private const string Prefix = "ASTRAL_";

    public static void RequireCheckingMode()
    {
        string[] set =
        [
            .. Environment.GetEnvironmentVariables().Keys.Cast<string>()
                .Where(name => name.StartsWith(Prefix, StringComparison.Ordinal) && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name)))
                .Order(StringComparer.Ordinal),
        ];
        if (set.Length > 0)
        {
            throw new GateException(
                $"{string.Join(", ", set)} {(set.Length == 1 ? "is" : "are")} set, which switches tests out of checking; unset it, or run the one test or script by hand to update a golden.");
        }
    }
}
