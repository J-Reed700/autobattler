using AstralBreach.Domain.Meta;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Persistence port for loading and saving cross-run meta progression and run history.
/// </summary>
public interface IMetaRepository
{
    /// <summary>Reads the saved profile without side effects. Never throws for a missing, outdated or damaged file.</summary>
    SaveLoadResult<MetaProfile> Load();

    void Save(MetaProfile profile);

    /// <summary>
    /// Moves an unusable save out of the way (replacing any older preserved copy) so the next
    /// <see cref="Save"/> starts fresh without destroying the player's data. Does nothing if there is no save.
    /// </summary>
    void PreserveUnreadableSave();
}
