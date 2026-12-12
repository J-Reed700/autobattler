namespace AstralBreach.Gate.Running;

/// <summary>The step's command succeeded.</summary>
internal sealed record StepPassed(TimeSpan Took, string Log) : StepOutcome;
