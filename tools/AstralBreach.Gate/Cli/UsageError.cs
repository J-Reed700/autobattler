namespace AstralBreach.Gate.Cli;

/// <summary>Arguments the gate does not understand, and what is wrong with them.</summary>
internal sealed record UsageError(string Problem) : GateRequest;
