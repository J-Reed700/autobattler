namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// A fact that needs a folder's Unix permissions to hold against the test process. It is skipped on Windows, which has
/// no such permissions, and in a privileged process, which they don't stop.
/// </summary>
internal sealed class UnixPermissionsFactAttribute : FactAttribute
{
    public UnixPermissionsFactAttribute()
    {
        if (OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess)
        {
            Skip = "Needs Unix permissions that hold against the test process: not on Windows, and not as root.";
        }
    }
}
