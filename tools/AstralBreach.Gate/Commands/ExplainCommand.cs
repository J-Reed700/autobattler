using AstralBreach.Gate.Coverage;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Commands;

/// <summary>
/// Prints what a change to one path selects, and why: the steps that read it, why no step does, that the gate itself
/// is made from it, or that nothing accounts for it.
/// </summary>
internal sealed class ExplainCommand(Workspace workspace, TextWriter output)
{
    public int Run(string path)
    {
        string relative = RelativeToRoot(path);
        bool present = workspace.Snapshot.Contains(relative);
        string change = present ? $"An edit to {relative}" : $"Adding {relative}, which is not in the working tree,";
        switch (workspace.Classifier().Classify(new PathChange(relative, present ? ChangeKind.Edited : ChangeKind.Added)))
        {
            case GatePath:
                output.WriteLine($"{change} selects every step: the gate itself is built or started from it.");
                break;
            case ClaimedPath claimed:
                output.WriteLine($"{change} selects {claimed.Claims.Length} of {workspace.Steps.Length} steps:");
                foreach (Claim claim in claimed.Claims)
                {
                    output.WriteLine($"    {claim.Step}: reads {claim.Input.Spec.Describe()} ({claim.Input.Reason})");
                }

                break;
            case InertMatch inert:
                output.WriteLine($"{change} selects no step: {inert.Reason}.");
                break;
            case UnmappedPath:
                output.WriteLine($"{change} selects every step: no step claims it, so each counts it as an input. Add what reads it to DeclaredInputs, or list it in InertPaths.");
                break;
            case PathCoverage other:
                throw new InvalidOperationException($"Unknown coverage {other}.");
        }

        return ExitCodes.Passed;
    }

    /// <summary>The path from the repository root, whether given from the current folder or absolute.</summary>
    private string RelativeToRoot(string path)
    {
        string relative = Path.GetRelativePath(workspace.Layout.Root, Path.GetFullPath(path)).Replace('\\', '/');
        return relative == "." || relative.StartsWith("../", StringComparison.Ordinal) || relative == ".."
            ? throw new GateException($"{path} is not inside the repository at {workspace.Layout.Root}.")
            : relative;
    }
}
