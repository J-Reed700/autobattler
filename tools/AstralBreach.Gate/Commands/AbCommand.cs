using AstralBreach.Gate.Ab;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Commands;

/// <summary>
/// The A/B of a branch's gameplay: the balance run at the merge-base against the working tree's. Each side's report is
/// kept by its fingerprint, so a base already run (by any worktree) is not run again, and a side whose inputs equal
/// the other's shares its run. The base builds in a scratch checkout, never in one someone works in.
/// </summary>
internal sealed class AbCommand(Workspace workspace, GateTools tools, TextWriter output)
{
    private const int ShortCommit = 12;
    private readonly ReportStore _store = new(workspace.Store.AbReports);

    public async Task<int> RunAsync(CancellationToken cancellation)
    {
        string baseCommit = ChangeSet.BaseOf(workspace.Git);
        Toolchain toolchain = Toolchain.Probe(tools, workspace.Layout.Root);
        Fingerprint baseFingerprint = BalanceRun.FingerprintOf(CommitSnapshot.Load(workspace.Git, baseCommit), toolchain);
        Fingerprint tipFingerprint = BalanceRun.FingerprintOf(workspace.Snapshot, toolchain);
        LogFolder logs = LogFolder.Create();
        var limits = GateLimits.FromEnvironment();
        var launcher = new BalanceRunLauncher(tools, logs, new RunSlots(workspace.Store, limits, workspace.Layout.Root).Jobs);
        output.WriteLine($"ab: base {baseCommit[..ShortCommit]} against the working tree; logs in {logs.Path}");

        Task<BalanceReport> tip = ReportAsync(
            tipFingerprint,
            "tip",
            token => RunTipAsync(launcher, limits, token),
            () => BalanceRun.FingerprintOf(WorkingTreeSnapshot.Load(workspace.Git), toolchain) == tipFingerprint,
            cancellation);
        Task<BalanceReport> baseSide = baseFingerprint == tipFingerprint
            ? tip
            : ReportAsync(
                baseFingerprint,
                "base",
                token => RunBaseAsync(launcher, limits, baseCommit, token),
                canSave: static () => true,
                cancellation);
        if (baseFingerprint == tipFingerprint)
        {
            output.WriteLine("ab: the balance runner's inputs are the same at the base and the tip, so one run serves both");
        }

        BalanceReport baseReport = await baseSide.ConfigureAwait(false);
        BalanceReport tipReport = await tip.ConfigureAwait(false);
        var printer = new AbPrinter(output);
        ReportDifferences differences = ReportComparer.Compare(baseReport, tipReport);
        printer.Differences(differences);
        printer.Spread(DifficultySpread.Of(baseReport), DifficultySpread.Of(tipReport));
        return differences.None ? ExitCodes.Passed : ExitCodes.Failed;
    }

    /// <summary>A side's report: kept from an earlier run when one reads back, else run now and kept if its inputs did not move.</summary>
    private async Task<BalanceReport> ReportAsync(
        Fingerprint fingerprint, string side, Func<CancellationToken, Task<string>> run, Func<bool> canSave, CancellationToken cancellation)
    {
        if (_store.TryRead(fingerprint, out string kept))
        {
            try
            {
                BalanceReport report = BalanceReportParser.Parse(kept);
                output.WriteLine($"ab: {side} report kept from an earlier run: {_store.PathOf(fingerprint)}");
                return report;
            }
            catch (GateException damaged)
            {
                output.WriteLine($"ab: the kept {side} report {_store.PathOf(fingerprint)} does not read back ({damaged.Message}), so the {side} runs again");
            }
        }

        string printed = await run(cancellation).ConfigureAwait(false);
        BalanceReport parsed = BalanceReportParser.Parse(printed);
        if (canSave())
        {
            _store.Save(fingerprint, printed);
            output.WriteLine($"ab: {side} ran: {_store.PathOf(fingerprint)}");
        }
        else
        {
            output.WriteLine($"ab: {side} ran, but its inputs changed while it ran, so the report was not saved");
        }

        return parsed;
    }

    private Task<string> RunTipAsync(BalanceRunLauncher launcher, GateLimits limits, CancellationToken cancellation)
    {
        string root = workspace.Layout.Root;
        return launcher.RunAsync(root, new RunSlots(workspace.Store, limits, root).BuildOutput(BuildConfigurations.Debug), "tip", cancellation);
    }

    /// <summary>One A/B at a time per base commit owns its scratch checkout, from creating it to removing it.</summary>
    private async Task<string> RunBaseAsync(BalanceRunLauncher launcher, GateLimits limits, string baseCommit, CancellationToken cancellation)
    {
        string name = $"ab-{baseCommit[..ShortCommit]}";
        using Slot owner = await new SlotPool(workspace.Store.Locks, name, 1).AcquireAsync(cancellation).ConfigureAwait(false);
        using ScratchWorktree scratch = ScratchWorktree.Create(workspace.Git, Path.Combine(workspace.Store.AbWorktrees, name), baseCommit);
        SlotPool buildOutput = new RunSlots(workspace.Store, limits, scratch.Root).BuildOutput(BuildConfigurations.Debug);
        return await launcher.RunAsync(scratch.Root, buildOutput, "base", cancellation).ConfigureAwait(false);
    }
}
