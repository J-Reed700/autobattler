using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>The one mapping from a Domain <see cref="Unit"/> to its <see cref="UnitSnapshot"/>, for battles and previews alike.</summary>
internal static class UnitSnapshotMapper
{
    /// <summary>
    /// <paramref name="u"/> as it stands at <paramref name="position"/> with <paramref name="footprint"/>;
    /// <paramref name="canReposition"/> is the battle's answer, which only a unit in a battle has, and
    /// <paramref name="shownPromotion"/> is how far promoted its art shows it.
    /// </summary>
    public static UnitSnapshot Map(Unit u, HexCoord position, UnitFootprint footprint, bool canReposition, PromotionStage shownPromotion) =>
        new(
            Id: u.Id,
            Faction: u.Faction,
            Position: position,
            Profile: new UnitProfileSnapshot(
                DefId: u.Definition.Id,
                Name: u.Definition.Name,
                UnitClass: u.Definition.Profile.UnitClass,
                Behavior: new UnitBehaviorSnapshot(u.MovementArchetype, u.TargetingPriority, u.ActiveAbility),
                Traits: u.Definition.Profile.Traits,
                IsLegendaryHero: u.IsLegendaryHero,
                Look: new UnitLookSnapshot(
                    footprint,
                    u.Definition.Profile.WeaponVfx
                        ?? throw new InvalidOperationException($"Unit '{u.Definition.Id.Value}' is missing its weapon VFX kind."))),
            Condition: new UnitConditionSnapshot(
                CurrentHp: u.CurrentHp,
                Shield: u.Shield,
                Mana: u.Mana,
                IsFrozen: u.Statuses.IsFrozen,
                Statuses: u.Statuses.AllStacks.ToFrozenDictionary(),
                CanReposition: canReposition,
                BossPhase: BuildBossPhase(u)),
            Stats: BuildStats(u),
            Loadout: BuildLoadout(u, shownPromotion));

    private static UnitStatsSnapshot BuildStats(Unit u) =>
        new(
            MaxHp: u.Stats.MaxHp,
            MaxMana: u.Stats.Mana.Max,
            Attack: u.Stats.Offense.Attack,
            Flux: u.Stats.Offense.Flux,
            Armor: u.Stats.Armor,
            ThornsDamage: u.ThornsDamage,
            Strike: new UnitStrikeSnapshot(Range: u.Stats.Range, Haste: u.Stats.Offense.Haste));

    private static UnitLoadoutSnapshot BuildLoadout(Unit u, PromotionStage shownPromotion)
    {
        UnitStats baseline = u.TierBaseline;
        return new UnitLoadoutSnapshot(
            Tier: u.Tier,
            UnlockedTierBonuses: u.UnlockedTierBonuses,
            TierBaseline: new UnitTierBaselineSnapshot(
                Attack: baseline.Offense.Attack,
                Flux: baseline.Offense.Flux,
                Armor: baseline.Armor,
                Range: baseline.Range,
                Haste: baseline.Offense.Haste),
            AttachedAugments: u.AttachedAugments.Select(a => a.Id).ToList(),
            EquippedItemIds: u.EquippedItems.Select(i => i.Id).ToList(),
            ShownPromotion: shownPromotion);
    }

    private static BossPhaseSnapshot? BuildBossPhase(Unit u)
    {
        IReadOnlyList<BossPhaseDefinition> phases = u.Definition.Kit.Phases;
        if (phases.Count == 0)
        {
            return null;
        }

        BossPhaseDefinition? next = u.NextPhase;
        return new BossPhaseSnapshot(
            PhaseNumber: u.CurrentPhaseNumber,
            TotalPhases: u.TotalPhases,
            ActivePhaseName: u.ActivePhase?.Name,
            NextThresholdPercent: next?.HpThresholdPercent,
            NextPhaseName: next?.Name,
            Thresholds: phases.Select(p => p.HpThresholdPercent).ToList());
    }
}
