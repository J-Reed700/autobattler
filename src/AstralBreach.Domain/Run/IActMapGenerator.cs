using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public interface IActMapGenerator
{
    ActMap Generate(
        int actNumber,
        ulong seed,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units);
}
