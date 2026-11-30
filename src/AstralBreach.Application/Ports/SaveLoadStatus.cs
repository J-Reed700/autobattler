namespace AstralBreach.Application.Ports;

/// <summary>
/// Outcome of reading a save file. Repositories report problems through this instead of throwing,
/// because a bad save on disk is an expected condition the player must be able to recover from.
/// </summary>
public enum SaveLoadStatus
{
    /// <summary>The save was read and is usable.</summary>
    Loaded,

    /// <summary>No save exists.</summary>
    NotFound,

    /// <summary>The save is readable JSON but was written by a schema this build does not understand (legacy or newer).</summary>
    Incompatible,

    /// <summary>The save could not be read or parsed, or its contents are internally inconsistent.</summary>
    Corrupt
}
