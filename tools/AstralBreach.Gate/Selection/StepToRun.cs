using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;

namespace AstralBreach.Gate.Selection;

/// <summary>A step this run executes, and the fingerprint a pass is recorded under.</summary>
internal sealed record StepToRun(Step Step, Fingerprint Fingerprint, string Why) : PlannedStep(Step);
