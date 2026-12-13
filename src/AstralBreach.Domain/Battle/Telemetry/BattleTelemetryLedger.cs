using System.Collections.Immutable;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>
/// Read-only combat observer wired inside <see cref="BattleAssembly"/> that records exact per-unit damage, overkill,
/// causal amplification/denial/peel impact, pulse timelines, and pivotal turning points without mutating combat state.
/// </summary>
internal sealed class BattleTelemetryLedger
{
    private readonly Dictionary<UnitId, UnitTelemetryAccumulator> _units = [];
    private readonly Dictionary<int, PulseAccumulator> _pulses = [];
    private readonly Dictionary<(UnitId Target, StatusType Status), UnitId?> _statusAppliers = [];
    private readonly ShieldGrantLedger _shields = new();
    private readonly BattleTimeline _timeline;
    private readonly IReadOnlyThreatTable _threat;
    private readonly Func<UnitId, HexCoord?> _positionOf;
    private readonly Func<Faction, IReadOnlyList<PositionedUnit>> _alliesOf;

    private TurningPointCandidate? _turningPoint;
    private UnitId? _lastEnemyKillerId;

    public BattleTelemetryLedger(
        BattleTimeline timeline,
        IReadOnlyThreatTable threat,
        Func<UnitId, HexCoord?> positionOf,
        Func<Faction, IReadOnlyList<PositionedUnit>> alliesOf)
    {
        _timeline = timeline ?? throw new ArgumentNullException(nameof(timeline));
        _threat = threat ?? throw new ArgumentNullException(nameof(threat));
        _positionOf = positionOf ?? throw new ArgumentNullException(nameof(positionOf));
        _alliesOf = alliesOf ?? throw new ArgumentNullException(nameof(alliesOf));
    }

    public void RegisterUnit(Unit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        if (!_units.TryAdd(unit.Id, new UnitTelemetryAccumulator(unit)))
        {
            throw new InvalidOperationException($"Unit {unit.Id.Value} ({unit.Definition.Id}) is already registered in battle telemetry.");
        }
    }

    public void RecordDamage(
        Unit? source,
        Unit target,
        DamageResult result,
        DamageBreakdown breakdown,
        DamageOrigin origin,
        int critBonus)
    {
        UnitTelemetryAccumulator targetAcc = RequireUnit(target.Id);
        UnitTelemetryAccumulator? sourceAcc = ResolveDamageSource(source, target, origin);
        if (sourceAcc is not null && sourceAcc.Faction == target.Faction)
        {
            // Keep tracked shield layers synchronized with target.Shield without awarding mitigation or causal credit.
            _shields.ConsumeAbsorbed(target.Id, result.ShieldAbsorbed, static (_, _) => { });
            if (result.KilledTarget)
            {
                _shields.Clear(target.Id);
            }

            return;
        }

        int effective = result.ShieldAbsorbed + result.HpDamage;
        targetAcc.RecordMitigation(breakdown.ArmorMitigated, result.ShieldAbsorbed);

        int shieldCredited = RecordShieldMitigation(target, result.ShieldAbsorbed);
        RecordOverloadAttribution(target, breakdown.OverloadBonus);
        RecordBulwarkPeel(source, target, effective - shieldCredited);

        if (sourceAcc is not null)
        {
            sourceAcc.RecordDamageDealt(effective, breakdown.Overkill, origin, critBonus);
            RecordPulseDamage(sourceAcc.Faction, effective);
        }

        if (result.KilledTarget)
        {
            RecordKill(sourceAcc, target, result.FinalAmount);
        }
    }

    public void RecordHeal(Unit? source, Unit target, SupportResolution resolution)
    {
        RequireUnit(target.Id);
        if (source is not null && (resolution.Applied > 0 || resolution.Overheal > 0))
        {
            RequireUnit(source.Id).RecordHeal(resolution.Applied, resolution.Overheal);
        }

        RecordBlightDenial(target, resolution.BlightDenied);
    }

    public void RecordShieldGrant(Unit? source, Unit target, SupportResolution resolution)
    {
        RequireUnit(target.Id);
        if (resolution.Applied > 0)
        {
            // Self-shields (items, augments, self-casts) are absorbed by the unit itself and earn no separate causal credit.
            UnitId? grantorId = null;
            if (source is not null && source.Id != target.Id)
            {
                RequireUnit(source.Id).RecordShieldGrant(resolution.Applied);
                grantorId = source.Id;
            }

            _shields.RecordGrant(target.Id, grantorId, resolution.Applied);
        }

        RecordBlightDenial(target, resolution.BlightDenied);
    }

    public void RecordAmbientShieldGrant(Unit target, SupportResolution resolution)
    {
        RequireUnit(target.Id);
        if (resolution.Applied > 0)
        {
            _shields.RecordGrant(target.Id, grantor: null, resolution.Applied);
        }

        RecordBlightDenial(target, resolution.BlightDenied);
    }

