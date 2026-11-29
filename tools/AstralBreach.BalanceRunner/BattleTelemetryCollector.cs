using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Mutable per-battle telemetry accumulator for a single player <see cref="UnitDefId"/>.
/// </summary>
internal sealed class UnitBattleTelemetry
{
    public UnitBattleTelemetry(UnitDefId unitDefId)
    {
        UnitDefId = unitDefId;
    }

    public UnitDefId UnitDefId { get; }
    public int Deployments { get; set; }
    public long TotalDamageDealt { get; set; }
    public int TotalKills { get; set; }
    public int TotalAbilityCasts { get; set; }
    public long TotalShieldGranted { get; set; }
    public long TotalHealApplied { get; set; }
    public int TotalBlightApplied { get; set; }
    public int TotalStasisApplied { get; set; }
    public int TotalRiftBleedApplied { get; set; }
    public int TotalBurnApplied { get; set; }
    public long TotalDamageTaken { get; set; }
    public int Deaths { get; set; }

    public void AddFrom(UnitBattleTelemetry other)
    {
        Deployments += other.Deployments;
        TotalDamageDealt += other.TotalDamageDealt;
        TotalKills += other.TotalKills;
        TotalAbilityCasts += other.TotalAbilityCasts;
        TotalShieldGranted += other.TotalShieldGranted;
        TotalHealApplied += other.TotalHealApplied;
        TotalBlightApplied += other.TotalBlightApplied;
        TotalStasisApplied += other.TotalStasisApplied;
        TotalRiftBleedApplied += other.TotalRiftBleedApplied;
        TotalBurnApplied += other.TotalBurnApplied;
        TotalDamageTaken += other.TotalDamageTaken;
        Deaths += other.Deaths;
    }
}

/// <summary>
/// Deterministic passive domain-event listener capturing per-unit combat telemetry,
/// unattributed enemy status DoT damage, and per-card play counts for a single battle.
/// </summary>
internal sealed class BattleTelemetryCollector : IDomainEventListener
{
    private readonly BattleAggregate _battle;
    private readonly Dictionary<UnitId, (UnitDefId DefId, Faction Faction)> _knownUnits = [];
    private readonly Dictionary<UnitDefId, UnitBattleTelemetry> _unitTelemetry = [];
    private readonly Dictionary<CardDefId, int> _cardPlays = [];

    public BattleTelemetryCollector(BattleAggregate battle)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        SeedInitialUnits();
        _battle.EventBus.RegisterListener(this);
    }

    public TriggerPriority Priority => TriggerPriority.Global;
    public bool IsActive => true;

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

    public void OnEvent(IDomainEvent domainEvent)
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

            case AbilityCastEvent cast:
                if (TryGetPlayerUnitDef(cast.CasterId, out UnitDefId casterDefId))
                {
                    GetOrCreateUnitTelemetry(casterDefId).TotalAbilityCasts++;
                }

                break;

            case ShieldGainedEvent shield:
                if (shield.SourceId is UnitId shieldSrcId &&
                    TryGetPlayerUnitDef(shieldSrcId, out UnitDefId shieldDefId))
                {
                    GetOrCreateUnitTelemetry(shieldDefId).TotalShieldGranted += shield.Amount;
                }

                break;

            case HealAppliedEvent heal:
                if (heal.SourceId is UnitId healSrcId &&
                    TryGetPlayerUnitDef(healSrcId, out UnitDefId healDefId))
                {
                    GetOrCreateUnitTelemetry(healDefId).TotalHealApplied += heal.Amount;
                }

                break;

            case StatusAppliedEvent status:
                HandleStatusApplied(status);
                break;
        }
    }

    private void SeedInitialUnits()
    {
        IReadOnlyList<Unit> alive = _battle.GetAliveUnits();
        for (int i = 0; i < alive.Count; i++)
        {
            Unit unit = alive[i];
            RegisterUnit(unit.Id, unit.Definition.Id, unit.Faction, countDeployment: true);
        }
    }

    private void RegisterUnit(UnitId unitId, UnitDefId unitDefId, Faction faction, bool countDeployment)
    {
        bool alreadyKnown = _knownUnits.ContainsKey(unitId);
        _knownUnits[unitId] = (unitDefId, faction);

        if (countDeployment && !alreadyKnown && faction == Faction.Player)
        {
            GetOrCreateUnitTelemetry(unitDefId).Deployments++;
        }
    }

    private void HandleDamageDealt(DamageDealtEvent dmg)
    {
        if (dmg.FinalAmount <= 0)
        {
            return;
        }

        if (dmg.SourceId is UnitId sourceId)
        {
            if (TryGetPlayerUnitDef(sourceId, out UnitDefId sourceDefId))
            {
                GetOrCreateUnitTelemetry(sourceDefId).TotalDamageDealt += dmg.FinalAmount;
            }
        }
        else if (TryGetUnitInfo(dmg.TargetId, out (UnitDefId DefId, Faction Faction) targetInfo) &&
                 targetInfo.Faction == Faction.Enemy)
        {
            UnattributedStatusDamage += dmg.FinalAmount;
        }

        if (TryGetPlayerUnitDef(dmg.TargetId, out UnitDefId targetDefId))
        {
            GetOrCreateUnitTelemetry(targetDefId).TotalDamageTaken += dmg.FinalAmount;
        }
    }

    private void HandleUnitDied(UnitDiedEvent died)
    {
        if (died.Faction == Faction.Enemy &&
            died.KillerId is UnitId killerId &&
            TryGetPlayerUnitDef(killerId, out UnitDefId killerDefId))
        {
            GetOrCreateUnitTelemetry(killerDefId).TotalKills++;
        }

        if (died.Faction == Faction.Player &&
            TryGetPlayerUnitDef(died.UnitId, out UnitDefId deadPlayerDefId))
        {
            GetOrCreateUnitTelemetry(deadPlayerDefId).Deaths++;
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

        UnitBattleTelemetry telemetry = GetOrCreateUnitTelemetry(sourceDefId);
        switch (status.Status)
        {
            case StatusType.Blight:
                telemetry.TotalBlightApplied += status.StacksAdded;
                break;

            case StatusType.Stasis:
                telemetry.TotalStasisApplied += status.StacksAdded;
                break;

            case StatusType.RiftBleed:
                telemetry.TotalRiftBleedApplied += status.StacksAdded;
                break;

            case StatusType.PlasmaBurn:
                telemetry.TotalBurnApplied += status.StacksAdded;
                break;
        }
    }

    private bool TryGetPlayerUnitDef(UnitId unitId, out UnitDefId unitDefId)
    {
        if (TryGetUnitInfo(unitId, out (UnitDefId DefId, Faction Faction) info) &&
            info.Faction == Faction.Player)
        {
            unitDefId = info.DefId;
            return true;
        }

        unitDefId = default;
        return false;
    }

    private bool TryGetUnitInfo(UnitId unitId, out (UnitDefId DefId, Faction Faction) info)
    {
        if (_knownUnits.TryGetValue(unitId, out info))
        {
            return true;
        }

        Unit? unit = _battle.GetUnit(unitId);
        if (unit is not null)
        {
            info = (unit.Definition.Id, unit.Faction);
            _knownUnits[unitId] = info;
            return true;
        }

        return false;
    }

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
