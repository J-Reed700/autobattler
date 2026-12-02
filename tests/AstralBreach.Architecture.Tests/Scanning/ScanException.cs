namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Raised when the scanner cannot make sense of a file (unbalanced brackets, unexpected accessor syntax).
/// The architecture tests fail loudly instead of silently measuring a misparsed file.
/// </summary>
public sealed class ScanException : Exception
{
    public ScanException()
    {
    }

    public ScanException(string message)
        : base(message)
    {
    }

    public ScanException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
