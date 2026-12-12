using AstralBreach.Gate.Fingerprints;

namespace AstralBreach.Gate.Ab;

/// <summary>Balance reports kept by the fingerprint of the run that printed them, shared by every worktree.</summary>
internal sealed class ReportStore(string directory)
{
    public string PathOf(Fingerprint fingerprint)
    {
        ArgumentNullException.ThrowIfNull(fingerprint);
        return Path.Combine(directory, fingerprint.Value + ".md");
    }

    public bool TryRead(Fingerprint fingerprint, out string report)
    {
        string path = PathOf(fingerprint);
        if (!File.Exists(path))
        {
            report = "";
            return false;
        }

        report = File.ReadAllText(path);
        return true;
    }

    /// <summary>Keeps a report through a temporary file and a rename, so a reader never sees half of one.</summary>
    public void Save(Fingerprint fingerprint, string report)
    {
        string path = PathOf(fingerprint);
        Directory.CreateDirectory(directory);
        string temporary = $"{path}.{Environment.ProcessId}.tmp";
        File.WriteAllText(temporary, report);
        File.Move(temporary, path, overwrite: true);
    }
}
