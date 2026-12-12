namespace AstralBreach.Gate.Cli;

/// <summary>Print which steps a path selects, and why.</summary>
internal sealed record ExplainRequest(string Path) : GateRequest;
