using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Pure domain service evaluating auto-battler Trait Synergies: a trait reaches its first tier at
/// <see cref="Tier1Threshold"/> unique allied units and its second at <see cref="Tier2Threshold"/>. The bonuses
/// each tier grants, and the text that describes them, come from the side's own <see cref="TraitBonusTable"/>, which
/// <see cref="TraitSynergies"/> reads.
/// </summary>
public static class TraitSynergyService
{
    public const int Tier1Threshold = 2;
    public const int Tier2Threshold = 4;

    /// <summary>The traits <paramref name="aliveAllies"/> carry for <paramref name="side"/>, strongest first, each described by the side's table.</summary>
    public static IReadOnlyList<ActiveTraitSynergy> ComputeActiveTraits(Faction side, IReadOnlyList<Unit> aliveAllies)
    {
        ArgumentNullException.ThrowIfNull(aliveAllies);

        Dictionary<UnitTrait, HashSet<UnitDefId>> uniqueUnitsByTrait = UniqueUnitsByTrait(aliveAllies);
        var results = new List<ActiveTraitSynergy>(uniqueUnitsByTrait.Count);
        foreach ((UnitTrait trait, HashSet<UnitDefId> units) in uniqueUnitsByTrait)
        {
            results.Add(SynergyFor(side, trait, units.Count));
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

    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="side"/> is neither the player nor the enemy, or <paramref name="trait"/> is not a <see cref="UnitTrait"/> member.
    /// </exception>
    public static string DescribeTraitBonus(Faction side, UnitTrait trait, int tier) => TraitBonusTable.For(side).TextOf(trait).At(tier);

    /// <summary>The unit <paramref name="side"/>'s Swarm synergy leaves where one of the side's units falls.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="side"/> is neither the player nor the enemy.</exception>
    public static UnitDefId SwarmSummonOf(Faction side) => TraitBonusTable.For(side).Swarm.DeathSummon;

    /// <summary>Each trait the living allies carry, with the distinct unit definitions that carry it.</summary>
    private static Dictionary<UnitTrait, HashSet<UnitDefId>> UniqueUnitsByTrait(IReadOnlyList<Unit> aliveAllies)
    {
        var uniqueUnitsByTrait = new Dictionary<UnitTrait, HashSet<UnitDefId>>();
        for (int i = 0; i < aliveAllies.Count; i++)
        {
            Unit unit = aliveAllies[i];
            IReadOnlyList<UnitTrait>? traits = unit.Definition.Profile.Traits;
            if (!unit.IsAlive || traits is null || traits.Count == 0)
            {
                continue;
            }

            for (int t = 0; t < traits.Count; t++)
            {
                UnitTrait trait = traits[t];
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

    private static ActiveTraitSynergy SynergyFor(Faction side, UnitTrait trait, int uniqueUnitCount)
    {
        int tier = TierFor(uniqueUnitCount);
        return new ActiveTraitSynergy(
            Trait: trait,
            UniqueUnitCount: uniqueUnitCount,
            ActiveTier: tier,
            NextThreshold: tier == 0 ? Tier1Threshold : Tier2Threshold,
            ActiveBonusSummary: DescribeTraitBonus(side, trait, tier));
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
