using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Services;

/// <summary>
/// A saved run that passed every check in <see cref="SavedRunResumer.Inspect"/>. Deliberately opaque:
/// the Client only needs to know a resumable run exists, not what it contains.
/// </summary>
public sealed class ResumableRun
{
    internal ResumableRun(SavedRun savedRun)
    {
        SavedRun = savedRun;
    }

    internal SavedRun SavedRun { get; }
}
