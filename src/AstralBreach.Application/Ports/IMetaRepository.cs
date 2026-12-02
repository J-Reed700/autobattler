using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Persistence port for loading and saving cross-run meta progression and run history.
/// </summary>
public interface IMetaRepository
{
    /// <summary>
    /// Reads the saved profile without side effects, restoring it against <paramref name="content"/>. Never throws for a
    /// missing, outdated, damaged or content-mismatched file.
    /// </summary>
    SaveLoadResult<MetaProfile> Load(IContentDefinitions content);

    void Save(MetaProfile profile);
}
