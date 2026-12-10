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

    public UnitId? HighestThreatOpponentOf(UnitId actorId, IEnumerable<Unit> candidates) =>
        ThreatRanking.SelectTop(
            candidates.Where(static c => c.IsAlive),
            c => ThreatOf(actorId, c.Id),
            static c => c.Id)?.Item.Id;

    public void DecayTick()
    {
        DecayMap(_threat, ThreatTuning.ThreatRetentionPerTick, static k => k.ActorId, static k => k.OpponentId);
        DecayMap(_commanderThreats, ThreatTuning.CommanderThreatRetentionPerTick, static k => k.CommanderFaction, static k => k.AttackerId);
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

        foreach ((Faction CommanderFaction, UnitId AttackerId) key in _commanderThreats.Keys.Where(k => k.AttackerId == unitId).ToList())
        {
            _commanderThreats.Remove(key);
        }
    }

    private static void DecayMap<TKey, TFirst, TSecond>(
        Dictionary<TKey, double> map,
        double retentionPerTick,
        Func<TKey, TFirst> firstOrder,
        Func<TKey, TSecond> secondOrder)
        where TKey : notnull
    {
        if (map.Count == 0)
        {
            return;
        }

        List<TKey> keys = [.. map.Keys.OrderBy(firstOrder).ThenBy(secondOrder)];
        foreach (TKey key in keys)
        {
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
