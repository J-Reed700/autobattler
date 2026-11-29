using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Traits;

public readonly record struct ActiveTraitSynergy(
    UnitTrait Trait,
    int UniqueUnitCount,
    int ActiveTier,
    int NextThreshold,
    string ActiveBonusSummary);

/// <summary>
/// Pure domain service evaluating auto-battler Trait Synergies (2 / 4 unique allied unit thresholds).
/// </summary>
public static class TraitSynergyService
{
    public const int Tier1Threshold = 2;
    public const int Tier2Threshold = 4;

    public static IReadOnlyList<ActiveTraitSynergy> ComputeActiveTraits(IReadOnlyList<Unit> aliveAllies)
    {
        ArgumentNullException.ThrowIfNull(aliveAllies);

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

        var results = new List<ActiveTraitSynergy>(uniqueUnitsByTrait.Count);
        foreach ((UnitTrait trait, HashSet<UnitDefId> units) in uniqueUnitsByTrait)
        {
            int count = units.Count;
            int tier = count >= Tier2Threshold ? 2 : count >= Tier1Threshold ? 1 : 0;
            int nextThreshold = tier == 0 ? Tier1Threshold : Tier2Threshold;
            results.Add(new ActiveTraitSynergy(
                Trait: trait,
                UniqueUnitCount: count,
                ActiveTier: tier,
                NextThreshold: nextThreshold,
                ActiveBonusSummary: DescribeTraitBonus(trait, tier)));
        }

        results.Sort(static (a, b) =>
        {
            int tierCmp = b.ActiveTier.CompareTo(a.ActiveTier);
            if (tierCmp != 0)
            {
                return tierCmp;
            }

            int countCmp = b.UniqueUnitCount.CompareTo(a.UniqueUnitCount);
            return countCmp != 0 ? countCmp : a.Trait.CompareTo(b.Trait);
        });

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

    public static double GetShieldMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Aegis) switch
    {
        >= 2 => 1.60,
        1 => 1.25,
        _ => 1.0
    };

    public static int GetPulseStartTeamShield(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Aegis) >= 2 ? 12 : 0;

