namespace AstralBreach.Gate.Catalog;

/// <summary>A step that runs a test project's tests on its build.</summary>
internal sealed record TestRun(BuildTarget Build) : StepAction(Build)
{
    public override string Describe() => $"test {Build}";
}
