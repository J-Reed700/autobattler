using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// One side's trait synergies, and the bonuses they earn at their tiers from that side's own table: a player unit is
/// only ever given the player's bonuses, and an enemy unit the enemy's.
/// </summary>
public sealed class TraitSynergies
{
    private readonly TraitBonusTable _table;

    private TraitSynergies(Faction side, IReadOnlyList<ActiveTraitSynergy> active)
    {
        _table = TraitBonusTable.For(side);
        Side = side;
        Active = active;
    }

    public Faction Side { get; }

    /// <summary>The side's traits, strongest first, as <see cref="TraitSynergyService.ComputeActiveTraits"/> ranks them.</summary>
    public IReadOnlyList<ActiveTraitSynergy> Active { get; }

    public double ShieldMultiplier => _table.Aegis.Shielding.At(TierOf(UnitTrait.Aegis));

    public int PulseTeamShield => _table.Aegis.PulseTeamShield.At(TierOf(UnitTrait.Aegis));

    public double ManaRegenMultiplier => _table.Flux.ManaRegen.At(TierOf(UnitTrait.Flux));

    public double FluxMultiplier => _table.Flux.FluxPower.At(TierOf(UnitTrait.Flux));

    /// <summary>The attack the side's Swarm units gain.</summary>
    public int SwarmAttackBonus => _table.Swarm.Attack.At(TierOf(UnitTrait.Swarm));

    /// <summary>How many of the side's fallen units leave a <see cref="SwarmDeathSummon"/> each pulse.</summary>
    public int SwarmDeathSummonsPerPulse => _table.Swarm.DeathSummonsPerPulse.At(TierOf(UnitTrait.Swarm));

    public UnitDefId SwarmDeathSummon => _table.Swarm.DeathSummon;

    /// <summary>The Flux damage each Blight stack on a foe burns each second.</summary>
    public int BlightDotPerStack => _table.Blight.DamagePerStack.At(TierOf(UnitTrait.Blight));

    public double HasteMultiplier => _table.Chrono.Haste.At(TierOf(UnitTrait.Chrono));

    /// <summary>The stasis the side puts on the foes of <see cref="PulseStasisReach"/> as each pulse starts.</summary>
    public int PulseFoeStasis => _table.Chrono.PulseFoeStasis.At(TierOf(UnitTrait.Chrono));

    public FoeReach PulseStasisReach => _table.Chrono.StasisReach;

    public double BonusCritChance => _table.Reaper.CritChance.At(TierOf(UnitTrait.Reaper));

    public double BonusCritMultiplier => _table.Reaper.CritMultiplier.At(TierOf(UnitTrait.Reaper));

    /// <summary>The shield an armament gives the unit it attaches to, and a forged construct.</summary>
    public int ForgeArmamentShield => _table.Forge.ArmamentShield.At(TierOf(UnitTrait.Forge));

    /// <summary>The Stars the side gains as each pulse starts; only the player's Forge grants them.</summary>
    public int ForgePulseStars => ForgePulseGiftOf(ForgePulseGift.Stars);

    /// <summary>The shield each of the side's Forge units gains as each pulse starts.</summary>
    public int ForgePulseShield => ForgePulseGiftOf(ForgePulseGift.ForgeUnitShield);

    /// <summary>The Forge offense at the synergy's tier, for a unit of at least <see cref="ForgeOffenseFromUnitTier"/>.</summary>
    public double ForgeOffenseMultiplier => _table.Forge.Offense.At(TierOf(UnitTrait.Forge));

    public int ForgeOffenseFromUnitTier => _table.Forge.OffenseFromUnitTier;

    /// <summary>The Conduit a polarity shift gathers; only the player's Eclipse gathers any.</summary>
    public int EclipseShiftConduit => _table.Eclipse.ShiftConduit.At(TierOf(UnitTrait.Eclipse));

    /// <summary>The Plasma Burn the side puts on the foes of <see cref="SolarBurnReach"/> as the polarity turns Solar.</summary>
    public int EclipseSolarBurn => _table.Eclipse.SolarBurn.At(TierOf(UnitTrait.Eclipse));

    public FoeReach SolarBurnReach => _table.Eclipse.BurnReach;

    /// <summary>The shield each of the side's units gains as the polarity turns Umbral.</summary>
    public int EclipseUmbralShield => _table.Eclipse.UmbralShield.At(TierOf(UnitTrait.Eclipse));

    public int KineticShiftShield => _table.Kinetic.ShiftShield.At(TierOf(UnitTrait.Kinetic));

    public int KineticShiftAttack => _table.Kinetic.ShiftAttack.At(TierOf(UnitTrait.Kinetic));

    public double KineticCollisionMultiplier => _table.Kinetic.CollisionDamage.At(TierOf(UnitTrait.Kinetic));

    /// <summary><paramref name="side"/>'s bonuses at the tiers of <paramref name="active"/>.</summary>
    public static TraitSynergies Of(Faction side, IReadOnlyList<ActiveTraitSynergy> active)
    {
        ArgumentNullException.ThrowIfNull(active);
        return new TraitSynergies(side, active);
    }

    /// <summary>The synergies <paramref name="aliveAllies"/> form for <paramref name="side"/>.</summary>
    public static TraitSynergies Count(Faction side, IReadOnlyList<Unit> aliveAllies) =>
        new(side, TraitSynergyService.ComputeActiveTraits(side, aliveAllies));

    public int TierOf(UnitTrait trait) => TraitSynergyService.GetTier(Active, trait);

    /// <summary>The Forge offense <paramref name="unit"/> deals its attack and Flux damage with; 1 below the offense's unit tier.</summary>
    public double ForgeOffenseFor(Unit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.Tier >= ForgeOffenseFromUnitTier ? ForgeOffenseMultiplier : 1.0;
    }

    private int ForgePulseGiftOf(ForgePulseGift gift) =>
        _table.Forge.PulseGift == gift ? _table.Forge.PulseGiftAmount.At(TierOf(UnitTrait.Forge)) : 0;
}
