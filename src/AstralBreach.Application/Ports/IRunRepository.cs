namespace AstralBreach.Application.Ports;

/// <summary>
/// Persistence port for saving and resuming an in-progress roguelike run.
/// </summary>
public interface IRunRepository
{
    void Save(SavedRun savedRun);

    /// <summary>Reads the current save. Never throws for a missing, unreadable, outdated or malformed file.</summary>
    SaveLoadResult<SavedRun> Load();

    void DeleteSave();
}