    public void RecordStartingShield(Unit target, int applied)
    {
        RequireUnit(target.Id);
        if (applied > 0)
        {
            _shields.RecordGrant(target.Id, grantor: null, applied);
        }
    }

    public void RecordShieldStripped(Unit target)
    {
        RequireUnit(target.Id);
        _shields.Clear(target.Id);
    }

    public void RecordStatusApplied(Unit? source, Unit target, StatusType status, bool triggeredFreeze)
    {
        RequireUnit(target.Id);
        if (status != StatusType.Stasis)
        {
            _statusAppliers[(target.Id, status)] = source?.Id;
        }

        if (triggeredFreeze && source is not null)
        {
            UnitTelemetryAccumulator sourceAcc = RequireUnit(source.Id);
            sourceAcc.RecordFreeze();
            if (source.Faction == Faction.Player)
            {
                AddPulseCausalImpact(TelemetryTuning.FreezeSwingValue);
                ConsiderTurningPoint(
                    score: TelemetryTuning.FreezeSwingValue,
                    new TurningPointRecord(TurningPointKind.FreezeSwing, _timeline.PulseNumber, _timeline.CurrentTick, source.Definition.Name, target.Definition.Name, 1));
            }
        }
    }

    public void RecordBossPhaseBreak(Unit boss, int phaseNumber)
    {
        RequireUnit(boss.Id);
        ConsiderTurningPoint(
            score: TelemetryTuning.BossPhaseBreakBaseScore + (phaseNumber * TelemetryTuning.BossPhaseBreakPerPhaseScore),
            new TurningPointRecord(TurningPointKind.BossPhaseBreak, _timeline.PulseNumber, _timeline.CurrentTick, null, boss.Definition.Name, phaseNumber));
    }

    public BattleTelemetrySummary BuildSummary()
    {
        ImmutableArray<UnitTelemetrySummary> units = BattleAwards.RankAndAward(_units.Values, _lastEnemyKillerId);
        ImmutableArray<PulseTelemetryBucket> pulses =
        [
            .. _pulses.Values.OrderBy(static p => p.PulseNumber).Select(static p => p.ToBucket())
        ];
        return new BattleTelemetrySummary(
            Units: units,
            Pulses: pulses,
            TurningPoint: _turningPoint?.Record,
            PlayerTotals: BattleAwards.PlayerTotalsOf(units));
    }

    private UnitTelemetryAccumulator? ResolveDamageSource(Unit? source, Unit target, DamageOrigin origin)
    {
        if (source is not null)
        {
            return RequireUnit(source.Id);
        }

        return origin switch
        {
            DamageOrigin.PlasmaBurn => FindActiveStatusApplier(target, StatusType.PlasmaBurn),
            DamageOrigin.RiftBleed => FindActiveStatusApplier(target, StatusType.RiftBleed),
            DamageOrigin.BlightBurn => FindActiveStatusApplier(target, StatusType.Blight),
            DamageOrigin.Attack or DamageOrigin.Ability or DamageOrigin.Reflected or
                DamageOrigin.BlightDetonation or DamageOrigin.OverloadArc or
                DamageOrigin.Lethal or DamageOrigin.Collision or DamageOrigin.HealthCost => null,
            _ => throw new ArgumentOutOfRangeException(nameof(origin), origin, "Unhandled damage origin.")
        };
    }

    private int RecordShieldMitigation(Unit target, int shieldAbsorbed)
    {
        if (shieldAbsorbed <= 0)
        {
            return 0;
        }

        return _shields.ConsumeAbsorbed(target.Id, shieldAbsorbed, (grantorId, used) =>
        {
            UnitTelemetryAccumulator grantor = RequireUnit(grantorId);
            grantor.RecordShieldMitigationEnabled(used);
            if (grantor.Faction == Faction.Player)
            {
                AddPulseCausalImpact(used);
            }
        });
    }

    private void RecordOverloadAttribution(Unit target, int overloadBonus)
    {
        if (overloadBonus <= 0 || FindActiveStatusApplier(target, StatusType.Overload) is not { } applier)
        {
            return;
        }

        applier.RecordOverloadEnabled(overloadBonus);
        if (applier.Faction == Faction.Player)
        {
            AddPulseCausalImpact(overloadBonus);
            if (overloadBonus >= TelemetryTuning.OverloadBurstSignificanceFloor)
            {
                ConsiderTurningPoint(
                    score: TelemetryTuning.OverloadBurstBaseScore + overloadBonus,
                    new TurningPointRecord(TurningPointKind.OverloadBurst, _timeline.PulseNumber, _timeline.CurrentTick, applier.Name, target.Definition.Name, overloadBonus));
            }
        }
    }

