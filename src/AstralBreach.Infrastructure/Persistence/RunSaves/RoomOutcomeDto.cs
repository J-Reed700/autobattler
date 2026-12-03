using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of a <see cref="RoomOutcome"/>: what the room did and the amounts that go with it.</summary>
internal sealed class RoomOutcomeDto
{
    public required RoomOutcomeKind Kind { get; init; }
    public required int Salvage { get; init; }
    public required string ResultText { get; init; }

    public static RoomOutcomeDto FromDomain(RoomOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        return new RoomOutcomeDto { Kind = outcome.Kind, Salvage = outcome.Salvage, ResultText = outcome.ResultText };
    }

    public RoomOutcome ToDomain() => new(Kind, Salvage, ResultText);
}
