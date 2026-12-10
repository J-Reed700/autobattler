using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Threat;

/// <summary>Empty threat table used before combat begins or in unit tests without live threat.</summary>
public sealed class EmptyThreatTable : IReadOnlyThreatTable
{
    public static EmptyThreatTable Instance { get; } = new();

    private EmptyThreatTable()
    {
    }

    public double ThreatOf(UnitId actorId, UnitId opponentId) => 0.0;

    public UnitId? LockedTargetOf(UnitId actorId) => null;

    public double CommanderThreatOf(Faction commanderFaction, UnitId attackerId) => 0.0;

    public IReadOnlyList<(UnitId ActorId, UnitId OpponentId, double Threat)> OrderedEntries() => [];

    public IReadOnlyList<(UnitId ActorId, UnitId TargetId)> OrderedLocks() => [];

    public IReadOnlyList<(Faction CommanderFaction, UnitId AttackerId, double Threat)> OrderedCommanderThreats() => [];
}
