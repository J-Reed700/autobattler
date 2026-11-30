using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests.Ratchet;

/// <summary>Runs the scan once for all ratchet tests and writes the human-readable report.</summary>
public sealed class ArchitectureScanFixture
{
    public ArchitectureScanFixture()
    {
        string root = RepositoryRoot.Find();
        Scan = ArchitectureScan.Run(root);
        ReportPath = ArchitectureReport.Write(Scan);
    }

    internal ArchitectureScan Scan { get; }

    /// <summary>Absolute path of the worst-offenders report (under the gitignored TestResults/).</summary>
    public string ReportPath { get; }
}
