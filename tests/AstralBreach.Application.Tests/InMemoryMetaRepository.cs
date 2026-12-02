using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;

namespace AstralBreach.Application.Tests;

/// <summary>Keeps the latest profile in memory and counts the saves, for tests of meta progress that don't exercise the file format.</summary>
internal sealed class InMemoryMetaRepository : IMetaRepository
{
    private SaveLoadResult<MetaProfile> _stored = SaveLoadResult.NotFound<MetaProfile>();

    public int SaveCount { get; private set; }

    public MetaProfile? Saved => _stored.Value;

    /// <summary>Makes loads find a save that can't be used.</summary>
    public void HoldUnusableSave(string diagnostic) => _stored = SaveLoadResult.Unusable<MetaProfile>(SaveLoadStatus.Corrupt, diagnostic);

    public SaveLoadResult<MetaProfile> Load(IContentDefinitions content) => _stored;

    public void Save(MetaProfile profile)
    {
        _stored = SaveLoadResult.Loaded(profile);
        SaveCount++;
    }
}
