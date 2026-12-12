using System.Globalization;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;

namespace AstralBreach.Gate.Caching;

/// <summary>
/// The passes the gate has seen, one small file per step and fingerprint, shared by every worktree. It records
/// passes only: a failure is never remembered, so a failed step always runs again. A file that does not read back as
/// the pass its name promises is reported as damaged and counts as a miss.
/// </summary>
internal sealed class PassCache(string directory)
{
    private const string StepKey = "step";
    private const string FingerprintKey = "fingerprint";
    private const string PassedKey = "passed";
    private const string SecondsKey = "seconds";
    private const string WorktreeKey = "worktree";
    private const string CommitKey = "commit";

    public CacheLookup Lookup(StepId step, Fingerprint fingerprint)
    {
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(fingerprint);
        string path = PathOf(step, fingerprint);
        if (!File.Exists(path))
        {
            return new CacheMiss();
        }

        return Read(path, File.ReadAllLines(path), step, fingerprint);
    }

    /// <summary>Writes the pass through a temporary file and a rename, so a reader never sees half an entry.</summary>
    public void Record(PassRecord pass)
    {
        ArgumentNullException.ThrowIfNull(pass);
        string path = PathOf(pass.Step, pass.Fingerprint);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = $"{path}.{Environment.ProcessId}.tmp";
        File.WriteAllLines(temporary, Lines(pass));
        File.Move(temporary, path, overwrite: true);
    }

    private string PathOf(StepId step, Fingerprint fingerprint) => Path.Combine(directory, step.Value, fingerprint.Value);

    private static IEnumerable<string> Lines(PassRecord pass) =>
    [
        $"{StepKey}={pass.Step}",
        $"{FingerprintKey}={pass.Fingerprint}",
        $"{PassedKey}={pass.Passed.ToString("O", CultureInfo.InvariantCulture)}",
        $"{SecondsKey}={pass.Took.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture)}",
        $"{WorktreeKey}={pass.Worktree}",
        $"{CommitKey}={pass.Commit}",
    ];

    /// <summary>The pass the lines record, or why they are not this step's pass on this fingerprint.</summary>
    private static CacheLookup Read(string path, string[] lines, StepId step, Fingerprint fingerprint)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string line in lines)
        {
            int equals = line.IndexOf('=', StringComparison.Ordinal);
            if (equals <= 0 || !fields.TryAdd(line[..equals], line[(equals + 1)..]))
            {
                return new DamagedEntry(path, $"the line '{line}' is not a key=value of its own");
            }
        }

        string[] missing = [.. new[] { StepKey, FingerprintKey, PassedKey, SecondsKey, WorktreeKey, CommitKey }.Where(key => !fields.ContainsKey(key))];
        if (missing.Length > 0)
        {
            return new DamagedEntry(path, $"it lacks {string.Join(", ", missing)}");
        }

        if (fields[StepKey] != step.Value || fields[FingerprintKey] != fingerprint.Value)
        {
            return new DamagedEntry(path, $"it records {fields[StepKey]} on {fields[FingerprintKey]}");
        }

        return DateTimeOffset.TryParseExact(fields[PassedKey], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset passed)
            && double.TryParse(fields[SecondsKey], NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds)
            ? new CacheHit(new PassRecord(step, fingerprint, passed, TimeSpan.FromSeconds(seconds), fields[WorktreeKey], fields[CommitKey]))
            : new DamagedEntry(path, "its time or duration does not parse");
    }
}
