namespace AstralBreach.Application.Services;

/// <summary>
/// A saved run that <see cref="SavedRunResumer.Inspect"/> restored successfully. Deliberately opaque:
/// the Client only needs to know a resumable run exists, not what it contains.
/// </summary>
public sealed class ResumableRun
{
    internal ResumableRun()
    {
    }
}
