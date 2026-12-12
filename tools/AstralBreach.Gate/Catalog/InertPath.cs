using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Catalog;

/// <summary>Paths no step reads, and why that is so.</summary>
internal sealed record InertPath(InputSpec Paths, string Reason);
