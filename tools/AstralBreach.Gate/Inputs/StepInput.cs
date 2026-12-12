namespace AstralBreach.Gate.Inputs;

/// <summary>An input of a step and why the step reads it, for <c>--explain</c>.</summary>
internal sealed record StepInput(InputSpec Spec, string Reason);
