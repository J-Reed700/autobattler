using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The smoke run starts, saves and ends runs, writing a run save and meta progress into <c>user://</c>, so it must
/// never run against a player's real profile. The guard fails closed: the driver proceeds only when
/// <c>user://</c> resolves inside the system temp directory. tools/smoke.sh satisfies this by pointing HOME and
/// XDG_DATA_HOME at a fresh <c>mktemp</c> directory; a hand-launched <c>--smoke-test</c> against a real profile,
/// fresh or not, is refused before anything is written.
/// </summary>
public static class UserDataGuard
{
    /// <summary>Returns the user data directory, or throws unless it lies inside the system temp directory.</summary>
    public static string RequireThrowawayUserData()
    {
        string userData = NormalizeDirectory(OS.GetUserDataDir());
        string tempRoot = NormalizeDirectory(Path.GetTempPath());
        return userData.StartsWith(tempRoot, StringComparison.Ordinal)
            ? userData
            : throw new SmokeTestFailure(
                $"user data directory '{userData}' is not inside the temp directory '{tempRoot}'; " +
                "run the smoke test through tools/smoke.sh, which points user data at a throwaway temp directory");
    }

    // Full path with exactly one trailing separator, so "/tmp/run" counts as inside "/tmp/" but "/tmpfoo" does not.
    private static string NormalizeDirectory(string path) =>
        Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)) + Path.DirectorySeparatorChar;
}
