using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Persistence port for loading and saving cross-run meta progression and run history.
/// </summary>
public interface IMetaRepository
{
    MetaProfile Load();
    void Save(MetaProfile profile);
}
