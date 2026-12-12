namespace AstralBreach.Gate.Catalog;

/// <summary>What a step does once its build is done. Its description enters the step's fingerprint.</summary>
internal abstract record StepAction(BuildTarget Build)
{
    public abstract string Describe();
}
