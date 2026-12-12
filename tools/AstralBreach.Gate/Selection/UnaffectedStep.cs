using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Selection;

/// <summary>A step no changed path is an input of: its inputs are as they are on the trunk it forks from.</summary>
internal sealed record UnaffectedStep(Step Step) : PlannedStep(Step);
