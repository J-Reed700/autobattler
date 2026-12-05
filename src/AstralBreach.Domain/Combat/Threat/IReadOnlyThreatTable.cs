using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Threat;

/// <summary>Read-only view of combat threat accumulated against each unit and active target locks.</summary>
public interface IReadOnlyThreatTable
{
    double ThreatOf(UnitId actorId, UnitId opponentId);

    UnitId? LockedTargetOf(UnitId actorId);

    IReadOnlyList<(UnitId ActorId, UnitId OpponentId, double Threat)> OrderedEntries();

    IReadOnlyList<(UnitId ActorId, UnitId TargetId)> OrderedLocks();
}
