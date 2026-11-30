using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Everything needed to resume a run. The map travels with the memento so a resumed run keeps the exact
/// map it was played on, even after content or the map generator change.
/// </summary>
public sealed record SavedRun(RunMemento Memento, ActMap Map);
