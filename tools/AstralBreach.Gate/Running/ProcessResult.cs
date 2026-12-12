namespace AstralBreach.Gate.Running;

/// <summary>How a command ended and how long it took.</summary>
internal sealed record ProcessResult(int ExitCode, TimeSpan Took)
{
    public bool Succeeded => ExitCode == 0;
}
