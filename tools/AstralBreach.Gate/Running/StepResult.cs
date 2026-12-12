using AstralBreach.Gate.Selection;

namespace AstralBreach.Gate.Running;

/// <summary>A step this run executed, and how it ended.</summary>
internal sealed record StepResult(StepToRun Planned, StepOutcome Outcome);