    public static double GetManaRegenMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Flux) switch
    {
        >= 2 => 1.65,
        1 => 1.30,
        _ => 1.0
    };

    public static double GetFluxMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Flux) switch
    {
        >= 2 => 1.35,
        1 => 1.15,
        _ => 1.0
    };

    public static int GetSwarmAttackBonus(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Swarm) switch
    {
        >= 2 => 10,
        1 => 4,
        _ => 0
    };

    public static int GetSwarmDeathDroneCapPerPulse(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Swarm) switch
    {
        >= 2 => 4,
        1 => 2,
        _ => 0
    };

    public static int GetBlightDotPerStack(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Blight) switch
    {
        >= 2 => 5,
        1 => 3,
        _ => 0
    };

    public static double GetHasteMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Chrono) switch
    {
        >= 2 => 1.30,
        1 => 1.15,
        _ => 1.0
    };

    public static int GetChronoPulseStartEnemyStasis(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Chrono) >= 2 ? 2 : 0;

    public static double GetBonusCritChance(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Reaper) switch
    {
        >= 2 => 0.40,
        1 => 0.20,
        _ => 0.0
    };

    public static double GetBonusCritMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Reaper) switch
    {
        >= 2 => 0.50,
        1 => 0.25,
        _ => 0.0
    };

    public static int GetForgeArmamentShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        GetTier(traits, UnitTrait.Forge) >= 1 ? 8 : 0;

    public static int GetForgePulseStars(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Forge) switch
    {
        >= 2 => 2,
        1 => 1,
        _ => 0
    };

    public static double GetForgeTier2OffenseMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        GetTier(traits, UnitTrait.Forge) >= 2 ? 1.15 : 1.0;

    public static int GetEclipseShiftConduit(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Eclipse) switch
    {
        >= 2 => 8,
        1 => 4,
        _ => 0
    };

    public static int GetEclipseTier2SolarBurn(IReadOnlyList<ActiveTraitSynergy> traits) =>
        GetTier(traits, UnitTrait.Eclipse) >= 2 ? 2 : 0;

    public static int GetEclipseTier2UmbralShield(IReadOnlyList<ActiveTraitSynergy> traits) =>
        GetTier(traits, UnitTrait.Eclipse) >= 2 ? 12 : 0;

    public static int GetKineticShiftShield(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Kinetic) switch
    {
        >= 2 => 12,
        1 => 6,
        _ => 0
    };

    public static int GetKineticShiftAttack(IReadOnlyList<ActiveTraitSynergy> traits) => GetTier(traits, UnitTrait.Kinetic) switch
    {
        >= 2 => 2,
        1 => 1,
        _ => 0
    };

    public static double GetKineticCollisionDamageMultiplier(IReadOnlyList<ActiveTraitSynergy> traits) =>
        GetTier(traits, UnitTrait.Kinetic) >= 2 ? 1.50 : 1.0;

    public static string DescribeTraitBonus(UnitTrait trait, int tier) => (trait, tier) switch
    {
        (UnitTrait.Aegis, >= 2) => "+60% Shielding & +12 Team Shield/Pulse",
        (UnitTrait.Aegis, 1) => "+25% Allied Shielding",
        (UnitTrait.Aegis, _) => "(2) +25% Shield  (4) +60% & +12 Pulse Shield",

        (UnitTrait.Flux, >= 2) => "+65% Mana Regen & +35% Flux Power",
        (UnitTrait.Flux, 1) => "+30% Mana Regen & +15% Flux Power",
        (UnitTrait.Flux, _) => "(2) +30% Mana/+15% Flux  (4) +65%/+35%",

        (UnitTrait.Swarm, >= 2) => "+10 Swarm ATK & 4 Drone Respawns/Pulse",
        (UnitTrait.Swarm, 1) => "+4 Swarm ATK & 2 Drone Respawns/Pulse",
        (UnitTrait.Swarm, _) => "(2) +4 ATK & 2 Drones  (4) +10 ATK & 4 Drones",

        (UnitTrait.Blight, >= 2) => "Blight burns 5 Flux/stack/s (decays 1/s)",
        (UnitTrait.Blight, 1) => "Blight burns 3 Flux/stack/s (decays 1/s)",
        (UnitTrait.Blight, _) => "(2) 3 Flux/stack DoT  (4) 5 Flux/stack DoT",

        (UnitTrait.Chrono, >= 2) => "+30% Team Haste & 2 Enemy Stasis/Pulse",
        (UnitTrait.Chrono, 1) => "+15% Team Haste",
        (UnitTrait.Chrono, _) => "(2) +15% Haste  (4) +30% Haste & 2 Stasis",

        (UnitTrait.Reaper, >= 2) => "+40% Crit Chance & +50% Crit Damage",
        (UnitTrait.Reaper, 1) => "+20% Crit Chance & +25% Crit Damage",
        (UnitTrait.Reaper, _) => "(2) +20% Crit/+25% DMG  (4) +40%/+50%",

        (UnitTrait.Forge, >= 2) => "+8 Forge Shield, +2 Stars/Pulse & +15% Tier 2+ ATK/Flux",
        (UnitTrait.Forge, 1) => "+8 Shield on Armament/Forge & +1 Star/Pulse",
        (UnitTrait.Forge, _) => "(2) +8 Forge Shield/+1 Star  (4) +2 Stars & +15% Tier 2+ ATK/Flux",

        (UnitTrait.Eclipse, >= 2) => "+8 Conduit on Shift & +2 Solar Burn / +12 Umbral Shield",
        (UnitTrait.Eclipse, 1) => "+4 Conduit on Polarity Shift",
        (UnitTrait.Eclipse, _) => "(2) +4 Conduit/Shift  (4) +8 Conduit & +2 Burn / +12 Shield",

        (UnitTrait.Kinetic, >= 2) => "+12 Shield & +2 ATK on Shift, +50% Collision DMG",
        (UnitTrait.Kinetic, 1) => "+6 Shield & +1 ATK on Shift",
        (UnitTrait.Kinetic, _) => "(2) +6 Shield/+1 ATK on Shift  (4) +12/+2 & +50% Collision DMG",

        _ => string.Empty
    };
}
