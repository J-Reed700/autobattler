namespace AstralBreach.Gate.Running;

/// <summary>A command that ran to its end, and the log it wrote.</summary>
internal sealed record CommandRun(ProcessResult Result, string Log);
