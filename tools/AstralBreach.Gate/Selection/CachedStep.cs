using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Selection;

/// <summary>A step a change reaches whose inputs, as they are now, have passed before.</summary>
internal sealed record CachedStep(Step Step, PassRecord Pass) : PlannedStep(Step);
