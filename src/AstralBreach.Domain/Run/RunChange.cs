using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>What a command does to the run: the state it moves to, or the error it is refused with, leaving the run as it was.</summary>
internal sealed record RunChange
{
    private RunChange(RunState? next, RunOperationError error)
    {
        Next = next;
        Error = error;
    }

    /// <summary>The state the run moves to; null when the command is refused.</summary>
    public RunState? Next { get; }

    public RunOperationError Error { get; }

    public static RunChange To(RunState next) => new(next, RunOperationError.None);

    public static RunChange Refused(RunOperationError error) => new(next: null, error);
}
