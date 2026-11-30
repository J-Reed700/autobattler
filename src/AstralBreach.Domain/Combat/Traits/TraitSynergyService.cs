using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Pure domain service evaluating auto-battler Trait Synergies: a trait reaches its first tier at
/// <see cref="Tier1Threshold"/> unique allied units and its second at <see cref="Tier2Threshold"/>. The bonuses
/// each tier grants, and the text that describes them, come from <see cref="TraitBonusTable"/>.
/// </summary>
public static class TraitSynergyService
{
    public const int Tier1Threshold = 2;
    public const int Tier2Threshold = 4;

    public static IReadOnlyList<ActiveTraitSynergy> ComputeActiveTraits(IReadOnlyList<Unit> aliveAllies)
    {
        ArgumentNullException.ThrowIfNull(aliveAllies);

        Dictionary<UnitTrait, HashSet<UnitDefId>> uniqueUnitsByTrait = UniqueUnitsByTrait(aliveAllies);
        var results = new List<ActiveTraitSynergy>(uniqueUnitsByTrait.Count);
        foreach ((UnitTrait trait, HashSet<UnitDefId> units) in uniqueUnitsByTrait)
        {
            results.Add(SynergyFor(trait, units.Count));
        }

        results.Sort(StrongestFirst);
        return results;
    }

    public static int GetTier(IReadOnlyList<ActiveTraitSynergy> traits, UnitTrait trait)
    {
        for (int i = 0; i < traits.Count; i++)
        {
            if (traits[i].Trait == trait)
            {
                return traits[i].ActiveTier;
            }
        }

        return 0;
    }

    public static double GetShieldMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Aegis.Shielding.At(GetTier(traits, UnitTrait.Aegis));

    public static int GetPulseStartTeamShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Aegis.PulseTeamShield.At(GetTier(traits, UnitTrait.Aegis));

    public static double GetManaRegenMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Flux.ManaRegen.At(GetTier(traits, UnitTrait.Flux));

    public static double GetFluxMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Flux.FluxPower.At(GetTier(traits, UnitTrait.Flux));

    public static int GetSwarmAttackBonus(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Swarm.Attack.At(GetTier(traits, UnitTrait.Swarm));

    public static int GetSwarmDeathDroneCapPerPulse(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Swarm.DeathDronesPerPulse.At(GetTier(traits, UnitTrait.Swarm));

    public static int GetBlightDotPerStack(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Blight.DamagePerStack.At(GetTier(traits, UnitTrait.Blight));

    public static double GetHasteMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Chrono.Haste.At(GetTier(traits, UnitTrait.Chrono));

    public static int GetChronoPulseStartEnemyStasis(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Chrono.PulseEnemyStasis.At(GetTier(traits, UnitTrait.Chrono));

    public static double GetBonusCritChance(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Reaper.CritChance.At(GetTier(traits, UnitTrait.Reaper));

    public static double GetBonusCritMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Reaper.CritMultiplier.At(GetTier(traits, UnitTrait.Reaper));

    public static int GetForgeArmamentShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Forge.ArmamentShield.At(GetTier(traits, UnitTrait.Forge));

    public static int GetForgePulseStars(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Forge.PulseStars.At(GetTier(traits, UnitTrait.Forge));

    public static double GetForgeTier2OffenseMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Forge.HighTierOffense.At(GetTier(traits, UnitTrait.Forge));

    public static int GetEclipseShiftConduit(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Eclipse.ShiftConduit.At(GetTier(traits, UnitTrait.Eclipse));

    public static int GetEclipseTier2SolarBurn(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Eclipse.SolarBurn.At(GetTier(traits, UnitTrait.Eclipse));

    public static int GetEclipseTier2UmbralShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Eclipse.UmbralShield.At(GetTier(traits, UnitTrait.Eclipse));

    public static int GetKineticShiftShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Kinetic.ShiftShield.At(GetTier(traits, UnitTrait.Kinetic));

    public static int GetKineticShiftAttack(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Kinetic.ShiftAttack.At(GetTier(traits, UnitTrait.Kinetic));

    public static double GetKineticCollisionDamageMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        TraitBonusTable.Kinetic.CollisionDamage.At(GetTier(traits, UnitTrait.Kinetic));

    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trait"/> is not a <see cref="UnitTrait"/> member.</exception>
    public static string DescribeTraitBonus(UnitTrait trait, int tier) => BonusTextOf(trait).At(tier);

    private static TieredBonus<string> BonusTextOf(UnitTrait trait) => trait switch
    {
        UnitTrait.Aegis => TraitBonusTable.Aegis.Text,
        UnitTrait.Flux => TraitBonusTable.Flux.Text,
        UnitTrait.Swarm => TraitBonusTable.Swarm.Text,
        UnitTrait.Blight => TraitBonusTable.Blight.Text,
        UnitTrait.Chrono => TraitBonusTable.Chrono.Text,
        UnitTrait.Reaper => TraitBonusTable.Reaper.Text,
        UnitTrait.Forge => TraitBonusTable.Forge.Text,
        UnitTrait.Eclipse => TraitBonusTable.Eclipse.Text,
        UnitTrait.Kinetic => TraitBonusTable.Kinetic.Text,
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, $"{trait} is not a unit trait.")
    };

    /// <summary>Each trait the living allies carry, with the distinct unit definitions that carry it.</summary>
    private static Dictionary<UnitTrait, HashSet<UnitDefId>> UniqueUnitsByTrait(IReadOnlyList<Unit> aliveAllies)
    {
        var uniqueUnitsByTrait = new Dictionary<UnitTrait, HashSet<UnitDefId>>();
        for (int i = 0; i < aliveAllies.Count; i++)
        {
            Unit unit = aliveAllies[i];
            if (!unit.IsAlive || unit.Definition.Traits is null || unit.Definition.Traits.Count == 0)
            {
                continue;
            }

            for (int t = 0; t < unit.Definition.Traits.Count; t++)
            {
                UnitTrait trait = unit.Definition.Traits[t];
                if (!uniqueUnitsByTrait.TryGetValue(trait, out HashSet<UnitDefId>? set))
                {
                    set = [];
                    uniqueUnitsByTrait[trait] = set;
                }

                set.Add(unit.Definition.Id);
            }
        }

        return uniqueUnitsByTrait;
    }

    private static ActiveTraitSynergy SynergyFor(UnitTrait trait, int uniqueUnitCount)
    {
        int tier = TierFor(uniqueUnitCount);
        return new ActiveTraitSynergy(
            Trait: trait,
            UniqueUnitCount: uniqueUnitCount,
            ActiveTier: tier,
            NextThreshold: tier == 0 ? Tier1Threshold : Tier2Threshold,
            ActiveBonusSummary: DescribeTraitBonus(trait, tier));
    }

    private static int TierFor(int uniqueUnitCount) =>
        uniqueUnitCount >= Tier2Threshold ? 2 : uniqueUnitCount >= Tier1Threshold ? 1 : 0;

    /// <summary>Highest tier first, then the most unique units, then trait order.</summary>
    private static int StrongestFirst(ActiveTraitSynergy a, ActiveTraitSynergy b)
    {
        int tierCmp = b.ActiveTier.CompareTo(a.ActiveTier);
        if (tierCmp != 0)
        {
            return tierCmp;
        }

        int countCmp = b.UniqueUnitCount.CompareTo(a.UniqueUnitCount);
        return countCmp != 0 ? countCmp : a.Trait.CompareTo(b.Trait);
    }
}
