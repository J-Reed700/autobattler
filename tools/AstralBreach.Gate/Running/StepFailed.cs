namespace AstralBreach.Gate.Running;

/// <summary>The step's command, or a command it needs, failed; the log says why.</summary>
internal sealed record StepFailed(string Reason, string Log) : StepOutcome;
