using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;

namespace AstralBreach.Application.Services;

/// <summary>The store behind an unsaved progression (<see cref="MetaProgression.Unsaved"/>): it holds no profile and keeps none.</summary>
internal sealed class UnsavedMetaRepository : IMetaRepository
{
    public SaveLoadResult<MetaProfile> Load(IContentDefinitions content) => SaveLoadResult.NotFound<MetaProfile>();

    public void Save(MetaProfile profile)
    {
        // Dropped: an unsaved progression's changes last only as long as the progression.
    }
}
