using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence.MetaSaves;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file adapter for <see cref="IMetaRepository"/>. Writes a versioned envelope holding the meta profile.
/// </summary>
public sealed class JsonMetaRepository : IMetaRepository
{
    /// <summary>
    /// Bump whenever the envelope or the serialized profile changes shape. Files with any other version, or with
    /// none, load as <see cref="SaveLoadStatus.Incompatible"/>.
    /// </summary>
    public const int CurrentSchemaVersion = 1;

    private readonly VersionedSaveFile _file;

    public JsonMetaRepository(string metaFilePath)
    {
        _file = new VersionedSaveFile(metaFilePath, CurrentSchemaVersion);
    }

    public SaveLoadResult<MetaProfile> Load(IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(content);
        SaveLoadResult<MetaSaveEnvelope> read = _file.Read<MetaSaveEnvelope>();
        if (!read.IsLoaded)
        {
            return read.AsFailure<MetaProfile>();
        }

        try
        {
            return SaveLoadResult.Loaded(read.Value.Profile.ToDomain(content));
        }
        catch (InvalidDataException ex)
        {
            return SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Corrupt, ex.Message);
        }
        catch (InvalidIdException ex)
        {
            return SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Corrupt, ex.Message);
        }
        catch (UnreachableStateException ex)
        {
            return SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Corrupt, ex.Message);
        }
        catch (UnknownContentException ex)
        {
            return SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Incompatible, ex.Message);
        }
    }

    public void Save(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _file.Write(new MetaSaveEnvelope { SchemaVersion = CurrentSchemaVersion, Profile = MetaProfileDto.FromDomain(profile) });
    }
}
