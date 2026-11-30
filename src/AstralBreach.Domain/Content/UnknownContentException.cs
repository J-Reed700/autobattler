namespace AstralBreach.Domain.Content;

/// <summary>
/// Thrown when restored state refers to content this build doesn't define, typically because the content was removed
/// after the state was saved. The message names every missing reference.
/// </summary>
public sealed class UnknownContentException : Exception
{
    public UnknownContentException(string message)
        : base(message)
    {
    }
}
