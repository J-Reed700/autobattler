namespace AstralBreach.Gate;

/// <summary>
/// A problem the gate reports to whoever ran it and stops on: a refused environment, a command that failed, or a
/// repository the input map cannot read. Anything else that throws is a bug in the gate and keeps its stack trace.
/// </summary>
internal sealed class GateException : Exception
{
    public GateException()
    {
    }

    public GateException(string message)
        : base(message)
    {
    }

    public GateException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
