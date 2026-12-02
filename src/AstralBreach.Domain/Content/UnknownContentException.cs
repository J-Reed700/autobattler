namespace AstralBreach.Domain.Content;

/// <summary>
/// Thrown when a run or profile refers to content this build doesn't define: restored state whose content was removed
/// after it was saved, or a run started or taken to its next act with a commander or map the content lacks. The message
/// names every missing reference.
/// </summary>
public sealed class UnknownContentException : Exception
{
    public UnknownContentException(string message)
        : base(message)
    {
    }
}