    private void RecordBulwarkPeel(Unit? source, Unit target, int peelDamage)
    {
        if (peelDamage <= 0 || source is null || target.MovementArchetype != MovementArchetype.Bulwark ||
            _positionOf(source.Id) is not { } sourcePos)
        {
            return;
        }

        if (BulwarkCommanderDefense.FindCloseDefendedCommander(new PositionedUnit(source, sourcePos), _alliesOf(target.Faction), _threat) is null)
        {
            return;
        }

        UnitTelemetryAccumulator targetAcc = RequireUnit(target.Id);
        targetAcc.RecordPeelAbsorbed(peelDamage);
        if (target.Faction == Faction.Player)
        {
            AddPulseCausalImpact(peelDamage);
            if (targetAcc.PeelDamageAbsorbed >= TelemetryTuning.BulwarkPeelSignificanceFloor)
            {
                ConsiderTurningPoint(
                    score: TelemetryTuning.BulwarkPeelBaseScore + targetAcc.PeelDamageAbsorbed,
                    new TurningPointRecord(TurningPointKind.BulwarkPeel, _timeline.PulseNumber, _timeline.CurrentTick, target.Definition.Name, source.Definition.Name, targetAcc.PeelDamageAbsorbed));
            }
        }
    }

    private void RecordBlightDenial(Unit target, int denied)
    {
        if (denied <= 0 || FindActiveStatusApplier(target, StatusType.Blight) is not { } applier)
        {
            return;
        }

        applier.RecordBlightDenied(denied);
        if (applier.Faction == Faction.Player)
        {
            AddPulseCausalImpact(denied);
        }
    }

    private void RecordKill(UnitTelemetryAccumulator? sourceAcc, Unit target, int lethalAmount)
    {
        _shields.Clear(target.Id);
        if (sourceAcc is null)
        {
            return;
        }

        sourceAcc.RecordKill();
        if (sourceAcc.Faction == Faction.Player)
        {
            _lastEnemyKillerId = sourceAcc.Id;
            int baseScore = target.IsBoss ? TelemetryTuning.BossKillingBlowBaseScore : TelemetryTuning.KillingBlowBaseScore;
            ConsiderTurningPoint(
                score: baseScore + lethalAmount,
                new TurningPointRecord(TurningPointKind.KillingBlow, _timeline.PulseNumber, _timeline.CurrentTick, sourceAcc.Name, target.Definition.Name, lethalAmount));
        }
    }

    private UnitTelemetryAccumulator? FindActiveStatusApplier(Unit target, StatusType status)
    {
        if (target.Statuses.GetStacks(status) <= 0)
        {
            return null;
        }

        if (!_statusAppliers.TryGetValue((target.Id, status), out UnitId? applierId))
        {
            throw new InvalidOperationException($"Status {status} on unit {target.Id.Value} has no recorded applier in battle telemetry.");
        }

        return applierId.HasValue ? RequireUnit(applierId.Value) : null;
    }

    private void RecordPulseDamage(Faction sourceFaction, int effective)
    {
        if (CurrentPulseBucket() is not { } pulse)
        {
            return;
        }

        if (sourceFaction == Faction.Player)
        {
            pulse.PlayerEffectiveDamage += effective;
        }
        else
        {
            pulse.EnemyEffectiveDamage += effective;
        }
    }

    private void AddPulseCausalImpact(int amount)
    {
        if (CurrentPulseBucket() is { } pulse)
        {
            pulse.PlayerCausalImpact += amount;
        }
    }

    private void ConsiderTurningPoint(int score, TurningPointRecord record)
    {
        if (_turningPoint is null || score > _turningPoint.Score)
        {
            _turningPoint = new TurningPointCandidate(score, record);
        }
    }

    private UnitTelemetryAccumulator RequireUnit(UnitId id) =>
        _units.TryGetValue(id, out UnitTelemetryAccumulator? acc)
            ? acc
            : throw new InvalidOperationException($"Unit {id.Value} was not registered in battle telemetry.");

    private PulseAccumulator? CurrentPulseBucket()
    {
        int pulseNumber = _timeline.PulseNumber;
        if (pulseNumber <= 0)
        {
            return null;
        }

        if (!_pulses.TryGetValue(pulseNumber, out PulseAccumulator? pulse))
        {
            pulse = new PulseAccumulator(pulseNumber);
            _pulses[pulseNumber] = pulse;
        }

        return pulse;
    }

    private sealed record TurningPointCandidate(int Score, TurningPointRecord Record);

    private sealed class PulseAccumulator(int pulseNumber)
    {
        public int PulseNumber { get; } = pulseNumber;
        public int PlayerEffectiveDamage { get; set; }
        public int EnemyEffectiveDamage { get; set; }
        public int PlayerCausalImpact { get; set; }

        public PulseTelemetryBucket ToBucket() =>
            new(PulseNumber, PlayerEffectiveDamage, EnemyEffectiveDamage, PlayerCausalImpact);
    }
}
