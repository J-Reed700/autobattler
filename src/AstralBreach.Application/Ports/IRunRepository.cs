using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Persistence port for saving and resuming an in-progress roguelike run.
/// </summary>
public interface IRunRepository
{
    bool HasSavedRun();
    void Save(RunMemento memento);
    RunMemento? Load();
    void DeleteSave();
}
