namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// A throwaway directory for save-file tests, deleted on dispose.
/// </summary>
internal sealed class TempSaveDirectory : IDisposable
{
    public TempSaveDirectory()
    {
        Root = Path.Combine(Path.GetTempPath(), $"ab_save_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(Root);
    }

    public string Root { get; }

    public string PathFor(string fileName) => Path.Combine(Root, fileName);

    public void Dispose()
    {
        if (Directory.Exists(Root))
        {
            Directory.Delete(Root, recursive: true);
        }
    }
}
