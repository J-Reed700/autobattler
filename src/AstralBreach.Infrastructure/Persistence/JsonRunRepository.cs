using AstralBreach.Application.Ports;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence.RunSaves;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file adapter for <see cref="IRunRepository"/>. Writes a versioned <see cref="RunSaveEnvelope"/> holding the run
/// and its map as save DTOs, mapped to and from the Domain at this boundary.
/// </summary>
public sealed class JsonRunRepository : IRunRepository
{
    /// <summary>
    /// Bump whenever the envelope or anything serialized inside it changes shape. Files with any other
    /// version load as <see cref="SaveLoadStatus.Incompatible"/>.
    /// </summary>
    public const int CurrentSchemaVersion = 1;

    private readonly VersionedSaveFile _file;

    public JsonRunRepository(string saveFilePath)
    {
        _file = new VersionedSaveFile(saveFilePath, CurrentSchemaVersion);
    }

    public void Save(SavedRun savedRun)
    {
        ArgumentNullException.ThrowIfNull(savedRun);
        _file.Write(new RunSaveEnvelope
        {
            SchemaVersion = CurrentSchemaVersion,
            Run = RunDto.FromDomain(savedRun.Memento),
            Map = ActMapDto.FromDomain(savedRun.Map)
        });
    }

    public SaveLoadResult<SavedRun> Load()
    {
        SaveLoadResult<RunSaveEnvelope> read = _file.Read<RunSaveEnvelope>();
        return read.IsLoaded ? ToSavedRun(read.Value) : read.AsFailure<SavedRun>();
    }

    public void DeleteSave() => _file.Delete();

    private static SaveLoadResult<SavedRun> ToSavedRun(RunSaveEnvelope envelope)
    {
        RunMemento memento;
        try
        {
            memento = envelope.Run.ToDomain();
        }
        catch (InvalidDataException ex)
        {
            return SaveLoadResult.Unusable<SavedRun>(SaveLoadStatus.Corrupt, $"Saved run is inconsistent: {ex.Message}");
        }

        try
        {
            return SaveLoadResult.Loaded(new SavedRun(memento, envelope.Map.ToDomain()));
        }
        catch (InvalidDataException ex)
        {
            return SaveLoadResult.Unusable<SavedRun>(SaveLoadStatus.Corrupt, $"Saved map is inconsistent: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            return SaveLoadResult.Unusable<SavedRun>(SaveLoadStatus.Corrupt, $"Saved map is inconsistent: {ex.Message}");
        }
    }
}
