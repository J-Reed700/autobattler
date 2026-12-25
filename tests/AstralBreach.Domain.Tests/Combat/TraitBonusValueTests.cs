using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Every trait synergy bonus at every tier, for each side, written out. Each trait is read with every other trait at
/// its second tier, so a bonus that read another trait's tier would show here; and each side reads its own table, so
/// a side that read the other's would show here too.
/// </summary>
public sealed class TraitBonusValueTests
{
    private const int StrongestTier = 2;

    [Theory]
    [InlineData(Faction.Player, 0, 1.0, 0)]
    [InlineData(Faction.Player, 1, 1.25, 0)]
    [InlineData(Faction.Player, 2, 1.60, 12)]
    [InlineData(Faction.Enemy, 0, 1.0, 0)]
    [InlineData(Faction.Enemy, 1, 1.20, 0)]
    [InlineData(Faction.Enemy, 2, 1.40, 8)]
    public void AegisMultipliesShieldingAndAtTierTwoShieldsTheTeamEachPulse(Faction side, int tier, double shielding, int teamShield)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Aegis, tier);
        Assert.Equal(shielding, synergies.ShieldMultiplier);
        Assert.Equal(teamShield, synergies.PulseTeamShield);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 1.0, 1.0)]
    [InlineData(Faction.Player, 1, 1.30, 1.15)]
    [InlineData(Faction.Player, 2, 1.65, 1.35)]
    [InlineData(Faction.Enemy, 0, 1.0, 1.0)]
    [InlineData(Faction.Enemy, 1, 1.25, 1.12)]
    [InlineData(Faction.Enemy, 2, 1.50, 1.25)]
    public void FluxMultipliesManaRegenAndFluxPower(Faction side, int tier, double manaRegen, double fluxPower)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Flux, tier);
        Assert.Equal(manaRegen, synergies.ManaRegenMultiplier);
        Assert.Equal(fluxPower, synergies.FluxMultiplier);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 0, 0)]
    [InlineData(Faction.Player, 1, 4, 2)]
    [InlineData(Faction.Player, 2, 10, 4)]
    [InlineData(Faction.Enemy, 0, 0, 0)]
    [InlineData(Faction.Enemy, 1, 3, 1)]
    [InlineData(Faction.Enemy, 2, 6, 2)]
    public void SwarmAddsAttackAndRespawnsSummons(Faction side, int tier, int attack, int summons)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Swarm, tier);
        Assert.Equal(attack, synergies.SwarmAttackBonus);
        Assert.Equal(summons, synergies.SwarmDeathSummonsPerPulse);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 0)]
    [InlineData(Faction.Player, 1, 3)]
    [InlineData(Faction.Player, 2, 5)]
    [InlineData(Faction.Enemy, 0, 0)]
    [InlineData(Faction.Enemy, 1, 3)]
    [InlineData(Faction.Enemy, 2, 5)]
    public void BlightBurnsPerStack(Faction side, int tier, int damagePerStack) =>
        Assert.Equal(damagePerStack, WithTier(side, UnitTrait.Blight, tier).BlightDotPerStack);

    [Theory]
    [InlineData(Faction.Player, 0, 1.0, 0)]
    [InlineData(Faction.Player, 1, 1.15, 0)]
    [InlineData(Faction.Player, 2, 1.30, 2)]
    [InlineData(Faction.Enemy, 0, 1.0, 0)]
    [InlineData(Faction.Enemy, 1, 1.12, 0)]
    [InlineData(Faction.Enemy, 2, 1.24, 1)]
    public void ChronoMultipliesHasteAndAtTierTwoStasesFoesEachPulse(Faction side, int tier, double haste, int stasis)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Chrono, tier);
        Assert.Equal(haste, synergies.HasteMultiplier);
        Assert.Equal(stasis, synergies.PulseFoeStasis);
    }

    [Theory]
    [InlineData(Faction.Player, FoeReach.EveryFoe, FoeReach.EveryFoe)]
    [InlineData(Faction.Enemy, FoeReach.FrontlineFoes, FoeReach.FirstFoe)]
    public void EachSideReachesItsOwnFoes(Faction side, FoeReach stasisReach, FoeReach burnReach)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Chrono, StrongestTier);
        Assert.Equal(stasisReach, synergies.PulseStasisReach);
        Assert.Equal(burnReach, synergies.SolarBurnReach);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 0.0, 0.0)]
    [InlineData(Faction.Player, 1, 0.20, 0.25)]
    [InlineData(Faction.Player, 2, 0.40, 0.50)]
    [InlineData(Faction.Enemy, 0, 0.0, 0.0)]
    [InlineData(Faction.Enemy, 1, 0.15, 0.20)]
    [InlineData(Faction.Enemy, 2, 0.30, 0.35)]
    public void ReaperRaisesCritChanceAndCritMultiplier(Faction side, int tier, double critChance, double critMultiplier)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Reaper, tier);
        Assert.Equal(critChance, synergies.BonusCritChance);
        Assert.Equal(critMultiplier, synergies.BonusCritMultiplier);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 0, 0, 0, 1.0)]
    [InlineData(Faction.Player, 1, 8, 1, 0, 1.0)]
    [InlineData(Faction.Player, 2, 14, 2, 0, 1.25)]
    [InlineData(Faction.Enemy, 0, 0, 0, 0, 1.0)]
    [InlineData(Faction.Enemy, 1, 0, 0, 5, 1.0)]
    [InlineData(Faction.Enemy, 2, 0, 0, 8, 1.12)]
    public void ForgeShieldsArmamentsGivesItsPulseGiftAndAtTierTwoMultipliesOffense(
        Faction side, int tier, int armamentShield, int stars, int forgeUnitShield, double offense)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Forge, tier);
        Assert.Equal(armamentShield, synergies.ForgeArmamentShield);
        Assert.Equal(stars, synergies.ForgePulseEmbers);
        Assert.Equal(forgeUnitShield, synergies.ForgePulseShield);
        Assert.Equal(offense, synergies.ForgeOffenseMultiplier);
    }

    [Theory]
    [InlineData(Faction.Player, 2)]
    [InlineData(Faction.Enemy, 1)]
    public void ForgeOffenseStartsAtTheSidesUnitTier(Faction side, int fromUnitTier) =>
        Assert.Equal(fromUnitTier, WithTier(side, UnitTrait.Forge, StrongestTier).ForgeOffenseFromUnitTier);

    [Theory]
    [InlineData(Faction.Player, 0, 0, 0, 0)]
    [InlineData(Faction.Player, 1, 4, 0, 0)]
    [InlineData(Faction.Player, 2, 8, 2, 12)]
    [InlineData(Faction.Enemy, 0, 0, 0, 0)]
    [InlineData(Faction.Enemy, 1, 0, 1, 6)]
    [InlineData(Faction.Enemy, 2, 0, 2, 12)]
    public void EclipseGrantsConduitOnShiftAndBurnsOrShields(Faction side, int tier, int conduit, int solarBurn, int umbralShield)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Eclipse, tier);
        Assert.Equal(conduit, synergies.EclipseShiftConduit);
        Assert.Equal(solarBurn, synergies.EclipseSolarBurn);
        Assert.Equal(umbralShield, synergies.EclipseUmbralShield);
    }

    [Theory]
    [InlineData(Faction.Player, 0, 0, 0, 1.0)]
    [InlineData(Faction.Player, 1, 6, 1, 1.0)]
    [InlineData(Faction.Player, 2, 12, 2, 1.50)]
    [InlineData(Faction.Enemy, 0, 0, 0, 1.0)]
    [InlineData(Faction.Enemy, 1, 5, 1, 1.0)]
    [InlineData(Faction.Enemy, 2, 10, 2, 1.30)]
    public void KineticBuffsShiftingUnitsAndAtTierTwoMultipliesCollisions(Faction side, int tier, int shield, int attack, double collision)
    {
        TraitSynergies synergies = WithTier(side, UnitTrait.Kinetic, tier);
        Assert.Equal(shield, synergies.KineticShiftShield);
        Assert.Equal(attack, synergies.KineticShiftAttack);
        Assert.Equal(collision, synergies.KineticCollisionMultiplier);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void OutOfRangeTraitTierThrowsArgumentOutOfRangeException(int tier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Aegis, tier).ShieldMultiplier);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Flux, tier).ManaRegenMultiplier);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Swarm, tier).SwarmAttackBonus);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Blight, tier).BlightDotPerStack);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Chrono, tier).HasteMultiplier);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Reaper, tier).BonusCritChance);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Forge, tier).ForgeArmamentShield);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Eclipse, tier).EclipseShiftConduit);
        Assert.Throws<ArgumentOutOfRangeException>(() => WithTier(Faction.Player, UnitTrait.Kinetic, tier).KineticShiftShield);
    }

    [Fact]
    public void ATraitNoAllyCarriesIsAtTierZero() =>
        Assert.Equal(0, TraitSynergyService.GetTier([], UnitTrait.Aegis));

    [Fact]
    public void ASideThatIsNeitherPlayerNorEnemyHasNoTable()
    {
        const Faction notASide = (Faction)99;

        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => TraitSynergies.Of(notASide, []));

        Assert.Equal(notASide, thrown.ActualValue);
    }

    /// <summary><paramref name="side"/>'s synergies with <paramref name="trait"/> at <paramref name="tier"/>, and every other trait at the strongest tier.</summary>
    private static TraitSynergies WithTier(Faction side, UnitTrait trait, int tier) =>
        TraitSynergies.Of(side, [.. Enum.GetValues<UnitTrait>().Select(t => new ActiveTraitSynergy(
            Trait: t,
            UniqueUnitCount: 0,
            ActiveTier: t == trait ? tier : StrongestTier,
            NextThreshold: 0,
            Bonuses: TraitBonusTable.For(side)))]);
}
