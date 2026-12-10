using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Threat;

/// <summary>Read-only view of combat threat accumulated against each unit, active target locks, and recent Commander attackers.</summary>
public interface IReadOnlyThreatTable
{
    double ThreatOf(UnitId actorId, UnitId opponentId);

    UnitId? LockedTargetOf(UnitId actorId);

    double CommanderThreatOf(Faction commanderFaction, UnitId attackerId);

    IReadOnlyList<(UnitId ActorId, UnitId OpponentId, double Threat)> OrderedEntries();

    IReadOnlyList<(UnitId ActorId, UnitId TargetId)> OrderedLocks();

    IReadOnlyList<(Faction CommanderFaction, UnitId AttackerId, double Threat)> OrderedCommanderThreats();
}
