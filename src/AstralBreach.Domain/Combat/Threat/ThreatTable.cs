using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Threat;

/// <summary>
/// Tracks per-unit accumulated aggro/threat from damage, Bulwark tanking, support healing/shielding, and status
/// infliction, together with active target locks for hysteresis and deterministic decay.
/// </summary>
public sealed class ThreatTable : IReadOnlyThreatTable
{
    private readonly Dictionary<(UnitId ActorId, UnitId OpponentId), double> _threat = [];
    private readonly Dictionary<UnitId, UnitId> _locks = [];

    public double ThreatOf(UnitId actorId, UnitId opponentId) =>
        _threat.TryGetValue((actorId, opponentId), out double value) ? value : 0.0;

    public UnitId? LockedTargetOf(UnitId actorId) =>
        _locks.TryGetValue(actorId, out UnitId targetId) ? targetId : null;

    public IReadOnlyList<(UnitId ActorId, UnitId OpponentId, double Threat)> OrderedEntries() =>
        _threat
            .OrderBy(pair => pair.Key.ActorId)
            .ThenBy(pair => pair.Key.OpponentId)
            .Select(pair => (pair.Key.ActorId, pair.Key.OpponentId, pair.Value))
            .ToList();

    public IReadOnlyList<(UnitId ActorId, UnitId TargetId)> OrderedLocks() =>
        _locks
            .OrderBy(pair => pair.Key)
            .Select(pair => (pair.Key, pair.Value))
            .ToList();

    public void RecordDamage(Unit source, Unit target, int finalDamage)
    {
        if (source.Faction == target.Faction || finalDamage <= 0)
        {
            return;
        }

        double gain = finalDamage * ThreatTuning.DamageThreatFactor * ArchetypeMultiplier(source);
        AddThreat(target.Id, source.Id, gain);
    }

    public void RecordSupport(Unit source, HexCoord beneficiaryPos, int amount, IReadOnlyList<PositionedUnit> livingOpponents)
    {
        if (amount <= 0 || livingOpponents.Count == 0)
        {
            return;
        }

        double gain = amount * ThreatTuning.SupportThreatFactor * ArchetypeMultiplier(source);
        foreach (PositionedUnit opponent in livingOpponents)
        {
            if (beneficiaryPos.DistanceTo(opponent.Pos) <= ThreatTuning.SupportThreatRadius)
            {
                AddThreat(opponent.Unit.Id, source.Id, gain);
            }
        }
    }

    public void RecordStatus(Unit source, Unit target, int stacks)
    {
        if (source.Faction == target.Faction || stacks <= 0)
        {
            return;
        }

        double gain = stacks * ThreatTuning.StatusThreatPerStack * ArchetypeMultiplier(source);
        AddThreat(target.Id, source.Id, gain);
    }

    public void LockTarget(UnitId actorId, UnitId targetId) => _locks[actorId] = targetId;

    public void ClearActor(UnitId actorId)
    {
        _locks.Remove(actorId);
        foreach ((UnitId ActorId, UnitId OpponentId) key in _threat.Keys.Where(k => k.ActorId == actorId).ToList())
        {
            _threat.Remove(key);
        }
    }

    public void SeedSquadThreat(IEnumerable<Unit> actors, UnitId targetId, double amount)
    {
        if (amount <= 0.0)
        {
            return;
        }

        foreach (Unit actor in actors)
        {
            if (actor.IsAlive)
            {
                AddThreat(actor.Id, targetId, amount);
            }
        }
    }

    public UnitId? HighestThreatOpponentOf(UnitId actorId, IEnumerable<Unit> candidates)
    {
        UnitId? bestId = null;
        double bestValue = 0.0;
        foreach (Unit candidate in candidates)
        {
            if (!candidate.IsAlive)
            {
                continue;
            }

            double value = ThreatOf(actorId, candidate.Id);
            if (value > bestValue + ThreatTuning.ThreatTieEpsilon ||
                (value > 0.0 && Math.Abs(value - bestValue) <= ThreatTuning.ThreatTieEpsilon && (!bestId.HasValue || candidate.Id < bestId.Value)))
            {
                bestValue = value;
                bestId = candidate.Id;
            }
        }

        return bestId;
    }

    public void DecayTick()
    {
        if (_threat.Count == 0)
        {
            return;
        }

        List<(UnitId ActorId, UnitId OpponentId)> keys = [.. _threat.Keys.OrderBy(k => k.ActorId).ThenBy(k => k.OpponentId)];
        foreach ((UnitId ActorId, UnitId OpponentId) key in keys)
        {
            double decayed = _threat[key] * ThreatTuning.ThreatRetentionPerTick;
            if (decayed < ThreatTuning.PruneThreshold)
            {
                _threat.Remove(key);
            }
            else
            {
                _threat[key] = decayed;
            }
        }
    }

    public void Forget(UnitId unitId)
    {
        _locks.Remove(unitId);
        foreach (UnitId actorId in _locks.Where(kv => kv.Value == unitId).Select(kv => kv.Key).ToList())
        {
            _locks.Remove(actorId);
        }

        foreach ((UnitId ActorId, UnitId OpponentId) key in _threat.Keys.Where(k => k.ActorId == unitId || k.OpponentId == unitId).ToList())
        {
            _threat.Remove(key);
        }
    }

    private void AddThreat(UnitId actorId, UnitId opponentId, double amount)
    {
        if (amount <= 0.0)
        {
            return;
        }

        (UnitId, UnitId) key = (actorId, opponentId);
        _threat[key] = _threat.GetValueOrDefault(key) + amount;
    }

    private static double ArchetypeMultiplier(Unit unit) =>
        unit.MovementArchetype == MovementArchetype.Bulwark
            ? ThreatTuning.BulwarkThreatMultiplier
            : 1.0;
}
