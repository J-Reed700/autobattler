using AstralBreach.Application.Ports;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// The golden run's save slot, kept in memory: it holds the run's latest save, which a golden keeps to enter a room
/// again, and it never writes a file, so a golden can't touch the player's data.
/// </summary>
internal sealed class KeptRunSave : IRunRepository
{
    private SavedRun? _saved;

    /// <summary>The run's latest save.</summary>
    /// <exception cref="InvalidOperationException">The run has saved nothing, or deleted its save.</exception>
    public SavedRun Latest => _saved ?? throw new InvalidOperationException("The golden run holds no save.");

    /// <summary>A slot already holding <paramref name="saved"/>, for a session to continue from.</summary>
    public static KeptRunSave Holding(SavedRun saved)
    {
        ArgumentNullException.ThrowIfNull(saved);
        var slot = new KeptRunSave();
        slot.Save(saved);
        return slot;
    }

    public void Save(SavedRun savedRun)
    {
        ArgumentNullException.ThrowIfNull(savedRun);
        _saved = savedRun;
    }

    public SaveLoadResult<SavedRun> Load() =>
        _saved is { } saved ? SaveLoadResult.Loaded(saved) : SaveLoadResult.NotFound<SavedRun>();

    public void DeleteSave() => _saved = null;
}
