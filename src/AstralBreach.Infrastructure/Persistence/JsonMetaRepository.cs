using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence.MetaSaves;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// JSON file adapter for <see cref="IMetaRepository"/>. Writes a versioned envelope holding the meta profile. A file it
/// can't use is set aside as it loads, under its name stamped with the time, so the fresh profile's first save can't
/// replace it.
/// </summary>
public sealed class JsonMetaRepository : IMetaRepository
{
    /// <summary>
    /// Bump whenever the envelope or the serialized profile changes shape. Files with any other version, or with
    /// none, load as <see cref="SaveLoadStatus.Incompatible"/>.
    /// </summary>
    public const int CurrentSchemaVersion = 1;

    private readonly VersionedSaveFile _file;
    private readonly TimeProvider _clock;

    public JsonMetaRepository(string metaFilePath)
        : this(metaFilePath, TimeProvider.System)
    {
    }

    /// <param name="metaFilePath">Where the profile is saved.</param>
    /// <param name="clock">Stamps the name an unusable file is set aside under.</param>
    public JsonMetaRepository(string metaFilePath, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _file = new VersionedSaveFile(metaFilePath, CurrentSchemaVersion);
        _clock = clock;
    }

    public SaveLoadResult<MetaProfile> Load(IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(content);
        SaveLoadResult<MetaProfile> loaded = Read(content);
        return loaded.IsUnusable ? SetAside(loaded) : loaded;
    }

    public void Save(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _file.Write(new MetaSaveEnvelope { SchemaVersion = CurrentSchemaVersion, Profile = MetaProfileDto.FromDomain(profile) });
    }

    private SaveLoadResult<MetaProfile> Read(IContentDefinitions content)
    {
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

    /// <summary>Moves the unusable file out of the fresh profile's way and adds to the diagnostic where it went.</summary>
    private SaveLoadResult<MetaProfile> SetAside(SaveLoadResult<MetaProfile> unusable)
    {
        string outcome;
        try
        {
            outcome = $"Set aside as {_file.SetAside(_clock.GetUtcNow())}.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            outcome = $"It could not be set aside: {ex.Message}";
        }

        return SaveLoadResult.Unusable<MetaProfile>(unusable.Status, $"{unusable.Diagnostic} {outcome}");
    }
}
