using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Threat;

/// <summary>
/// Tracks per-unit accumulated aggro/threat on enemy units (from damage, Bulwark tanking, support healing/shielding,
/// and status infliction), active target locks for hysteresis, recent attackers of a side's Commander or Boss for
/// Bulwark peeling, and deterministic decay.
/// </summary>
public sealed class ThreatTable : IReadOnlyThreatTable
{
    private readonly Dictionary<(UnitId ActorId, UnitId OpponentId), double> _threat = [];
    private readonly Dictionary<UnitId, UnitId> _locks = [];
    private readonly Dictionary<(Faction CommanderFaction, UnitId AttackerId), double> _commanderThreats = [];
    private readonly List<(UnitId ActorId, UnitId OpponentId)> _threatKeyBuffer = [];
    private readonly List<(Faction CommanderFaction, UnitId AttackerId)> _commanderKeyBuffer = [];
    private readonly List<UnitId> _lockKeyBuffer = [];

    public double ThreatOf(UnitId actorId, UnitId opponentId) =>
        _threat.TryGetValue((actorId, opponentId), out double value) ? value : 0.0;

    public UnitId? LockedTargetOf(UnitId actorId) =>
        _locks.TryGetValue(actorId, out UnitId targetId) ? targetId : null;

    public double CommanderThreatOf(Faction commanderFaction, UnitId attackerId) =>
        _commanderThreats.TryGetValue((commanderFaction, attackerId), out double value) ? value : 0.0;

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

    public IReadOnlyList<(Faction CommanderFaction, UnitId AttackerId, double Threat)> OrderedCommanderThreats() =>
        _commanderThreats
            .OrderBy(pair => pair.Key.CommanderFaction)
            .ThenBy(pair => pair.Key.AttackerId)
            .Select(pair => (pair.Key.CommanderFaction, pair.Key.AttackerId, pair.Value))
            .ToList();

    public void RecordDamage(Unit source, Unit target, int finalDamage)
    {
        if (source.Faction == target.Faction || finalDamage <= 0)
        {
            return;
        }

        if (target.IsLeader)
        {
            AddCommanderThreat(target.Faction, source.Id, finalDamage * ThreatTuning.DamageThreatFactor);
        }

        double gain = finalDamage * ThreatTuning.DamageThreatFactor * ArchetypeMultiplier(source);
        AddPassiveThreat(target, source.Id, gain);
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
            if (opponent.DistanceTo(beneficiaryPos) <= ThreatTuning.SupportThreatRadius)
            {
                AddPassiveThreat(opponent.Unit, source.Id, gain);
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
        AddPassiveThreat(target, source.Id, gain);
    }

    public void LockTarget(UnitId actorId, UnitId targetId) => _locks[actorId] = targetId;

    public void ClearActor(UnitId actorId)
    {
        _locks.Remove(actorId);
        _threatKeyBuffer.Clear();
        foreach ((UnitId ActorId, UnitId OpponentId) key in _threat.Keys)
        {
            if (key.ActorId == actorId)
            {
                _threatKeyBuffer.Add(key);
            }
        }

        RemoveBuffered(_threat, _threatKeyBuffer);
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

    public UnitId? HighestThreatOpponentOf(UnitId actorId, IEnumerable<Unit> candidates) =>
        ThreatRanking.SelectTop(
            candidates.Where(static c => c.IsAlive),
            c => ThreatOf(actorId, c.Id),
            static c => c.Id)?.Item.Id;

    public void DecayTick()
    {
        DecayMap(_threat, _threatKeyBuffer, ThreatTuning.ThreatRetentionPerTick);
        DecayMap(_commanderThreats, _commanderKeyBuffer, ThreatTuning.CommanderThreatRetentionPerTick);
    }

    public void Forget(UnitId unitId)
    {
        _locks.Remove(unitId);
        RemoveLocksTargeting(unitId);
        RemoveThreatInvolving(unitId);
        RemoveCommanderThreatsFrom(unitId);
    }

    private void RemoveLocksTargeting(UnitId targetId)
    {
        _lockKeyBuffer.Clear();
        foreach (KeyValuePair<UnitId, UnitId> pair in _locks)
        {
            if (pair.Value == targetId)
            {
                _lockKeyBuffer.Add(pair.Key);
            }
        }

        RemoveBuffered(_locks, _lockKeyBuffer);
    }

    private void RemoveThreatInvolving(UnitId unitId)
    {
        _threatKeyBuffer.Clear();
        foreach ((UnitId ActorId, UnitId OpponentId) key in _threat.Keys)
        {
            if (key.ActorId == unitId || key.OpponentId == unitId)
            {
                _threatKeyBuffer.Add(key);
            }
        }

        RemoveBuffered(_threat, _threatKeyBuffer);
    }

    private void RemoveCommanderThreatsFrom(UnitId attackerId)
    {
        _commanderKeyBuffer.Clear();
        foreach ((Faction CommanderFaction, UnitId AttackerId) key in _commanderThreats.Keys)
        {
            if (key.AttackerId == attackerId)
            {
                _commanderKeyBuffer.Add(key);
            }
        }

        RemoveBuffered(_commanderThreats, _commanderKeyBuffer);
    }

    private static void DecayMap<TKey>(Dictionary<TKey, double> map, List<TKey> keyBuffer, double retentionPerTick)
        where TKey : notnull
    {
        if (map.Count == 0)
        {
            return;
        }

        keyBuffer.Clear();
        foreach (TKey key in map.Keys)
        {
            keyBuffer.Add(key);
        }

        for (int i = 0; i < keyBuffer.Count; i++)
        {
            TKey key = keyBuffer[i];
            double decayed = map[key] * retentionPerTick;
            if (decayed < ThreatTuning.PruneThreshold)
            {
                map.Remove(key);
            }
            else
            {
                map[key] = decayed;
            }
        }

        keyBuffer.Clear();
    }

    private static void RemoveBuffered<TKey, TValue>(Dictionary<TKey, TValue> map, List<TKey> keyBuffer)
        where TKey : notnull
    {
        for (int i = 0; i < keyBuffer.Count; i++)
        {
            map.Remove(keyBuffer[i]);
        }

        keyBuffer.Clear();
    }

    private void AddPassiveThreat(Unit actor, UnitId opponentId, double amount)
    {
        // Player units ignore passive aggro and stick to their targeting roles and Taunts.
        if (actor.Faction == Faction.Enemy)
        {
            AddThreat(actor.Id, opponentId, amount);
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

    private void AddCommanderThreat(Faction commanderFaction, UnitId attackerId, double amount)
    {
        if (amount <= 0.0)
        {
            return;
        }

        (Faction, UnitId) key = (commanderFaction, attackerId);
        _commanderThreats[key] = _commanderThreats.GetValueOrDefault(key) + amount;
    }

    private static double ArchetypeMultiplier(Unit unit) =>
        unit.MovementArchetype == MovementArchetype.Bulwark
            ? ThreatTuning.BulwarkThreatMultiplier
            : 1.0;
}
