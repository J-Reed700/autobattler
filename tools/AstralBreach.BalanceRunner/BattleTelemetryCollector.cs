using System.Diagnostics.CodeAnalysis;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Deterministic passive reader of a battle's event stream capturing per-unit combat telemetry,
/// unattributed enemy status DoT damage, and per-card play counts for a single battle.
/// </summary>
internal sealed class BattleTelemetryCollector
{
    private readonly Dictionary<UnitId, (UnitDefId DefId, Faction Faction)> _knownUnits = [];
    private readonly Dictionary<UnitDefId, UnitBattleTelemetry> _unitTelemetry = [];
    private readonly Dictionary<CardDefId, int> _cardPlays = [];

    /// <summary>Starts from the units on the opening board; every later unit arrives with its deploy event.</summary>
    public BattleTelemetryCollector(BattleSnapshot opening)
    {
        ArgumentNullException.ThrowIfNull(opening);
        foreach (UnitSnapshot unit in opening.Battlefield.Units)
        {
            RegisterUnit(unit.Id, unit.Profile.DefId, unit.Faction, countDeployment: true);
        }
    }

    public long UnattributedStatusDamage { get; private set; }
    public IReadOnlyDictionary<UnitDefId, UnitBattleTelemetry> UnitTelemetry => _unitTelemetry;
    public IReadOnlyDictionary<CardDefId, int> CardPlays => _cardPlays;

    public void RecordCardPlayed(CardDefId cardDefId)
    {
        _cardPlays.TryGetValue(cardDefId, out int count);
        _cardPlays[cardDefId] = count + 1;
    }

    public int GetCardPlays(CardDefId cardDefId) =>
        _cardPlays.GetValueOrDefault(cardDefId, 0);

    /// <summary>Reads events in the order the battle dispatched them.</summary>
    public void Observe(IReadOnlyList<IDomainEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        foreach (IDomainEvent domainEvent in events)
        {
            Observe(domainEvent);
        }
    }

    private void Observe(IDomainEvent domainEvent)
    {
        switch (domainEvent)
        {
            case UnitDeployedEvent deployed:
                RegisterUnit(deployed.UnitId, deployed.UnitDefId, deployed.Faction, countDeployment: true);
                break;

            case DamageDealtEvent dmg:
                HandleDamageDealt(dmg);
                break;

            case UnitDiedEvent died:
                HandleUnitDied(died);
                break;

            case AbilityCastEvent cast when TryGetPlayerTelemetry(cast.CasterId, out UnitBattleTelemetry? caster):
                caster.AddAbilityCasts(1);
                break;

            case ShieldGainedEvent shield when TryGetPlayerTelemetry(shield.SourceId, out UnitBattleTelemetry? shielder):
                shielder.AddShieldGranted(shield.Amount);
                break;

            case HealAppliedEvent heal when TryGetPlayerTelemetry(heal.SourceId, out UnitBattleTelemetry? healer):
                healer.AddHealApplied(heal.Amount);
                break;

            case StatusAppliedEvent status:
                HandleStatusApplied(status);
                break;
        }
    }

    private void RegisterUnit(UnitId unitId, UnitDefId unitDefId, Faction faction, bool countDeployment)
    {
        bool alreadyKnown = _knownUnits.ContainsKey(unitId);
        _knownUnits[unitId] = (unitDefId, faction);

        if (countDeployment && !alreadyKnown && faction == Faction.Player)
        {
            GetOrCreateUnitTelemetry(unitDefId).AddDeployments(1);
        }
    }

    private void HandleDamageDealt(DamageDealtEvent dmg)
    {
        int amount = dmg.Damage.FinalAmount;
        if (amount <= 0)
        {
            return;
        }

        // A status is valued once, by the stacks it was applied with, so what it deals credits no unit; neither does a hit with no unit behind it.
        if (IsStatusDamage(dmg.Damage.Origin) || dmg.SourceId is null)
        {
            if (KnownUnit(dmg.TargetId).Faction == Faction.Enemy)
            {
                UnattributedStatusDamage += amount;
            }
        }
        else if (TryGetPlayerUnitDef(dmg.SourceId.Value, out UnitDefId sourceDefId))
        {
            GetOrCreateUnitTelemetry(sourceDefId).AddDamageDealt(amount);
        }

        if (TryGetPlayerUnitDef(dmg.TargetId, out UnitDefId targetDefId))
        {
            GetOrCreateUnitTelemetry(targetDefId).AddDamageTaken(amount);
        }
    }

    // The hits a status deals by itself: its ticks and its arcs, rather than a unit's attack or ability or a burst that has a killer.
    private static bool IsStatusDamage(DamageOrigin origin) => origin switch
    {
        DamageOrigin.BlightBurn or DamageOrigin.PlasmaBurn or DamageOrigin.RiftBleed or DamageOrigin.OverloadArc => true,
        DamageOrigin.Attack or DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or
            DamageOrigin.Collision or DamageOrigin.BlightDetonation => false,
        _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "A damage origin the telemetry does not place."),
    };

    private void HandleUnitDied(UnitDiedEvent died)
    {
        if (died.Faction == Faction.Enemy &&
            died.KillerId is UnitId killerId &&
            TryGetPlayerUnitDef(killerId, out UnitDefId killerDefId))
        {
            GetOrCreateUnitTelemetry(killerDefId).AddKills(1);
        }

        if (died.Faction == Faction.Player &&
            TryGetPlayerUnitDef(died.UnitId, out UnitDefId deadPlayerDefId))
        {
            GetOrCreateUnitTelemetry(deadPlayerDefId).AddDeaths(1);
        }
    }

    private void HandleStatusApplied(StatusAppliedEvent status)
    {
        if (status.StacksAdded <= 0 ||
            status.SourceId is not UnitId sourceId ||
            !TryGetPlayerUnitDef(sourceId, out UnitDefId sourceDefId))
        {
            return;
        }

        GetOrCreateUnitTelemetry(sourceDefId).AddStatusStacks(status.Status, status.StacksAdded);
    }

    // The player unit behind an event, if any, with the telemetry it is credited to.
    private bool TryGetPlayerTelemetry(UnitId? sourceId, [NotNullWhen(true)] out UnitBattleTelemetry? telemetry)
    {
        if (sourceId is UnitId unitId && TryGetPlayerUnitDef(unitId, out UnitDefId unitDefId))
        {
            telemetry = GetOrCreateUnitTelemetry(unitDefId);
            return true;
        }

        telemetry = null;
        return false;
    }

    private bool TryGetPlayerUnitDef(UnitId unitId, out UnitDefId unitDefId)
    {
        (UnitDefId DefId, Faction Faction) info = KnownUnit(unitId);
        unitDefId = info.Faction == Faction.Player ? info.DefId : default;
        return info.Faction == Faction.Player;
    }

    // Every unit is on the opening board or arrives with a deploy event that precedes any event about it.
    private (UnitDefId DefId, Faction Faction) KnownUnit(UnitId unitId) =>
        _knownUnits.TryGetValue(unitId, out (UnitDefId DefId, Faction Faction) info)
            ? info
            : throw new InvalidOperationException($"A battle event refers to unit {unitId}, which was never deployed.");

    private UnitBattleTelemetry GetOrCreateUnitTelemetry(UnitDefId unitDefId)
    {
        if (!_unitTelemetry.TryGetValue(unitDefId, out UnitBattleTelemetry? telemetry))
        {
            telemetry = new UnitBattleTelemetry(unitDefId);
            _unitTelemetry[unitDefId] = telemetry;
        }

        return telemetry;
    }
}
