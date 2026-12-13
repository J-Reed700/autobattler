using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>Mutable per-unit counters inside <see cref="BattleTelemetryLedger"/>; projected to immutable summaries on query.</summary>
internal sealed class UnitTelemetryAccumulator
{
    public UnitTelemetryAccumulator(Unit unit)
    {
        Id = unit.Id;
        Name = unit.Definition.Name;
        Faction = unit.Faction;
    }

    public UnitId Id { get; }
    public string Name { get; }
    public Faction Faction { get; }

    public int EffectiveDamage { get; private set; }
    public int OverkillDamage { get; private set; }
    public int AttackDamage { get; private set; }
    public int AbilityDamage { get; private set; }
    public int StatusDamage { get; private set; }
    public int CritBonusDamage { get; private set; }
    public int Kills { get; private set; }

    public int OverloadDamageEnabled { get; private set; }
    public int ShieldMitigationEnabled { get; private set; }
    public int BlightHealingDenied { get; private set; }
    public int PeelDamageAbsorbed { get; private set; }
    public int FreezesTriggered { get; private set; }

    public int ArmorMitigated { get; private set; }
    public int ShieldAbsorbed { get; private set; }
    public int EffectiveHealingDone { get; private set; }
    public int OverhealDone { get; private set; }
    public int ShieldGranted { get; private set; }

    public void RecordDamageDealt(int effective, int overkill, DamageOrigin origin, int critBonus)
    {
        EffectiveDamage += effective;
        OverkillDamage += overkill;
        CritBonusDamage += critBonus;

        switch (origin)
        {
            case DamageOrigin.Attack:
                AttackDamage += effective;
                break;
            case DamageOrigin.PlasmaBurn or DamageOrigin.RiftBleed or DamageOrigin.BlightBurn or
                DamageOrigin.BlightDetonation or DamageOrigin.OverloadArc:
                StatusDamage += effective;
                break;
            case DamageOrigin.Ability or DamageOrigin.Reflected or DamageOrigin.Lethal or
                DamageOrigin.Collision or DamageOrigin.HealthCost:
                AbilityDamage += effective;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(origin), origin, "Unhandled damage origin.");
        }
    }

    public void RecordMitigation(int armorMitigated, int shieldAbsorbed)
    {
        ArmorMitigated += armorMitigated;
        ShieldAbsorbed += shieldAbsorbed;
    }

    public void RecordKill() => Kills++;

    public void RecordOverloadEnabled(int bonus) => OverloadDamageEnabled += bonus;

    public void RecordShieldMitigationEnabled(int blocked) => ShieldMitigationEnabled += blocked;

    public void RecordBlightDenied(int denied) => BlightHealingDenied += denied;

    public void RecordPeelAbsorbed(int absorbed) => PeelDamageAbsorbed += absorbed;

    public void RecordFreeze() => FreezesTriggered++;

    public void RecordHeal(int applied, int overheal)
    {
        EffectiveHealingDone += applied;
        OverhealDone += overheal;
    }

    public void RecordShieldGrant(int applied) => ShieldGranted += applied;

    public UnitTelemetrySummary ToSummary(UnitAwardKind? award)
    {
        var identity = new UnitTelemetryIdentity(Id, Name, Faction);
        var damage = new UnitDamageTotals(EffectiveDamage, OverkillDamage, AttackDamage, AbilityDamage, StatusDamage, CritBonusDamage, Kills);
        var causal = new UnitCausalTotals(OverloadDamageEnabled, ShieldMitigationEnabled, BlightHealingDenied, PeelDamageAbsorbed, FreezesTriggered);
        var defense = new UnitDefenseTotals(ArmorMitigated, ShieldAbsorbed, EffectiveHealingDone, OverhealDone, ShieldGranted);
        int impact = BattleAwards.ImpactScoreOf(damage, causal, defense);
        return new UnitTelemetrySummary(identity, damage, causal, defense, impact, award);
    }
}
