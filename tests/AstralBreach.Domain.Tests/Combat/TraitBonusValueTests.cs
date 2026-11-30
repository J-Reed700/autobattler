using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Every trait synergy bonus at every tier, written out. Each trait is read with every other trait at its second
/// tier, so a bonus that read another trait's tier would show here.
/// </summary>
public sealed class TraitBonusValueTests
{
    private const int StrongestTier = 2;

    [Theory]
    [InlineData(-1, 1.0, 0)]
    [InlineData(0, 1.0, 0)]
    [InlineData(1, 1.25, 0)]
    [InlineData(2, 1.60, 12)]
    [InlineData(3, 1.60, 12)]
    public void AegisMultipliesShieldingAndAtTierTwoShieldsTheTeamEachPulse(int tier, double shielding, int teamShield)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Aegis, tier);
        Assert.Equal(shielding, TraitSynergyService.GetShieldMultiplier(traits));
        Assert.Equal(teamShield, TraitSynergyService.GetPulseStartTeamShield(traits));
    }

    [Theory]
    [InlineData(-1, 1.0, 1.0)]
    [InlineData(0, 1.0, 1.0)]
    [InlineData(1, 1.30, 1.15)]
    [InlineData(2, 1.65, 1.35)]
    [InlineData(3, 1.65, 1.35)]
    public void FluxMultipliesManaRegenAndFluxPower(int tier, double manaRegen, double fluxPower)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Flux, tier);
        Assert.Equal(manaRegen, TraitSynergyService.GetManaRegenMultiplier(traits));
        Assert.Equal(fluxPower, TraitSynergyService.GetFluxMultiplier(traits));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(1, 4, 2)]
    [InlineData(2, 10, 4)]
    [InlineData(3, 10, 4)]
    public void SwarmAddsAttackAndRespawnsDrones(int tier, int attack, int drones)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Swarm, tier);
        Assert.Equal(attack, TraitSynergyService.GetSwarmAttackBonus(traits));
        Assert.Equal(drones, TraitSynergyService.GetSwarmDeathDroneCapPerPulse(traits));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 3)]
    [InlineData(2, 5)]
    [InlineData(3, 5)]
    public void BlightBurnsPerStack(int tier, int damagePerStack) =>
        Assert.Equal(damagePerStack, TraitSynergyService.GetBlightDotPerStack(WithTier(UnitTrait.Blight, tier)));

    [Theory]
    [InlineData(-1, 1.0, 0)]
    [InlineData(0, 1.0, 0)]
    [InlineData(1, 1.15, 0)]
    [InlineData(2, 1.30, 2)]
    [InlineData(3, 1.30, 2)]
    public void ChronoMultipliesHasteAndAtTierTwoStasesEnemiesEachPulse(int tier, double haste, int stasis)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Chrono, tier);
        Assert.Equal(haste, TraitSynergyService.GetHasteMultiplier(traits));
        Assert.Equal(stasis, TraitSynergyService.GetChronoPulseStartEnemyStasis(traits));
    }

    [Theory]
    [InlineData(-1, 0.0, 0.0)]
    [InlineData(0, 0.0, 0.0)]
    [InlineData(1, 0.20, 0.25)]
    [InlineData(2, 0.40, 0.50)]
    [InlineData(3, 0.40, 0.50)]
    public void ReaperRaisesCritChanceAndCritMultiplier(int tier, double critChance, double critMultiplier)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Reaper, tier);
        Assert.Equal(critChance, TraitSynergyService.GetBonusCritChance(traits));
        Assert.Equal(critMultiplier, TraitSynergyService.GetBonusCritMultiplier(traits));
    }

    [Theory]
    [InlineData(-1, 0, 0, 1.0)]
    [InlineData(0, 0, 0, 1.0)]
    [InlineData(1, 8, 1, 1.0)]
    [InlineData(2, 8, 2, 1.15)]
    [InlineData(3, 8, 2, 1.15)]
    public void ForgeShieldsArmamentsGrantsStarsAndAtTierTwoMultipliesHighTierOffense(
        int tier, int armamentShield, int stars, double offense)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Forge, tier);
        Assert.Equal(armamentShield, TraitSynergyService.GetForgeArmamentShield(traits));
        Assert.Equal(stars, TraitSynergyService.GetForgePulseStars(traits));
        Assert.Equal(offense, TraitSynergyService.GetForgeTier2OffenseMultiplier(traits));
    }

    [Theory]
    [InlineData(-1, 0, 0, 0)]
    [InlineData(0, 0, 0, 0)]
    [InlineData(1, 4, 0, 0)]
    [InlineData(2, 8, 2, 12)]
    [InlineData(3, 8, 2, 12)]
    public void EclipseGrantsConduitOnShiftAndAtTierTwoBurnsOrShields(int tier, int conduit, int solarBurn, int umbralShield)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Eclipse, tier);
        Assert.Equal(conduit, TraitSynergyService.GetEclipseShiftConduit(traits));
        Assert.Equal(solarBurn, TraitSynergyService.GetEclipseTier2SolarBurn(traits));
        Assert.Equal(umbralShield, TraitSynergyService.GetEclipseTier2UmbralShield(traits));
    }

    [Theory]
    [InlineData(-1, 0, 0, 1.0)]
    [InlineData(0, 0, 0, 1.0)]
    [InlineData(1, 6, 1, 1.0)]
    [InlineData(2, 12, 2, 1.50)]
    [InlineData(3, 12, 2, 1.50)]
    public void KineticBuffsShiftingUnitsAndAtTierTwoMultipliesCollisions(int tier, int shield, int attack, double collision)
    {
        IReadOnlyList<ActiveTraitSynergy> traits = WithTier(UnitTrait.Kinetic, tier);
        Assert.Equal(shield, TraitSynergyService.GetKineticShiftShield(traits));
        Assert.Equal(attack, TraitSynergyService.GetKineticShiftAttack(traits));
        Assert.Equal(collision, TraitSynergyService.GetKineticCollisionDamageMultiplier(traits));
    }

    [Fact]
    public void ATraitNoAllyCarriesIsAtTierZero() =>
        Assert.Equal(0, TraitSynergyService.GetTier([], UnitTrait.Aegis));

    /// <summary><paramref name="trait"/> at <paramref name="tier"/>, and every other trait at the strongest tier.</summary>
    private static ActiveTraitSynergy[] WithTier(UnitTrait trait, int tier) =>
        [.. Enum.GetValues<UnitTrait>().Select(t => new ActiveTraitSynergy(
            Trait: t,
            UniqueUnitCount: 0,
            ActiveTier: t == trait ? tier : StrongestTier,
            NextThreshold: 0,
            ActiveBonusSummary: string.Empty))];
}
