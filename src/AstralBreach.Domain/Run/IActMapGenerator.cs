using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Run;

public interface IActMapGenerator
{
    ActMap Generate(
        int actNumber,
        ulong seed,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events);
}
