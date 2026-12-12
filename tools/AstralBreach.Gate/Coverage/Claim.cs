using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Coverage;

/// <summary>A step that reads a path, through which of its inputs.</summary>
internal sealed record Claim(StepId Step, StepInput Input);
