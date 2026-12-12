namespace AstralBreach.Gate.Catalog;

/// <summary>A step that passes when its project builds.</summary>
internal sealed record BuildCheck(BuildTarget Build) : StepAction(Build)
{
    public override string Describe() => $"build {Build}";
}
