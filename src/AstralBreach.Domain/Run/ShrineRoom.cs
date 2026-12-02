using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Answering the shrine node's anomaly event, <see cref="EventId"/>.</summary>
internal sealed record ShrineRoom(AnomalyEventDefId EventId) : RunRoom
{
    public override RunPhase Phase => RunPhase.AnomalyShrine;
}
