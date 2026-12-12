using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Commands;

/// <summary>Prints every step with what it runs and the inputs it reads, then the paths no step reads.</summary>
internal sealed class ListCommand(Workspace workspace, TextWriter output)
{
    public int Run()
    {
        foreach (Step step in workspace.Steps)
        {
            output.WriteLine($"{step.Id}: {step.Action.Describe()}");
            foreach (StepInput input in step.Inputs)
            {
                output.WriteLine($"    {input.Spec.Describe()}  ({input.Reason})");
            }
        }

        output.WriteLine("inert (no step reads these):");
        foreach (InertPath inert in InertPaths.All)
        {
            output.WriteLine($"    {inert.Paths.Describe()}  ({inert.Reason})");
        }

        return ExitCodes.Passed;
    }
}
